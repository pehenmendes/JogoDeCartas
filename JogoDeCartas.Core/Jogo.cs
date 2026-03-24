using JogoDeCartas.Core.Entities;
using JogoDeCartas.Core.Interfaces;
using JogoDeCartas.Core.Models;
using JogoDeCartas.Core.Partida;

namespace JogoDeCartas.Core
{
    public abstract class Jogo
    {
        protected readonly List<Jogador> Jogadores = new();
        protected readonly Dictionary<Guid, Mao> Maos = new();

        protected Baralho Baralho = null!;
        protected readonly IRuleSet RuleSet;

        protected readonly HistoricoPartida Historico = new();

        protected Jogo(IRuleSet ruleSet)
        {
            RuleSet = ruleSet;
        }

        public void AdicionarJogador(Jogador jogador)
        {
            Jogadores.Add(jogador);
            Maos[jogador.Id] = new Mao();
        }

        public ResultadoPartida Iniciar()
        {
            if (!Jogadores.Any())
                throw new InvalidOperationException("Sem jogadores");

            Baralho = Baralho.CriarBaralhoGenerico52Cartas();
            Baralho.Embaralhar();

            int numeroRodada = 1;

            while (!RuleSet.FimDePartida(Historico))
            {
                var rodada = new Rodada(Jogadores);

                RuleSet.PrepararRodada(rodada, Baralho);

                foreach (var jogador in Jogadores)
                {
                    var mao = Maos[jogador.Id];
                    RuleSet.ExecutarTurno(rodada, jogador, mao);
                }

                var resultado = rodada.Finalizar(RuleSet.DeterminarVencedorRodada);

                Historico.Adicionar(new RodadaHistorico(numeroRodada++, resultado));
            }

            var vencedor = RuleSet.DeterminarVencedorFinal(Historico);

            return new ResultadoPartida(vencedor, Historico.Rodadas);
        }
    }
}
