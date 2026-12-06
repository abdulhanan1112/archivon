using Archivon.Web.Models;

namespace Archivon.Web.Repositories;

public interface IBookRepository
{
    Task<IEnumerable<Book>> GetAllBooksAsync();
    Task<IEnumerable<Book>> SearchBooksAsync(string searchTerm);
}
