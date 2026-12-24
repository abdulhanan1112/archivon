using Dapper;
using Npgsql;
using Archivon.Web.Models;
using Archivon.Web.Repositories;

namespace Archivon.Tests;

public class BookRepositoryTests
{
    private readonly string _conn = Environment.GetEnvironmentVariable("ARCHIVON_TEST_DB")
        ?? "Host=localhost;Port=5432;Database=archivon_test;Username=postgres;Password=postgres123";

    private async Task EnsureSchemaAsync()
    {
        using var c = new NpgsqlConnection(_conn);
        await c.ExecuteAsync("""
            CREATE TABLE IF NOT EXISTS books (
                id SERIAL PRIMARY KEY,
                title TEXT NOT NULL,
                author TEXT NOT NULL,
                description TEXT,
                price NUMERIC NOT NULL,
                coverimageurl TEXT,
                is_available BOOLEAN NOT NULL,
                createdat TIMESTAMP NOT NULL
            );
        """);
    }

    private async Task CleanupAsync()
    {
        using var c = new NpgsqlConnection(_conn);
        await c.ExecuteAsync("DELETE FROM books;");
    }

    [Fact]
    public async Task GetAll_ReturnsBooks_WhenExist()
    {
        await EnsureSchemaAsync();
        await CleanupAsync();
        var repo = new BookRepository(_conn);
        await repo.AddBookAsync(new Book { Title = "Clean Code", Author = "Robert Martin", Price = 10, IsAvailable = true });
        var books = (await repo.GetAllBooksAsync()).ToList();
        Assert.NotEmpty(books);
        await CleanupAsync();
    }

    [Fact]
    public async Task GetAll_ReturnsEmpty_WhenNoBooks()
    {
        await EnsureSchemaAsync();
        await CleanupAsync();
        var repo = new BookRepository(_conn);
        var books = (await repo.GetAllBooksAsync()).ToList();
        Assert.Empty(books);
    }

    [Fact]
    public async Task GetById_ReturnsCorrectBook()
    {
        await EnsureSchemaAsync();
        await CleanupAsync();
        var repo = new BookRepository(_conn);
        var id = await repo.AddBookAsync(new Book { Title = "Atomic Habits", Author = "James Clear", Price = 12, IsAvailable = true });
        var book = await repo.GetByIdAsync(id);
        Assert.NotNull(book);
        Assert.Equal("Atomic Habits", book!.Title);
        await CleanupAsync();
    }

    [Fact]
    public async Task GetById_ReturnsNull_InvalidId()
    {
        await EnsureSchemaAsync();
        var repo = new BookRepository(_conn);
        var book = await repo.GetByIdAsync(999999);
        Assert.Null(book);
    }

    [Fact]
    public async Task Search_FindsByTitle()
    {
        await EnsureSchemaAsync();
        await CleanupAsync();
        var repo = new BookRepository(_conn);
        await repo.AddBookAsync(new Book { Title = "Clean Code", Author = "Robert Martin", Price = 10, IsAvailable = true });
        var results = (await repo.SearchBooksAsync("Clean")).ToList();
        Assert.NotEmpty(results);
        await CleanupAsync();
    }

    [Fact]
    public async Task Search_FindsByAuthor()
    {
        await EnsureSchemaAsync();
        await CleanupAsync();
        var repo = new BookRepository(_conn);
        await repo.AddBookAsync(new Book { Title = "X", Author = "James Clear", Price = 10, IsAvailable = true });
        var results = (await repo.SearchBooksAsync("James")).ToList();
        Assert.NotEmpty(results);
        await CleanupAsync();
    }

    [Fact]
    public async Task Search_ReturnsEmpty_NoMatch()
    {
        await EnsureSchemaAsync();
        await CleanupAsync();
        var repo = new BookRepository(_conn);
        var results = (await repo.SearchBooksAsync("zzzz")).ToList();
        Assert.Empty(results);
    }

    [Fact]
    public async Task Search_ExcludesUnavailable()
    {
        await EnsureSchemaAsync();
        await CleanupAsync();
        var repo = new BookRepository(_conn);
        await repo.AddBookAsync(new Book { Title = "Unavailable Book", Author = "A", Price = 10, IsAvailable = false });
        var results = (await repo.SearchBooksAsync("Unavailable")).ToList();
        Assert.Empty(results);
        await CleanupAsync();
    }
}
