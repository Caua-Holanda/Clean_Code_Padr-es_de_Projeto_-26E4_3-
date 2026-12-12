using MedGroup;
using MedGroup.Middleware;
using MedGroup.Seguranca;

var builder = WebApplication.CreateBuilder(args);
builder.Configuration.AddJsonFile("appsettings.Local.json", optional: true, reloadOnChange: false);
builder.Configuration.AddEnvironmentVariables();
builder.Services.AddControllers();
builder.Services.AdicionarSwagger();
builder.Services.AdicionarBanco(builder.Configuration);
builder.Services.AdicionarAplicacao();
builder.Services.AdicionarCrm(builder.Configuration);
builder.Services.AdicionarAnalise(builder.Configuration);

var app = builder.Build();
await app.PrepararBanco();
app.UseMiddleware<ErrorHandlingMiddleware>();
app.UseMiddleware<IdentificacaoMiddleware>();
app.UseSwagger();
app.UseSwaggerUI();
app.MapControllers();
app.Run();

public partial class Program { }
