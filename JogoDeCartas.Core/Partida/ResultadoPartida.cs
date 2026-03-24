using JogoDeCartas.Core.Entities;

namespace JogoDeCartas.Core.Partida
{
    public record ResultadoPartida(
        Jogador Vencedor,
        IReadOnlyList<RodadaHistorico> Rodadas
    );
}
