using JogoDeCartas.Core.Entities;


namespace JogoDeCartas.Core.Rodadas
{
    public record ResultadoRodada(
        IReadOnlyList<Jogada> Jogadas,
        Jogador? Vencedor
    );
}
