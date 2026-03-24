using JogoDeCartas.Core.Entities;
using JogoDeCartas.Core.Rodadas;
using JogoDeCartas.Core.Models;

namespace JogoDeCartas.Core.Models
{
    public class Rodada
    {
        private readonly List<Jogada> _jogadas = new();

        public IReadOnlyList<Jogador> Jogadores { get; }
        public IReadOnlyList<Jogada> Jogadas => _jogadas;

        private int _indexAtual;

        public Jogador JogadorAtual => Jogadores[_indexAtual];

        public Rodada(IReadOnlyList<Jogador> jogadores)
        {
            Jogadores = jogadores;
        }

        public void RegistrarJogada(Jogador jogador, Carta carta)
        {
            _jogadas.Add(new Jogada(jogador, carta));
        }

        public void ProximoTurno()
        {
            _indexAtual = (_indexAtual + 1) % Jogadores.Count;
        }

        public ResultadoRodada Finalizar(Func<IReadOnlyList<Jogada>, Jogador?> regra)
        {
            var vencedor = regra(_jogadas);
            return new ResultadoRodada(_jogadas, vencedor);
        }
    }
}
