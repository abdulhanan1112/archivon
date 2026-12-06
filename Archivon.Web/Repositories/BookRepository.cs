using Archivon.Web.Models;
using Dapper;
using Npgsql;

namespace Archivon.Web.Repositories;

public class BookRepository : IBookRepository, IRepository<Book>
{
    private readonly string _connectionString;

    public BookRepository(IConfiguration configuration)
    {
        _connectionString = configuration.GetConnectionString("DefaultConnection")!;
    }

    public async Task<IEnumerable<Book>> GetAllAsync() => await GetAllBooksAsync();

    public async Task<IEnumerable<Book>> GetAllBooksAsync()
    {
        using var connection = new NpgsqlConnection(_connectionString);
        const string sql = @"SELECT id AS ""Id"", title AS ""Title"", author AS ""Author"", description AS ""Description"",
            price AS ""Price"", cover_image_url AS ""CoverImageUrl"", is_available AS ""IsAvailable"",
            created_at AS ""CreatedAt"" FROM books WHERE is_available = TRUE";
        return await connection.QueryAsync<Book>(sql);
    }

    public async Task<IEnumerable<Book>> SearchBooksAsync(string searchTerm)
    {
        using var connection = new NpgsqlConnection(_connectionString);
        const string sql = @"SELECT id AS ""Id"", title AS ""Title"", author AS ""Author"", description AS ""Description"",
            price AS ""Price"", cover_image_url AS ""CoverImageUrl"", is_available AS ""IsAvailable"",
            created_at AS ""CreatedAt"" FROM books
            WHERE is_available = TRUE AND (title ILIKE @term OR author ILIKE @term)";
        return await connection.QueryAsync<Book>(sql, new { term = $"%{searchTerm}%" });
    }
    public async Task<Book?> GetByIdAsync(int id)
    {
        using var connection = new NpgsqlConnection(_connectionString);
        const string sql = @"SELECT id AS ""Id"", title AS ""Title"", author AS ""Author"", description AS ""Description"",
            price AS ""Price"", cover_image_url AS ""CoverImageUrl"", is_available AS ""IsAvailable"",
            created_at AS ""CreatedAt"" FROM books WHERE id = @id";
        return await connection.QueryFirstOrDefaultAsync<Book>(sql, new { id });
    }
}
