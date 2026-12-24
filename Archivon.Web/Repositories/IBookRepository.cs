using Archivon.Web.Models;

namespace Archivon.Web.Repositories;

public interface IBookRepository
{
    Task<IEnumerable<Book>> GetAllBooksAsync();
    Task<IEnumerable<Book>> SearchBooksAsync(string searchTerm);
    Task<Book?> GetByIdAsync(int id);
    Task<int> AddBookAsync(Book book);
    Task UpdateBookAsync(Book book);
    Task DeleteBookAsync(int id);
    Task SetAvailabilityAsync(int id, bool isAvailable);
}
