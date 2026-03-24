using JogoDeCartas.Core.Enums;

namespace JogoDeCartas.Core.Models
{
    public readonly record struct Carta(Naipe Naipe, Valor Valor)
    {
        
        public override string ToString() {
            return $"{Valor} de {Naipe}";
        }
    }
}
