using JogoDeCartas.Core.Interfaces;
using JogoDeCartas.Core.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JogoDeCartas.Core
{
    public abstract class Jogo
    {
        protected List<Jogador> Jogadores = new List<Jogador>();
        protected Baralho Baralho;
        protected IRuleSet RuleSet;

        protected Jogo(IRuleSet ruleSet)
        {
            RuleSet = ruleSet;
        }

        public void AddJogador(Jogador jogador) 
        { 
            Jogadores.Add(jogador);
        }

        public virtual void Start()
        {
            Baralho = Baralho.CriarBaralhoGenerico52Cartas();
            Baralho.Embaralhar();

            var rodada = new Rodada(Jogadores, Baralho);

            RuleSet.OrganizarRodada(rodada);

            JogarRodada(rodada);
        }

        protected virtual void JogarRodada(Rodada rodada) 
        { 
            foreach (var jogador in rodada.Jogadores)
            {
                RuleSet.ExecutarRodada(rodada, jogador);
            }

            var vencedor = RuleSet.DeterminarVencedor(rodada);

            Console.WriteLine($"Vencedor: {vencedor}");
        }
    }
}
