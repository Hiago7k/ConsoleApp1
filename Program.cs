using System;
//Criando um Programa que advinha o numero

//gerar um numero aleatorio de 1 a 100
Random random = new Random(); // instancia da classe Random Aleatorio
int numeroSecreto = random.Next(1, 100); // gera um numero aleatorio entre 1 e 100
Console.WriteLine(numeroSecreto); //apenas para teste

Console.WriteLine("Bem vindo ao jogo de Numero Aleatorio");
Console.WriteLine("Tente advinhar um numero de 1 a 100");

bool jogarNovamente = true;
while (jogarNovamente) // Loop para jogar novamente
{ 
        Console.WriteLine("Digite um numero :");
        int numeroUsuario = Convert.ToInt32(Console.ReadLine());

        if (numeroSecreto > numeroUsuario)
        {
            Console.WriteLine($"{numeroUsuario} O Numero e maior");
        } if (numeroSecreto < numeroUsuario)
        {
            Console.WriteLine($"{numeroUsuario} O Numero e menor");
        }
        else
        {
            Console.WriteLine($"Parabanes!!! {numeroUsuario} Voce acertou o Numero");
            jogarNovamente = false; // Sair do loop
    }
}
