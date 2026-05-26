// See https://aka.ms/new-console-template for more information

while (true)
{
    Console.WriteLine("Digite o primeiro número: ");
    if (double.TryParse(Console.ReadLine(), out double resultado) || Console.ReadLine() == null)
    {
        break;
    }
    Console.WriteLine("Sua resposta é inválida! ");
    
}
double num1 = double.Parse(Console.ReadLine());

//Console.WriteLine("Digite o segundo número: ");
//double num2 = double.Parse(Console.ReadLine());
while (true)
{
    Console.WriteLine("Digite o segundo número: ");
    if (double.TryParse(Console.ReadLine(), out double resultado) || Console.ReadLine() == null)
    {
        break;
    }
    Console.WriteLine("Sua resposta é inválida! ");
    
}
double num2 = double.Parse(Console.ReadLine());


Console.WriteLine("Qual operação você deseja realizar? ");
string operacao = Console.ReadLine();


double Somar(double n1, double n2) => n1 + n2;
double Subtrair(double n1, double n2) => n1 - n2;
double Multiplicar(double n1, double n2) => n1 * n2;
double Dividir(double n1, double n2) => n1 / n2;
double Resto(double n1, double n2) => n1 % n2;


if(operacao == "+")
{
    Console.WriteLine($"Resultado: {Somar(num1, num2)}");
}else if(operacao == "-")
{
    Console.WriteLine($"Resultado: {Subtrair(num1, num2)}");
}else if(operacao == "*")
{
    Console.WriteLine($"Resultado: {Multiplicar(num1, num2)}");
}else if(operacao == "/")
{
    if(num2 != 0)
    {
        Console.WriteLine($"Resultado: {Somar(num1, num2)}");
    }
    else
    {
        Console.WriteLine("ERRO! Não é possivel dividdir com denominador 0");
    }
}
else
{
    Console.WriteLine($"Resultado: {Resto(num1, num2)}");
}