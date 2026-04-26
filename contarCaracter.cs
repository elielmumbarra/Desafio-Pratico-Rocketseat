namespace HelloWord;
class contarCaracter
{
    static void Main()
    {
        Console.WriteLine("Quantidade de caracteres que a palavra inserida tem");
        Console.WriteLine("");
        Console.WriteLine("Digite uma frase:");
        string frase = Console.ReadLine();

        string fraseSemEspacos = frase.Replace(" ", "");
        int quantidadeCaracteres = fraseSemEspacos.Length;

        Console.WriteLine("A quantidade de caracter é " + quantidadeCaracteres);
    }

}