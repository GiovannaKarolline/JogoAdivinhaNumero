Console.WriteLine("Adivinhe o número entre 0 e 100. Digite seu palpite:");
int palpite = Convert.ToInt32(Console.ReadLine());

Random geraNumero = new Random();

int numeroGerado = geraNumero.Next(100);
do
    {
    if (palpite > -1 && palpite < 101)
    {
            if(palpite > numeroGerado)
            {
                Console.WriteLine("\nO palpite está acima do número gerado.");
            }else if (palpite == numeroGerado)
            {
                Console.WriteLine("\n********* Parabéns! Você acertou o número gerado. *********");
                return;
            }
            else
            {
                Console.WriteLine("\nO palpite está abaixo do número gerado.");
            }
            Console.WriteLine("\nDigite um novo palpite:");
            palpite = Convert.ToInt32(Console.ReadLine());
    }
    else
    {
        Console.WriteLine("\nNúmero fora da faixa!");
        Console.WriteLine("\nDigite um novo palpite:");
        palpite = Convert.ToInt32(Console.ReadLine());
    }
} while (true);