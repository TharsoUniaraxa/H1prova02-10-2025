using Microsoft.AspNetCore.Mvc;
using H1prova.Models;
using H1prova.Services;

namespace H1prova.Controllers






{
    [ApiController]
    [Route("api/[controller]")]
    public class ProjetosController : ControllerBase
    {
        private readonly IProjetoService _projetoService;
        public ProjetosController(IProjetoService projetoService)
        {
            _projetoService = projetoService;
        }
        [HttpPost]
        public IActionResult RegistrarProjeto([FromBody] Projeto projeto)
        {
        if (!ModelState.IsValid)
        {
        return BadRequest(ModelState);
        }        
         var resultado = _projetoService.RegistrarProjeto(projeto);
        if (!resultado.Sucesso)
        {
        return BadRequest(new { mensagem = resultado.Mensagem });
        }
        return Ok(new { mensagem = resultado.Mensagem, projeto });
        }
        [HttpGet]
        public IActionResult ListarProjetos()
        {
            var lista = _projetoService.ListarProjetos();
            return Ok(lista);
        }
    }
}
