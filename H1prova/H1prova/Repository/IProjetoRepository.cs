using H1prova.Models;

namespace H1prova.Repository
{
    public interface IProjetoRepository
    {
        void Add(Projeto projeto);
        IEnumerable<Projeto> GetAll();
        bool ExistsByNumero(int numeroProjeto);
    }
}
