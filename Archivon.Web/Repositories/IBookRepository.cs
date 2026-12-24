using Archivon.Web.Models;

namespace Archivon.Web.Repositories;

public interface IBookRepository : IRepository<Book>
{
    Task<List<Book>> SearchBooksAsync(string searchTerm);
    Task AddBookAsync(Book book);
    Task UpdateBookAsync(Book book);
    Task DeleteBookAsync(int id);
}
