using System.Text.RegularExpressions;
namespace HelloWord;
class PlacaCarro
{
    static void Main()
    {
        Console.WriteLine("Digite a placa do veículo:");
        string placa = Console.ReadLine();

        if (ValidarPlaca(placa))
        {
            Console.WriteLine("Verdadeiro");
        }
        else
        {
            Console.WriteLine("Falso");
        }
    }

    static bool ValidarPlaca(string placa)
    {
        if (placa.Length != 7)
        {
            return false;
        }
        string padrao = "^[a-zA-Z]{3}[0-9]{4}$";
        Regex regex = new Regex(padrao);
        return regex.IsMatch(placa);
    }
}