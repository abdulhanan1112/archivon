using Archivon.Web.Models;
using Dapper;
using Npgsql;

namespace Archivon.Web.Repositories;

public class BookRepository : IBookRepository, IRepository<Book>
{
    private string _connectionString="Host=localhost;Port=5432;Database=archivon;Username=postgres;Password=postgres123";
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

    public async Task<Book?> GetByIdAsync(int id)
    {
        using (var connection = new NpgsqlConnection(_connectionString)){
            
            const string sql = """select * from books  WHERE id = @id""";
            return await connection.QueryFirstOrDefaultAsync<Book>(sql, new { id });
        }
    }
}
