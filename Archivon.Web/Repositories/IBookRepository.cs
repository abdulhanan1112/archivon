using Archivon.Web.Models;

namespace Archivon.Web.Repositories;

public interface IBookRepository : IRepository<Book>
{
    Task<List<Book>> SearchBooksAsync(string searchTerm);
}
