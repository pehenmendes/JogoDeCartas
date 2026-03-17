using JogoDeCartas.Core.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JogoDeCartas.Core.Models
{
    public class Baralho
    {
        private Stack<Cartas> _cartas;
        private static readonly Random _rng = new Random();

        public Baralho(IEnumerable<Cartas> cartas)
        {
            _cartas = new Stack<Cartas>(cartas);
        }

        public static Baralho CriarBaralhoGenerico52Cartas()
        {
            var cartas = new List<Cartas>();

            foreach (Naipes naipes in Enum.GetValues(typeof(Naipes)))
            {
                foreach (Ranks ranks in Enum.GetValues(typeof(Ranks)))
                {
                    cartas.Add(new Cartas(naipes, ranks));
                }
            }
            return new Baralho(cartas);
        }

        public void Embaralhar()
        {
            var embaralhado = _cartas.OrderBy(c => _rng.Next()).ToList();
            _cartas = new Stack<Cartas>(embaralhado);
        }

        public Cartas PuxarCarta()
        {
            if (_cartas.Count == 0)
                throw new InvalidOperationException("O baralho está vazio.");

            return _cartas.Pop();
        }

        public int Contagem => _cartas.Count;
    }
}
