using Prova2Bim.Dominio.Entities;

namespace Prova2Bim.Application.Interfaces
{
    public interface IJogoService
    {
        void RegistrarJogo(Jogo jogo);
        List<Jogo> ListarTodosJogos();
    }
}
