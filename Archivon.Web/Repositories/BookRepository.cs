using Archivon.Web.Models;
using Dapper;
using Npgsql;

namespace Archivon.Web.Repositories;

public class BookRepository : IBookRepository
{
    private readonly string _connectionString;

    public BookRepository(IConfiguration configuration)
    {
        _connectionString = configuration.GetConnectionString("DefaultConnection")
            ?? throw new InvalidOperationException("Connection string 'DefaultConnection' is missing.");
    }

    public async Task<List<Book>> GetAllAsync()
    {
        const string sql = "SELECT * FROM books WHERE is_available = TRUE ORDER BY id";

        using var connection = new NpgsqlConnection(_connectionString);
        var books = await connection.QueryAsync<Book>(sql);
        return books.ToList();
    }

    public async Task<List<Book>> SearchBooksAsync(string searchTerm)
    {
        const string sql = @"SELECT * FROM books
                             WHERE is_available = TRUE
                             AND (title ILIKE @term OR author ILIKE @term)
                             ORDER BY id";

        // Treat % and _ as normal characters instead of wildcards.
        var escaped = searchTerm.Replace(@"\", @"\\").Replace("%", @"\%").Replace("_", @"\_");

        using var connection = new NpgsqlConnection(_connectionString);
        var books = await connection.QueryAsync<Book>(sql, new { term = $"%{escaped}%" });
        return books.ToList();
    }

    public async Task<Book?> GetByIdAsync(int id)
    {
        const string sql = "SELECT * FROM books WHERE id = @id";

        using var connection = new NpgsqlConnection(_connectionString);
        return await connection.QueryFirstOrDefaultAsync<Book>(sql, new { id });
    }

    public async Task AddBookAsync(Book book)
    {
        const string sql = @"
INSERT INTO books (title, author, description, price, cover_image_url, is_available, created_at)
VALUES (@Title, @Author, @Description, @Price, @CoverImageUrl, @IsAvailable, @CreatedAt)
RETURNING id;";

        using var connection = new NpgsqlConnection(_connectionString);
        var id = await connection.QuerySingleAsync<int>(sql, book);
        book.Id = id;
    }

    public async Task UpdateBookAsync(Book book)
    {
        const string sql = @"
UPDATE books
SET title = @Title,
    author = @Author,
    description = @Description,
    price = @Price,
    cover_image_url = @CoverImageUrl,
    is_available = @IsAvailable
WHERE id = @Id";

        using var connection = new NpgsqlConnection(_connectionString);
        await connection.ExecuteAsync(sql, book);
    }

    public async Task DeleteBookAsync(int id)
    {
        const string sql = "DELETE FROM books WHERE id = @id";

        using var connection = new NpgsqlConnection(_connectionString);
        await connection.ExecuteAsync(sql, new { id });
    }
}
