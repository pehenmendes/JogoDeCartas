using JogoDeCartas.Core.Enums;
using JogoDeCartas.Core.Models;

namespace JogoDeCartas.Core.Entities
{
    public class Baralho
    {
        private readonly Stack<Carta> _cartas;
        private static readonly Random _rng = new Random();

        public Baralho(IEnumerable<Carta> cartas)
        {
            _cartas = new Stack<Carta>(cartas);
        }

        public static Baralho CriarBaralhoGenerico52Cartas()
        {
            var cartas = Enum.GetValues<Naipe>()
            .SelectMany(n => Enum.GetValues<Valor>()
            .Select(v => new Carta(n, v)));
            return new Baralho(cartas);
        }

        public void Embaralhar()
        {
            var lista = _cartas.ToList();
            var rng = Random.Shared;

            for (int i = lista.Count - 1; i > 0; i--)
            {
                int j = rng.Next(i + 1);
                (lista[i], lista[j]) = (lista[j], lista[i]);
            }

            _cartas.Clear();
            foreach (var carta in lista)
                _cartas.Push(carta);
        }

        public Carta PuxarCarta()
        {
            if (_cartas.Count == 0)
                throw new InvalidOperationException("O baralho está vazio.");

            return _cartas.Pop();
        }

        public int Contagem => _cartas.Count;
    }
}
