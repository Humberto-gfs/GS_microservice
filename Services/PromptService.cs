using Dapper;
using PromptApi.Data;
using PromptApi.Models;

namespace PromptApi.Services
{
    public class PromptService : IPromptService
    {
        private readonly DapperContext _context;

        public PromptService(DapperContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Prompt>> GetAllAsync()
        {
            const string sql = @"
SELECT Id, Nome, Versao, ModeloIa, Conteudo, Contexto, CriadoPor, CriadoEm
FROM Prompts";
            using var connection = _context.CreateConnection();
            return await connection.QueryAsync<Prompt>(sql);
        }

        public async Task<Prompt?> GetByIdAsync(int id)
        {
            const string sql = @"
SELECT Id, Nome, Versao, ModeloIa, Conteudo, Contexto, CriadoPor, CriadoEm
FROM Prompts
WHERE Id = @Id";
            using var connection = _context.CreateConnection();
            return await connection.QueryFirstOrDefaultAsync<Prompt>(sql, new { Id = id });
        }

        public async Task<int> CreateAsync(Prompt prompt)
        {
            const string sql = @"
INSERT INTO Prompts (Nome, Versao, ModeloIa, Conteudo, Contexto, CriadoPor, CriadoEm)
VALUES (@Nome, @Versao, @ModeloIa, @Conteudo, @Contexto, @CriadoPor, @CriadoEm);
SELECT CAST(SCOPE_IDENTITY() as int);";

            prompt.CriadoEm = DateTime.UtcNow;

            using var connection = _context.CreateConnection();
            var id = await connection.ExecuteScalarAsync<int>(sql, prompt);
            prompt.Id = id;
            return id;
        }

        public async Task<bool> UpdateAsync(int id, Prompt prompt)
        {
            const string sql = @"
UPDATE Prompts
SET Nome = @Nome,
    Versao = @Versao,
    ModeloIa = @ModeloIa,
    Conteudo = @Conteudo,
    Contexto = @Contexto,
    CriadoPor = @CriadoPor
WHERE Id = @Id";

            using var connection = _context.CreateConnection();
            var rows = await connection.ExecuteAsync(sql, new
            {
                Id = id,
                prompt.Nome,
                prompt.Versao,
                prompt.ModeloIa,
                prompt.Conteudo,
                prompt.Contexto,
                prompt.CriadoPor
            });

            return rows > 0;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            const string sql = "DELETE FROM Prompts WHERE Id = @Id";
            using var connection = _context.CreateConnection();
            var rows = await connection.ExecuteAsync(sql, new { Id = id });
            return rows > 0;
        }
    }
}
