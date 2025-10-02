using System.Collections.Generic;
using H1prova.Models;
using H1prova.Repository;





namespace H1prova.Services







{
    public class ProjetoService : IProjetoService
    {
        private readonly IProjetoRepository _projetoRepository;

        public ProjetoService(IProjetoRepository projetoRepository)
        {
            _projetoRepository = projetoRepository;
        }

        public (bool Sucesso, string Mensagem) RegistrarProjeto(Projeto projeto)
        {
            if (_projetoRepository.ExistsByNumero(projeto.NumeroProjeto))
            {
                return (false, "Já existe um projeto com esse número");
            }

            _projetoRepository.Add(projeto);
            return (true, "Projeto registrado com sucesso");
        }

        public IEnumerable<Projeto> ListarProjetos()
        {
            return _projetoRepository.GetAll();
        }
    }
}
