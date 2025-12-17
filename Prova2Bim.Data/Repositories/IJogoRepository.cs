using Prova2Bim.Dominio.Entities;

namespace Prova2Bim.Data.Repositories
{
    public interface IJogoRepository
    {
        void RegistrarJogo(Jogo jogo);
        List<Jogo> ListarTodosJogos();
    }
}
