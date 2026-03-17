using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace JogoDeCartas.Core.Models
{
    public class Jogador
    {
        public string Nome { get; }
        public Mao Mao { get; } = new Mao();

        public Jogador(string nome) 
        {
            Nome = nome;
        }

        public override string ToString()
        {
            return Nome;
        }
    }
}
