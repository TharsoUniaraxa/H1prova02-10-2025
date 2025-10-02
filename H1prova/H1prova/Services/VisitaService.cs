using System.Collections.Generic;
using H1prova.Models;
using H1prova.Repository;

namespace H1prova.Services
{
    public class VisitaService : IVisitaService
    {
        private readonly IVisitaRepository _visitaRepository;
        private readonly IProjetoRepository _projetoRepository;

        public VisitaService(IVisitaRepository visitaRepository, IProjetoRepository projetoRepository)
        {
            _visitaRepository = visitaRepository;
            _projetoRepository = projetoRepository;
        }

        public (bool Sucesso, string Mensagem) RegistrarVisita(Visita visita)
        {
            if (!_projetoRepository.ExistsByNumero(visita.NumeroProjeto))
            {
                return (false, "Projeto não encontrado para o número informado");
            }

            _visitaRepository.Add(visita);
            return (true, "Visita registrada com sucesso");
        }

        public IEnumerable<Visita> ObterVisitasPorProjeto(int numeroProjeto)
        {
            return _visitaRepository.GetByNumeroProjeto(numeroProjeto);
        }
    }
}
