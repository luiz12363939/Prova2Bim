using Prova2Bim.Application.Interfaces;
using Prova2Bim.Dominio.Entities;
using Microsoft.AspNetCore.Mvc;

namespace Prova2Bim.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class JogoController : ControllerBase
    {
        private readonly IJogoService _service;

        public JogoController(IJogoService service)
        {
            _service = service;
        }

        [HttpPost]
        public IActionResult RegistrarJogo([FromBody] Jogo jogo)
        {
            _service.RegistrarJogo(jogo);
            return Ok("Jogo registrado com sucesso");
        }

        [HttpGet]
        public IActionResult ListarTodosJogos()
        {
            return Ok(_service.ListarTodosJogos());
        }
    }
}
