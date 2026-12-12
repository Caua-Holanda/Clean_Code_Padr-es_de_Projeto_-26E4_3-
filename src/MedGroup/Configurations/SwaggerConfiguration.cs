using Microsoft.OpenApi.Models;

namespace MedGroup;

public static class SwaggerConfiguration
{
    public static void AdicionarSwagger(this IServiceCollection services)
    {
        services.AddEndpointsApiExplorer();
        services.AddSwaggerGen(opcoes =>
        {
            opcoes.SwaggerDoc("v1", new OpenApiInfo { Title = "MedGroup", Version = "v1" });
            opcoes.AddSecurityDefinition("Usuario", new OpenApiSecurityScheme
            {
                Type = SecuritySchemeType.ApiKey, In = ParameterLocation.Header, Name = "X-Api-Key",
                Description = "Chave do usuário em appsettings.Local.json. Não use a chave do OpenRouter aqui."
            });
            opcoes.AddSecurityRequirement(RequisitoUsuario());
        });
    }

    private static OpenApiSecurityRequirement RequisitoUsuario() => new()
    {
        [new OpenApiSecurityScheme { Reference = new OpenApiReference
            { Type = ReferenceType.SecurityScheme, Id = "Usuario" } }] = Array.Empty<string>()
    };
}
