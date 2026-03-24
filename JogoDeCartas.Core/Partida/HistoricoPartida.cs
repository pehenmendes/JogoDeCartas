

namespace JogoDeCartas.Core.Partida
{
    public class HistoricoPartida
    {
        private readonly List<RodadaHistorico> _rodadas = new();

        public IReadOnlyList<RodadaHistorico> Rodadas => _rodadas;

        public void Adicionar(RodadaHistorico rodada)
        {
            _rodadas.Add(rodada);
        }
    }
}
