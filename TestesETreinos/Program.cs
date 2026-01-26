
void JogoAdivinha() 
{
    string repete = "";
    string repeteMaiuscula = "S";

    while (repeteMaiuscula == "S") 
    { 
        Console.WriteLine(@"
        ░░█ █▀█ █▀▀ █▀█   █▀▄ ▄▀█   ▄▀█ █▀▄ █ █░█ █ █▄░█ █░█ ▄▀█
        █▄█ █▄█ █▄█ █▄█   █▄▀ █▀█   █▀█ █▄▀ █ ▀▄▀ █ █░▀█ █▀█ █▀█
                         ");

        Random rd = new Random();
        int numMaquina = rd.Next(1,100);

        Console.WriteLine();
        Console.WriteLine("Bem vindo(a) ao jogo, você terá que tentar adivinhar o número que eu escolher de 0 a 100");
        Console.WriteLine("Vamos começar");

        string numUsuario = "";
        int numUsuarioNumerico = 1;

        while (numUsuarioNumerico != numMaquina) 
        {
            Console.Write("Digite um número de 1 a 100: ");
            numUsuario = Console.ReadLine();
            numUsuarioNumerico = int.Parse(numUsuario);
             
            while (numUsuarioNumerico < 1 || numUsuarioNumerico > 100)
            {
                Console.WriteLine();
                Console.WriteLine("Número invalido, Digite apenas de 1 a 100");
                Console.Write("Novamente,digite um número de 1 a 100: ");
                numUsuario = Console.ReadLine();
                numUsuarioNumerico = int.Parse(numUsuario);
            }

            if (numUsuarioNumerico < numMaquina)
            {
                Console.Write("Errou, meu número é maior\n");
                Console.WriteLine();
            }
            else if (numUsuarioNumerico > numMaquina)
            {
                Console.Write("Errou, meu número é menor\n");
                Console.WriteLine();
            }
        
        }
        Console.WriteLine("Parabens, você acertou o número!!");
        Console.Write("Deseja jogar de novo? (S/N) ");
        repete = Console.ReadLine();
        repeteMaiuscula = repete.ToUpper();

        if (repeteMaiuscula == "N")
        {
            Console.WriteLine("Muito obrigada por jogar, até a próxima!");
        }
        
        
    }
}

JogoAdivinha();