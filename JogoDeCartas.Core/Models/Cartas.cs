using JogoDeCartas.Core.Enums;

namespace JogoDeCartas.Core.Models
{
    public class Cartas
    {
        public Naipes Naipes { get; }
        public Ranks Ranks { get; }

        public Cartas(Naipes naipes, Ranks ranks) {
            Naipes = naipes;
            Ranks = ranks;
        }

        public override string ToString() {
            return $"{Ranks} de {Naipes}";
        }
    }
}
