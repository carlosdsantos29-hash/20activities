using System.Threading.Channels;

internal class Program
{ 
    private static void Main(string[] args)
    {
        for (int i = 1; i <= 50; i++)
        {
            if (i % 2 == 0)
            {
                Console.WriteLine(i);
            }
        }
        Console.WriteLine("\n----------------");


        //CONTAGEM REGRESSIVA


        int num;
        Console.WriteLine("Digite um numero:");
        num = int.Parse(Console.ReadLine());

        Console.WriteLine("contagem regressiva:");
        for (int i = num; i >= 0; i--)
        {
            Console.WriteLine($"{i}");
        }
        Console.WriteLine("\n----------------");

        //SOMA DE INTERVALOS

        Console.Write("Digite o início: ");
        int inicio = int.Parse(Console.ReadLine());

        Console.Write("Digite o fim: ");
        int fim = int.Parse(Console.ReadLine());

        int soma = 0;

        for (int i = inicio; i <= fim; i++)
        {
            soma += i;
        }

        Console.WriteLine($"Soma: {soma}");
        Console.WriteLine("\n----------------");

        //FATORIAL


        Console.Write("Digite um número: ");
        int num2 = int.Parse(Console.ReadLine());

        int fatorial = 1;

        for (int i = 1; i <= num2; i++)
        {
            fatorial *= i;
        }

        Console.WriteLine($"Fatorial: {fatorial}");
        Console.WriteLine("\n----------------");


        //MEDIA NOTAS


        Console.Write("Quantas notas deseja inserir? ");
        int quantidade = int.Parse(Console.ReadLine());

        double soma2 = 0;

        for (int i = 1; i <= quantidade; i++)
        {
            Console.Write($"Digite a nota {i}: ");
            double nota = double.Parse(Console.ReadLine());
            soma2 += nota;
        }

        double media = soma / quantidade;
        Console.WriteLine($"Média: {media}");
        Console.WriteLine("\n----------------");


        //POTENCIAÇÃO


        Console.Write("Digite a base: ");
        int baseNum = int.Parse(Console.ReadLine());

        Console.Write("Digite o expoente: ");
        int expoente = int.Parse(Console.ReadLine());

        int resultado = 1;

        for (int i = 0; i < expoente; i++)
        {
            resultado *= baseNum;
        }

        Console.WriteLine($"Resultado: {resultado}");
        Console.WriteLine("\n----------------");


        //DESENHO DE ESCADA


        Console.Write("Digite o tamanho da escada: ");
        int x = int.Parse(Console.ReadLine());

        for (int i = 1; i <= x; i++)
        {
            Console.WriteLine(new string('*', i));
            Console.WriteLine("\n");
        }


        //NUM PRIMO


        Console.Write("Digite um número: ");
        int num3 = int.Parse(Console.ReadLine());

        bool primo = true;

        if (num3 <= 1)
        {
            primo = false;
        }
        else
        {
            for (int i = 2; i < num3; i++)
            {
                if (num3 % i == 0)
                {
                    primo = false;
                    break;
                }
            }
        }
        Console.WriteLine(primo ? "É primo" : "Não é primo\n");
        Console.WriteLine("\n----------------");


        //FIBONACCI


        int a = 0, b = 1;

        Console.WriteLine(a);
        Console.WriteLine(b);

        for (int i = 2; i < 15; i++)
        {
            int c = a + b;
            Console.WriteLine(c);
            a = b;
            b = c;
        }
        Console.WriteLine("\n----------------");

        //Múltiplos de 3 e 5


        for (int i = 1; i <= 100; i++)
        {
            if (i % 3 == 0 && i % 5 == 0)
            {
                Console.WriteLine(i);
            }
        }
        Console.WriteLine("\n----------------");
    }
}