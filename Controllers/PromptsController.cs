using Microsoft.AspNetCore.Mvc;
using PromptApi.Models;
using PromptApi.Services;
using PromptApi.Data;

namespace PromptApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PromptsController : ControllerBase
    {
        private readonly IPromptService _promptService;
        private readonly DapperContext _context;
        private readonly ILogger<PromptsController> _logger;

        public PromptsController(IPromptService promptService, DapperContext context, ILogger<PromptsController> logger)
        {
            _promptService = promptService;
            _context = context;
            _logger = logger;
        }

        [HttpGet("db-check")]
        public IActionResult DbCheck()
        {
            try
            {
                using var connection = _context.CreateConnection();
                connection.Open();
                return Ok("Conexão com banco de dados realizada com sucesso.");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao testar conexão com o banco de dados.");
                return StatusCode(500, "Erro ao conectar no banco de dados.");
            }
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            try
            {
                var prompts = await _promptService.GetAllAsync();
                return Ok(prompts);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao obter prompts.");
                return StatusCode(500, "Erro interno ao obter prompts.");
            }
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            try
            {
                var prompt = await _promptService.GetByIdAsync(id);
                if (prompt is null)
                    return NotFound();

                return Ok(prompt);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao obter prompt por id.");
                return StatusCode(500, "Erro interno ao obter prompt.");
            }
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] Prompt prompt)
        {
            try
            {
                if (!ModelState.IsValid)
                    return BadRequest(ModelState);

                var id = await _promptService.CreateAsync(prompt);
                return CreatedAtAction(nameof(GetById), new { id }, prompt);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao criar prompt.");
                return StatusCode(500, "Erro interno ao criar prompt.");
            }
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, [FromBody] Prompt prompt)
        {
            try
            {
                if (!ModelState.IsValid)
                    return BadRequest(ModelState);

                var updated = await _promptService.UpdateAsync(id, prompt);
                if (!updated)
                    return NotFound();

                return NoContent();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao atualizar prompt.");
                return StatusCode(500, "Erro interno ao atualizar prompt.");
            }
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                var deleted = await _promptService.DeleteAsync(id);
                if (!deleted)
                    return NotFound();

                return NoContent();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao excluir prompt.");
                return StatusCode(500, "Erro interno ao excluir prompt.");
            }
        }
    }
}
