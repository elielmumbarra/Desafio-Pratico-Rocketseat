namespace HelloWord;
class NomeSobrenome
{
    static void Main()
    {
        Console.WriteLine("Digite seu nome:");
        string Name = Console.ReadLine();

        Console.WriteLine("Digite seu sobrenome:");
        string surname = Console.ReadLine();

        Console.WriteLine("Seu nome completo é: " + Name + " " + surname);
    }

}