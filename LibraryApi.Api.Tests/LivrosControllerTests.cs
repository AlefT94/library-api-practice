using FluentAssertions;
using LibraryApi.Application.DTOs;
using LibraryApi.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Http.Json;
using System.Text;

namespace LibraryApi.Api.Tests;

public class LivrosControllerTests : IClassFixture<CustomWebApplicationFactory>
{
    private readonly HttpClient _client;

    public LivrosControllerTests(CustomWebApplicationFactory factory)
    {
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task Create_DeveRetornarCreated_QuandoDadosValidos() 
    {
        // Arrange
        var createAutor = new CreateAutorDto
        {
            Nome = "Autor E2E Teste"
        };

        var responseAutor = await _client.PostAsJsonAsync("/api/autores", createAutor);
        var autor = await responseAutor.Content.ReadFromJsonAsync<AutorResponseDto>();

        var createCategoria = new CreateCategoriaDto
        {
            Nome = "Categoria E2E Teste"
        };

        var responseCategoria = await _client.PostAsJsonAsync("/api/categorias", createCategoria);
        var categoria = await responseCategoria.Content.ReadFromJsonAsync<CategoriaResponseDto>();

        var dto = new CreateLivroDto
        {
            Titulo = "Livro E2E Teste",
            AutorId = autor!.Id,
            AnoPublicacao = 2024,
            CategoriaId = categoria!.Id,
            ISBN = "12345",
            QuantidadeDisponivel = 10,
            QuantidadeTotal = 10
        };

        //Act
        var response = await _client.PostAsJsonAsync("/api/livros", dto);


        //Assert
        response.StatusCode.Should().Be(HttpStatusCode.Created);
        var created = await response.Content.ReadFromJsonAsync<LivroResponseDto>();

        created!.Titulo.Should().Be(dto.Titulo);
        created.AnoPublicacao.Should().Be(dto.AnoPublicacao);
        created.AutorId.Should().Be(dto.AutorId);
    }

    [Fact]
    public async Task Create_DeveRetornarInternalServerError_QuandoAutorNaoExiste()
    {
        // Arrange
        var dto = new CreateLivroDto
        {
            Titulo = "Livro E2E Teste",
            AutorId = 999999,
            AnoPublicacao = 2024,
            CategoriaId = 99999,
            ISBN = "12345",
            QuantidadeDisponivel = 10,
            QuantidadeTotal = 10
        };

        // Act
        var response = await _client.PostAsJsonAsync("/api/livros", dto);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        response.Content.ReadAsStringAsync().Result.Should().Contain("Autor informado não existe.");
    }

}
