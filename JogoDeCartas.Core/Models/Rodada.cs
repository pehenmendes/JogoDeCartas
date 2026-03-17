using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JogoDeCartas.Core.Models
{
    public class Rodada
    {
        public List<Jogador> Jogadores{ get; }
        public Baralho Baralho { get; }

        public int IndexVez { get; private set; } = 0;

        public Rodada(List<Jogador> jogarodes, Baralho baralho)
        {
            Jogadores = jogarodes;
            Baralho = baralho;
        }

        public Jogador JogadorAtual => Jogadores[IndexVez];

        public void ProximaVez()
        {
            IndexVez = (IndexVez + 1) % Jogadores.Count;
        }
    }
}
