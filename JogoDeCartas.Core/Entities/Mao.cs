using JogoDeCartas.Core.Models;

namespace JogoDeCartas.Core.Entities
{
    public class Mao
    {
        private readonly List<Carta> _cartas = new();

        public IReadOnlyList<Carta> Cartas => _cartas;

        public void Adicionar(Carta carta) => _cartas.Add(carta);

        public void Limpar() => _cartas.Clear();
    }
}
