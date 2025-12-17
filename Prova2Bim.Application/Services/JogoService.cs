using Prova2Bim.Application.Interfaces;
using Prova2Bim.Data.Repositories;
using Prova2Bim.Dominio.Entities;

namespace Prova2Bim.Application.Services
{
    public class JogoService : IJogoService
    {
        private readonly IJogoRepository _repository;

        public JogoService(IJogoRepository repository)
        {
            _repository = repository;
        }

        public void RegistrarJogo(Jogo jogo)
        {
            _repository.RegistrarJogo(jogo);
        }

        public List<Jogo> ListarTodosJogos()
        {
            return _repository.ListarTodosJogos();
        }
    }
}
