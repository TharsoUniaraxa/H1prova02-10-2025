using System.Collections.Generic;
using H1prova.Models;

namespace H1prova.Services
{
    public interface IProjetoService
    {
        (bool Sucesso, string Mensagem) RegistrarProjeto(Projeto projeto);
        IEnumerable<Projeto> ListarProjetos();
    }
}
