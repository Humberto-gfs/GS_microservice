using Dapper;
using PromptApi.Data;
using PromptApi.Services;


var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddSingleton<DapperContext>();
builder.Services.AddScoped<IPromptService, PromptService>();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<DapperContext>();
    using var connection = context.CreateConnection();
    connection.Open();
    const string sql = @"
        CREATE TABLE IF NOT EXISTS Prompts (
            Id INTEGER PRIMARY KEY AUTOINCREMENT,
            Nome TEXT NOT NULL,
            Versao TEXT NOT NULL,
            ModeloIa TEXT NOT NULL,
            Conteudo TEXT NOT NULL,
            Contexto TEXT NOT NULL,
            CriadoPor TEXT NOT NULL,
            CriadoEm TEXT NOT NULL
        );
    ";
    connection.Execute(sql);
}

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
