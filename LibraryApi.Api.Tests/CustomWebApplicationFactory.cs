using LibraryApi.Infrastructure.Persistence;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace LibraryApi.Api.Tests;

public class CustomWebApplicationFactory : WebApplicationFactory<Program>
{
    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Testing"); // mantém a desativação do seeder

        builder.ConfigureServices(services =>
        {
            // Remove o registro original do DbContext
            var descriptor = services.SingleOrDefault(
                d => d.ServiceType == typeof(DbContextOptions<LibraryDbContext>));

            if (descriptor is not null)
            {
                services.Remove(descriptor);
            }

            // Substitui por um banco InMemory isolado POR CLASSE DE TESTE,
            // com ciclo de vida Singleton para que todos os escopos enxerguem o mesmo armazenamento
            services.AddDbContext<LibraryDbContext>(options =>
            {
                options.UseInMemoryDatabase($"LibraryDb_Testes_{Guid.NewGuid()}");
            }, contextLifetime: ServiceLifetime.Singleton);
        });
    }
}