using H1prova.Models;

namespace H1prova.Repository
{
    public interface IVisitaRepository
    {
        void Add(Visita visita);
        IEnumerable<Visita> GetByNumeroProjeto(int numeroProjeto);
    }
}
