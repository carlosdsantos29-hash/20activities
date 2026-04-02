internal class Program
{
    private static void Main(string[] args)
    {
        string[] nomes = { "Ana", "Carlos", "João", "Maria", "Pedro" };

        foreach (string nome in nomes)
        {
            Console.WriteLine("Bem-vindo, " + nome);
        }
        Console.WriteLine("\n----------------------");

        //SOMA DE ARRAYS

        int[] numeros = { 1, 2, 3, 4, 5 };

        int soma = 0;

        foreach (int n in numeros)
        {
            soma += n;
        }

        Console.WriteLine("Soma: " + soma);
        Console.WriteLine("\n----------------------");

        //MAIOR VALOR

        double[] valores = { 2.5, 7.3, 1.8, 9.6, 4.2 };

        double maior = valores[0];

        foreach (double v in valores)
        {
            if (v > maior)
            {
                maior = v;
            }
        }

        Console.WriteLine("Maior valor: " + maior);
        Console.WriteLine("\n----------------------");

        //CONTAGEM CHAR

        Console.Write("Digite uma frase: ");
        string frase = Console.ReadLine();

        int contador = 0;

        foreach (char c in frase)
        {
            if (char.IsLetter(c))
            {
                contador++;
            }
        }

        Console.WriteLine("Quantidade de letras: " + contador);
        Console.WriteLine("\n----------------------");

        //FILTRAR POSITIVOS

        List<int> numeros2 = new List<int> { -5, 3, -2, 8, 0, 7 };

        foreach (int n in numeros2)
        {
            if (n > 0)
            {
                Console.WriteLine(n);
            }
        }
        Console.WriteLine("\n----------------------");

        //INVERSAO STRING

        Console.Write("Digite uma palavra: ");
        string palavra = Console.ReadLine();

        string invertida = "";

        foreach (char c in palavra)
        {
            invertida = c + invertida;
        }

        Console.WriteLine("Invertida: " + invertida);
        Console.WriteLine("\n----------------------");

        //LISTA DE PREÇOS

        double[] precos = { 10.0, 20.0, 30.0 };

        foreach (double preco in precos)
        {
            double novoPreco = preco * 1.10;
            Console.WriteLine("Novo preço: " + novoPreco);
        }
        Console.WriteLine("\n----------------------");

        //VERIFICAR ITEM NA LISTA

        List<string> frutas = new List<string> { "Maçã", "Banana", "Uva", "Laranja" };

        Console.Write("Digite uma fruta: ");
        string busca = Console.ReadLine();

        bool encontrada = false;

        foreach (string fruta in frutas)
        {
            if (fruta.ToLower() == busca.ToLower())
            {
                encontrada = true;
                break;
            }
        }

        Console.WriteLine(encontrada ? "Fruta encontrada!" : "Fruta não encontrada.");
        Console.WriteLine("\n----------------------");

        //PARES IMPARES

        int[] numeros3 = { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 };

        Console.WriteLine("Pares:");
        foreach (int n in numeros3)
        {
            if (n % 2 == 0)
            {
                Console.WriteLine(n);
            }
        }

        Console.WriteLine("Ímpares:");
        foreach (int n in numeros3)
        {
            if (n % 2 != 0)
            {
                Console.WriteLine(n);
            }
        }
        Console.WriteLine("\n----------------------");
    }
}