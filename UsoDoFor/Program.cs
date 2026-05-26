// See https://aka.ms/new-console-template for more information

class program
{
    static void Main()
    {
        List<double> notas = new List<double>();
        int contador = 1;

        for (int i = 1; i <= 5; i++)
        {
            Console.WriteLine($"Digite a sua {contador}° nota");
            double nova = double.Parse(Console.ReadLine());

            notas.Add(nova);
            contador++;
        }
        double mediaFinal = CalcularMedia(notas);
        Console.WriteLine($"\nA sua média final é: {mediaFinal:F2}");
         
    }

    static double CalcularMedia(List<double> lista)
    {  
        if (lista == null || lista.Count == 0) return 0; // Proteção Pá

        double soma = lista.Sum();
        double media = soma / lista.Count;

        return media;
    }
}

