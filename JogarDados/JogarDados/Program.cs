using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JogarDados
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string player1, player2;
            int randomNumber = new Random().Next(1, 7); // Gera um número aleatório entre 1 e 6
            int rodadas = 3;  
            Console.Write("Insira o nome do primeiro jogador: "); 
            player1 = Console.ReadLine();
            Console.Write("Insira o nome do segundo jogador: ");
            player2 = Console.ReadLine();

            while (rodadas > 0)
            {
                Console.WriteLine($"Rodada {4 - rodadas}");
                Console.WriteLine($"{player1} jogou o dado e obteve: {randomNumber}");
                Console.WriteLine($"{player2} jogou o dado e obteve: {randomNumber}");
                if (randomNumber % 2 == 0)
                {
                    Console.WriteLine($"{player1} venceu a rodada!");
                }
                else
                {
                    Console.WriteLine($"{player2} venceu a rodada!");
                }
                rodadas--;
                randomNumber = new Random().Next(1, 7); // Gera um novo número aleatório para a próxima rodada
            }
            Console.ReadKey();
        }
    }
}

JogarDados:

Jogo de Dados em C#
Este é um programa de console em C# que simula um jogo de dados de três rodadas entre dois jogadores. O vencedor de cada rodada é determinado com base no resultado de um dado de seis lados.

⚙️ Como o Jogo Funciona
O programa solicita os nomes dos dois jogadores.

O jogo consiste em três rodadas.

A cada rodada, um número aleatório entre 1 e 6 é "jogado" para ambos os jogadores.

O vencedor da rodada é definido da seguinte forma:

Se o número do dado for par, o primeiro jogador vence.

Se o número do dado for ímpar, o segundo jogador vence.

O resultado de cada rodada é exibido na tela.

🚀 Como Usar
Para executar este programa, siga os passos abaixo:

Certifique-se de ter o .NET SDK instalado em sua máquina.

Clone este repositório para o seu computador.

Abra o projeto em um editor de código (como o Visual Studio ou VS Code).

Compile e execute o programa.

Siga as instruções exibidas no console para inserir o nome dos jogadores.

💻 Exemplo de Execução
Insira o nome do primeiro jogador: João
Insira o nome do segundo jogador: Maria
Rodada 1
João jogou o dado e obteve: 4
Maria jogou o dado e obteve: 4
João venceu a rodada!
Rodada 2
João jogou o dado e obteve: 1
Maria jogou o dado e obteve: 1
Maria venceu a rodada!
Rodada 3
João jogou o dado e obteve: 6
Maria jogou o dado e obteve: 6
João venceu a rodada!




