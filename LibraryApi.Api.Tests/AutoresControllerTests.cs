using System.Net;
using System.Net.Http.Json;
using FluentAssertions;
using LibraryApi.Application.DTOs;

namespace LibraryApi.Api.Tests.Controllers;

public class AutoresControllerTests : IClassFixture<CustomWebApplicationFactory>
{
    private readonly HttpClient _client;

    public AutoresControllerTests(CustomWebApplicationFactory factory)
    {
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task Create_DeveRetornarCreated_QuandoDadosValidos()
    {
        // Arrange
        var dto = new CreateAutorDto
        {
            Nome = "Autor E2E Teste"
        };

        // Act
        var response = await _client.PostAsJsonAsync("/api/autores", dto);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.Created);

        var created = await response.Content.ReadFromJsonAsync<AutorResponseDto>();
        created!.Nome.Should().Be(dto.Nome);
    }

    [Fact]
    public async Task GetById_DeveRetornarNotFound_QuandoAutorNaoExiste()
    {
        // Act
        var response = await _client.GetAsync("/api/autores/9999");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task GetById_DeveRetornarOk_QuandoAutorExiste()
    {
        // Arrange — cria o autor via API, não direto no banco
        var dto = new CreateAutorDto { Nome = "Machado de Assis" };
        var createResponse = await _client.PostAsJsonAsync("/api/autores", dto);
        var criado = await createResponse.Content.ReadFromJsonAsync<AutorResponseDto>();

        // Act
        var response = await _client.GetAsync($"/api/autores/{criado!.Id}");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var autor = await response.Content.ReadFromJsonAsync<AutorResponseDto>();
        autor!.Nome.Should().Be(dto.Nome);
    }
}