using Archivon.Web.Models;
using Dapper;
using Npgsql;

namespace Archivon.Web.Repositories;

public class BookRepository : IBookRepository, IRepository<Book>
{
    private string _connectionString;
    public BookRepository(string? connectionString = null)
    {
        _connectionString = connectionString ?? "Host=localhost;Port=5432;Database=archivon;Username=postgres;Password=postgres123";
    }
    public async Task<IEnumerable<Book>> GetAllAsync() => await GetAllBooksAsync();

    public async Task<IEnumerable<Book>> GetAllBooksAsync()
    {
        using (NpgsqlConnection conn=new NpgsqlConnection(_connectionString)){
            
            const string query="""select * from books""";
            return  await conn.QueryAsync<Book>(query);
            
        }
        
    }

    public async Task<IEnumerable<Book>> SearchBooksAsync(string searchTerm)
    {
        using (var connection = new NpgsqlConnection(_connectionString)){
            
            const string query ="""select * from books WHERE is_available = TRUE AND (title ILIKE @term OR author ILIKE @term)""";
            return await connection.QueryAsync<Book>(query, new { term = $"%{searchTerm}%" });
        }
    }

    public async Task<int> AddBookAsync(Book book)
    {
        using var connection = new NpgsqlConnection(_connectionString);
        const string sql = """
            INSERT INTO books (title, author, description, price, coverimageurl, is_available, createdat)
            VALUES (@Title, @Author, @Description, @Price, @CoverImageUrl, @IsAvailable, @CreatedAt)
            RETURNING id;
            """;
        book.CreatedAt = DateTime.UtcNow;
        return await connection.ExecuteScalarAsync<int>(sql, book);
    }

    public async Task UpdateBookAsync(Book book)
    {
        using var connection = new NpgsqlConnection(_connectionString);
        const string sql = """
            UPDATE books SET title=@Title, author=@Author, description=@Description, price=@Price,
            coverimageurl=@CoverImageUrl, is_available=@IsAvailable WHERE id=@Id;
            """;
        await connection.ExecuteAsync(sql, book);
    }

    public async Task DeleteBookAsync(int id)
    {
        using var connection = new NpgsqlConnection(_connectionString);
        const string sql = "DELETE FROM books WHERE id=@id;";
        await connection.ExecuteAsync(sql, new { id });
    }

    public async Task SetAvailabilityAsync(int id, bool isAvailable)
    {
        using var connection = new NpgsqlConnection(_connectionString);
        const string sql = "UPDATE books SET is_available=@isAvailable WHERE id=@id;";
        await connection.ExecuteAsync(sql, new { id, isAvailable });
    }
    public async Task<Book?> GetByIdAsync(int id)
    {
        using var connection = new NpgsqlConnection(_connectionString);
        const string sql = "select * from books WHERE id = @id;";
        return await connection.QueryFirstOrDefaultAsync<Book>(sql, new { id });
    }
}
