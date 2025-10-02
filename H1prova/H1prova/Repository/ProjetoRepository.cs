using H1prova.Models;

namespace H1prova.Repository









{
    public class ProjetoRepository : IProjetoRepository
    {
        private static readonly List<Projeto> _projetos = new List<Projeto>();

        public void Add(Projeto projeto)
        {
            _projetos.Add(projeto);
        }

        public IEnumerable<Projeto> GetAll()
        {
            return _projetos.ToList();
        }

        public bool ExistsByNumero(int numeroProjeto)
        {
            return _projetos.Any(p => p.NumeroProjeto == numeroProjeto);
        }
    }
}
