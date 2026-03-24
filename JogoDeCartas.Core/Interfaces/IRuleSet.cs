using JogoDeCartas.Core.Entities;
using JogoDeCartas.Core.Models;
using JogoDeCartas.Core.Partida;
using JogoDeCartas.Core.Rodadas;

namespace JogoDeCartas.Core.Interfaces
{
    public interface IRuleSet
    {
        void PrepararRodada(Rodada rodada, Baralho baralho);

        void ExecutarTurno(Rodada rodada, Jogador jogador, Mao mao);

        Jogador? DeterminarVencedorRodada(IReadOnlyList<Jogada> jogadas);

        bool FimDePartida(HistoricoPartida historico);

        Jogador DeterminarVencedorFinal(HistoricoPartida historico);
    }
}
