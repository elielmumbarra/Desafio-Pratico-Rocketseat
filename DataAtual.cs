namespace HelloWord;
class DataAtual
{
    static void Main()
    {
        DateTime dataAtual = DateTime.Now;

        Console.WriteLine("Escolha o formato de exibição da data:");
        Console.WriteLine("1 - Formato completo (dia da semana, dia do mês, mês, ano, hora, minutos, segundos)");
        Console.WriteLine("2 - Apenas a data no formato \"dd/MM/yyyy\"");
        Console.WriteLine("3 - Apenas a hora no formato de 24 horas");
        Console.WriteLine("4 - A data com o mês por extenso");

        string escolha = Console.ReadLine();

        switch (escolha)
        {
            case "1":
                Console.WriteLine(dataAtual.ToString("dddd, dd 'de' MMMM 'de' yyyy, HH:mm:ss"));
                break;
            case "2":
                Console.WriteLine(dataAtual.ToString("dd/MM/yyyy"));
                break;
            case "3":
                Console.WriteLine(dataAtual.ToString("HH:mm"));
                break;
            case "4":
                Console.WriteLine(dataAtual.ToString("dd 'de' MMMM 'de' yyyy", new CultureInfo("pt-PT")));
                break;
            default:
                Console.WriteLine("Opção inválida.");
                break;
        }
    }
}