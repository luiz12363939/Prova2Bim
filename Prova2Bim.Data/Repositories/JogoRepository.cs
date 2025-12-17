using Prova2Bim.Dominio.Entities;

namespace Prova2Bim.Data.Repositories
{
    public class JogoRepository : IJogoRepository
    {
        private static List<Jogo> jogos = new();

        public void RegistrarJogo(Jogo jogo)
        {
            jogo.IdJogo = jogos.Count + 1;
            jogo.DataJogo = DateTime.Now;
            jogos.Add(jogo);
        }

        public List<Jogo> ListarTodosJogos()
        {
            return jogos;
        }
    }
}
