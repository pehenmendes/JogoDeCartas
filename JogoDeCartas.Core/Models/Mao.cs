using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JogoDeCartas.Core.Models
{
    public class Mao
    {
        protected List<Cartas> _cartas = new List<Cartas>();

        public IReadOnlyList<Cartas> Cartas => _cartas;

        public void AddCarta(Cartas cartas)
        {
            _cartas.Add(cartas);
        }

        public void Limpar()
        {
            _cartas.Clear();
        }

        public override string ToString()
        {
            return string.Join(", ", _cartas.Select(c => c.ToString()));
        }
    }
}
