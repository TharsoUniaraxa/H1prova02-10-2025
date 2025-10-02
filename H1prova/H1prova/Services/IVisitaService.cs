using System.Collections.Generic;
using H1prova.Models;

namespace H1prova.Services
{
    public interface IVisitaService
    {
        (bool Sucesso, string Mensagem) RegistrarVisita(Visita visita);
        IEnumerable<Visita> ObterVisitasPorProjeto(int numeroProjeto);
    }
}
