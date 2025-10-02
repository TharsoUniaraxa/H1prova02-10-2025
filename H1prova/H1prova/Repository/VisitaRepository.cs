using H1prova.Models;

namespace H1prova.Repository




{
    public class VisitaRepository : IVisitaRepository
    {
        private static readonly List<Visita> _visitas = new List<Visita>();
        public void Add(Visita visita)
        {
            _visitas.Add(visita);
        }
        public IEnumerable<Visita> GetByNumeroProjeto(int numeroProjeto)
        {
            return _visitas.Where(v => v.NumeroProjeto == numeroProjeto).ToList();
        }
    }
}
