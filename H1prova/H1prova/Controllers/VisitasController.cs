using Microsoft.AspNetCore.Mvc;
using H1prova.Models;
using H1prova.Services;

namespace H1prova.Controllers






{
    [ApiController]
    [Route("api/[controller]")]
    public class VisitasController : ControllerBase
    {
    private readonly IVisitaService _visitaService;

    public VisitasController(IVisitaService visitaService)
    {
        _visitaService = visitaService;
    }
        [HttpPost]
        public IActionResult RegistrarVisita([FromBody] Visita visita)
        {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

            var resultado = _visitaService.RegistrarVisita(visita);
            if (!resultado.Sucesso)
            {
                return BadRequest(new { mensagem = resultado.Mensagem });
            }

            return Ok(new { mensagem = resultado.Mensagem, visita });
        }



    [HttpGet("{numeroProjeto}")]
        public IActionResult ObterVisitasPorProjeto(int numeroProjeto)
        {
            var visitas = _visitaService.ObterVisitasPorProjeto(numeroProjeto);
            return Ok(visitas);
        }
    }
}
