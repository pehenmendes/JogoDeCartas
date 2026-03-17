# JogoDeCartas

Uma biblioteca genérica em C# para modelagem de jogos de cartas.
O objetivo do projeto é fornecer uma base reutilizável, extensível e desacoplada para implementar diferentes tipos de jogos como Poker, Truco, Blackjack, entre outros.

---

## 📦 Visão Geral

A biblioteca abstrai os principais elementos comuns a jogos de cartas:

* Cartas (`Cartas`)
* Baralho (`Baralho`)
* Mão (`Mao`)
* Jogador (`Jogador`)
* Rodada (`Rodada`)
* Jogo (`Jogo`)
* Regras (`IRuleSet`)

A lógica específica de cada jogo é separada por meio de regras customizáveis, permitindo grande flexibilidade.

---

## 🗂️ Estrutura do Projeto

```
JogoDeCartas.Core/
│
├── Jogo.cs
│
├── Models/
│   ├── Cartas.cs
│   ├── Baralho.cs
│   ├── Mao.cs
│   ├── Jogador.cs
│   └── Rodada.cs
│
├── Enums/
│   ├── Naipes.cs
│   └── Ranks.cs
│
├── Interfaces/
│   └── IRuleSet.cs
```

---

## 🧩 Componentes Principais

### 🔹 Cartas

Representa uma carta com:

* Naipe (`Naipes`)
* Valor (`Ranks`)

---

### 🔹 Baralho

Representa um baralho:

* Criação de baralho padrão (52 cartas)
* Embaralhamento
* Compra de cartas (`Draw`)

---

### 🔹 Mao

Representa a mão de um jogador:

* Adição de cartas
* Limpeza da mão
* Leitura das cartas

---

### 🔹 Jogador

Representa um jogador:

* Nome
* Mão associada

---

### 🔹 Rodada

Controla o estado de uma rodada:

* Lista de jogadores
* Baralho
* Controle de turno

---

### 🔹 Jogo (classe abstrata)

Define o fluxo base de um jogo:

* Inicialização
* Execução da rodada
* Determinação de vencedor

---

### 🔹 IRuleSet (interface)

Define as regras do jogo:

```csharp
void OrganizarRodada(Round round);
void ExecutarVez(Round round, Player player);
Jogador DeterminarVencedor(Round round);
```

Isso permite criar diferentes jogos sem alterar o núcleo da biblioteca.

---

## ▶️ Exemplo de Uso

### Implementando uma regra simples (High Card)

```csharp
public class HighCardRuleSet : IRuleSet
{
    public void OrganizarRodada(Rodada rodada)
    {
        foreach (var jogador in rodada.Jogadores)
        {
            player.Mao.Clear();
            player.Mao.AddCarta(rodada.Baralho.PuxarCarta());
        }
    }

    public void ExecutarVez(Rodada rodada, Jogador jogador)
    {
        Console.WriteLine($"{jogador.Nome}: {jogador.Mao}");
    }

    public Player DeterminarVencedor(Rodada rodada)
    {
        return rodada.Jogadores
            .OrderByDescending(p => p.Mao.Cartas.Max(c => (int)c.Ranks))
            .First();
    }
}
```

---

### Criando o jogo

```csharp
public class HighCardGame : Jogo
{
    public HighCardGame() : base(new HighCardRuleSet()) { }
}
```

---

### Executando

```csharp
var jogo = new HighCardGame();

jogo.AddJogador(new Jogador("Alice"));
jogo.AddJogador(new Jogador("Bob"));

jogo.Start();
```

---

## 🧠 Conceitos Aplicados

* Programação orientada a objetos (OOP)
* Princípio da responsabilidade única (SRP)
* Inversão de dependência (DIP)
* Strategy Pattern (via `IRuleSet`)
* Baixo acoplamento e alta coesão

---

## 🚀 Possíveis Extensões

* Sistema de apostas (pot, fichas)
* Múltiplas rodadas e partidas
* Eventos (ex: ao comprar carta, fim de rodada)
* Inteligência artificial para jogadores
* Persistência de estado
* Interface gráfica (UI)
* Suporte a jogos específicos (Poker, Truco, Blackjack)

---

## 📄 Licença

Este projeto pode ser utilizado livremente para fins educacionais e comerciais.
Sinta-se à vontade para modificar e expandir conforme necessário.

---

## 🤝 Contribuição

Contribuições são bem-vindas!
Sugestões de melhoria, novos jogos e refatorações são incentivadas.

---

## 📌 Objetivo

Fornecer uma base sólida e flexível para acelerar o desenvolvimento de jogos de cartas em C#, evitando reimplementação de lógica comum.

---

## 👥 Integrantes
- Pedro Henrique Mendes dos Santos - RM555332
