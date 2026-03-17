using JogoDeCartas.Core.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JogoDeCartas.Core.Interfaces
{
    public interface IRuleSet
    {
        void OrganizarRodada(Rodada rodada);
        void ExecutarRodada(Rodada rodada, Jogador jogador);
        Jogador DeterminarVencedor(Rodada rodada);
    }
}
