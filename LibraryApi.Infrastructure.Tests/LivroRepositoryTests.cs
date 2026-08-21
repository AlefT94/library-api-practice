using FluentAssertions;
using LibraryApi.Domain.Entities;
using LibraryApi.Infrastructure.Persistence;
using LibraryApi.Infrastructure.Repositories;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace LibraryApi.Infrastructure.Tests.Repositories;

public class LivroRepositoryTests : IDisposable
{
    private readonly SqliteConnection _connection;
    private readonly LibraryDbContext _context;
    private readonly LivroRepository _repository;

    public LivroRepositoryTests()
    {
        // Cria uma conexão SQLite em memória
        _connection = new SqliteConnection("Data Source=:memory:");
        _connection.Open();

        var options = new DbContextOptionsBuilder<LibraryDbContext>()
            .UseSqlite(_connection)
            .Options;

        _context = new LibraryDbContext(options);

        // Cria as tabelas no banco SQLite em memória
        _context.Database.EnsureCreated();

        _repository = new LivroRepository(_context);
    }

    [Fact]
    public async Task ExistsByIsbnAsync_DeveRetornarTrue_QuandoIsbnExiste()
    {
        // Arrange
        var livro = new Livro
        {
            Titulo = "Livro Teste",
            ISBN = "1234567890",
            AnoPublicacao = 2023,
            QuantidadeTotal = 10,
            QuantidadeDisponivel = 10,
            AutorId = 1,
            CategoriaId = 1
        };

        var autor = new Autor
        {
            Nome = "Autor Teste"
        };

        var categoria = new Categoria
        {
            Nome = "Categoria Teste"
        };

        await _context.Autores.AddAsync(autor);
        await _context.Categorias.AddAsync(categoria);

        await _context.Livros.AddAsync(livro);
        await _context.SaveChangesAsync();

        // Act
        var resultado = await _repository.ExistsByIsbnAsync("1234567890");

        // Assert
        resultado.Should().BeTrue();
    }

    [Fact]
    public async Task ExistsByIsbnAsync_DeveIgnorarDiferencaEntreMaiusculasEMinusculas()
    {
        // Arrange
        var autor = new Autor
        {
            Nome = "Autor Teste"
        };

        var categoria = new Categoria
        {
            Nome = "Categoria Teste"
        };

        await _context.Autores.AddAsync(autor);
        await _context.Categorias.AddAsync(categoria);
        await _context.SaveChangesAsync();

        var livro = new Livro
        {
            Titulo = "Livro Teste",
            ISBN = "ABC123",
            AnoPublicacao = 2023,
            QuantidadeTotal = 10,
            QuantidadeDisponivel = 10,
            AutorId = autor.Id,
            CategoriaId = categoria.Id
        };

        await _context.Livros.AddAsync(livro);
        await _context.SaveChangesAsync();

        // Act
        var resultado = await _repository.ExistsByIsbnAsync("abc123");

        // Assert
        resultado.Should().BeTrue();
    }

    public void Dispose()
    {
        _context.Dispose();
        _connection.Dispose();
    }
}