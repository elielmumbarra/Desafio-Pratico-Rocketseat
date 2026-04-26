namespace HelloWord;
class doubleretorne
{
    static void Main()
    {
        Console.WriteLine("Insira um valor:");
        string input1 = Console.ReadLine();
        double valor1;
        valor1 = double.Parse(input1);

        Console.WriteLine("Insira outro valor:");
        string input2 = Console.ReadLine();
        double valor2;
        valor2 = double.Parse(input2);

        var resultadoSoma = valor1 + valor2;
        Console.WriteLine("A soma do valor é: " + resultadoSoma);

        var resultadoSubtracao = valor1 - valor2;
        Console.WriteLine("A subtração do valor é: " + resultadoSubtracao);

        var resultadoMultiplicacao = valor1 * valor2;
        Console.WriteLine("A multiplicação do valor é: " + resultadoMultiplicacao);

        if (valor2 == 0)
        {
            Console.WriteLine("Impossivel dividir por 0");
        }
        else
        {
            var resultadoDivisao = valor1 / valor2;
        }

        var resultadoMedia = valor1 + valor2 / 2;
        Console.WriteLine("A media do valor é: " + resultadoMedia);


    }

}