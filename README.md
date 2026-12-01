# Desafio Matemático – Melhorias – TDE 2 (Exercício Prático 02)

Aplicativo .NET MAUI (.NET 10) feito a partir do app Desafio Matemático (MathGame) da aula, com as melhorias pedidas no Exercício Prático 02. O projeto mantém o nome `MathGame` do app original.

**Aluno:** Erick Bieniek – Ciência da Computação – URI Erechim

## Funcionalidades do jogo

- **4 operações:** Adição, Subtração, Multiplicação e Divisão. O jogador escolhe quais quer usar (CheckBox), e precisa marcar pelo menos uma.
- **3 níveis de dificuldade** (RadioButton):
  - Fácil: números de 1 a 10
  - Médio: números de 1 a 50
  - Difícil: números de 1 a 100
- **Pontuação:** pontos base pela dificuldade (Fácil 10, Médio 20, Difícil 30) + bônus por velocidade (1 ponto por segundo que sobrou no timer).
- **Timer:** 30 segundos por questão, com barra de tempo. Se o tempo acabar, a questão conta como erro.
- **10 questões por partida**, com "Questão X de 10" e barra de progresso.

## Recursos técnicos

- **Validação de entrada:** o campo de resposta só aceita números (o que não for dígito é removido enquanto digita) e não deixa confirmar vazio.
- **Timer dinâmico:** a barra fica verde, laranja com 15 segundos ou menos e vermelha com 5 segundos ou menos.
- **Geração aleatória** das questões só com as operações escolhidas. Na subtração o resultado nunca é negativo e na divisão o resultado é sempre exato.
- **Feedback imediato:** depois de cada resposta mostra "Correto! +N pontos" ou "Errado! A resposta era X", com imagem.
- **Estatísticas finais:** pontuação, acertos, erros, aproveitamento (%) e classificação:
  - 90% ou mais: Excelente!
  - 70% a 89%: Muito Bom!
  - 50% a 69%: Regular
  - abaixo de 50%: Precisa Melhorar

## Telas

| Página | O que faz |
|---|---|
| `MainPage` | escolha da dificuldade e das operações, botão para iniciar |
| `GamePage` | as 10 questões, timer, pontuação, acertos e erros |
| `ResultPage` | estatísticas finais, classificação e botão para jogar de novo |

A classe `GameSettings` guarda a configuração escolhida e o resultado da partida para passar entre as páginas.

## Como executar

1. Abrir `MathGame.slnx` no Visual Studio 2026 (workload .NET MAUI).
2. Selecionar um emulador Android.
3. Executar (F5).
