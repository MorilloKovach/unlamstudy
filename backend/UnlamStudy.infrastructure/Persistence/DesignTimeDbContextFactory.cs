using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace UnlamStudy.Infrastructure.Persistence;

/// <summary>
/// Permite generar migraciones con "dotnet ef" sin ejecutar la aplicación.
/// La cadena de conexión se toma de la variable de entorno o, en desarrollo, de
/// <c>appsettings.Local.json</c> (ignorado por Git).
/// </summary>
public class DesignTimeDbContextFactory : IDesignTimeDbContextFactory<ApplicationDbContext>
{
    public ApplicationDbContext CreateDbContext(string[] args)
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseNpgsql(ResolveConnectionString())
            .Options;

        return new ApplicationDbContext(options);
    }

    private static string ResolveConnectionString()
    {
        var fromEnvironment = Environment.GetEnvironmentVariable(
            "ConnectionStrings__DefaultConnection");

        if (!string.IsNullOrWhiteSpace(fromEnvironment))
        {
            return fromEnvironment;
        }

        foreach (var path in CandidateLocalSettingsPaths())
        {
            if (!File.Exists(path))
            {
                continue;
            }

            try
            {
                using var document = JsonDocument.Parse(File.ReadAllText(path));
                if (document.RootElement.TryGetProperty("ConnectionStrings", out var section) &&
                    section.TryGetProperty("DefaultConnection", out var value) &&
                    value.ValueKind == JsonValueKind.String &&
                    !string.IsNullOrWhiteSpace(value.GetString()))
                {
                    return value.GetString()!;
                }
            }
            catch (JsonException)
            {
                // Si el archivo local está incompleto, se continúa con la siguiente opción.
            }
            catch (IOException)
            {
                // Lo mismo si el archivo está bloqueado.
            }
        }

        throw new InvalidOperationException(
            "Configurá 'ConnectionStrings__DefaultConnection' o creá " +
            "'UnlamStudy.Api/appsettings.Local.json' con la cadena de conexión para usar dotnet ef.");
    }

    private static IEnumerable<string> CandidateLocalSettingsPaths()
    {
        var currentDirectory = Directory.GetCurrentDirectory();

        yield return Path.Combine(
            currentDirectory,
            "UnlamStudy.Api",
            "appsettings.Local.json");
        yield return Path.Combine(currentDirectory, "appsettings.Local.json");
        yield return Path.GetFullPath(Path.Combine(
            AppContext.BaseDirectory,
            "..",
            "..",
            "..",
            "..",
            "UnlamStudy.Api",
            "appsettings.Local.json"));
    }
}
