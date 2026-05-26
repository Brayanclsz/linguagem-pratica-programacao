//Código com utilização de métodos  

bool calculando = true;
while (calculando == true)
{
    double numero1 = LerNumero("Digite o primeiro número:");
    double numero2 = LerNumero("Digite o segundo número:");

    ExibirMenu();

    int opcao = int.Parse(Console.ReadLine());

    Calcular(opcao, numero1, numero2);


    Console.WriteLine("Deseja calcular mais? ");
    string resp = Console.ReadLine().ToLower();
    if(resp == "sim")
    {
        calculando = true;
    }
    else if(resp == "nao")
    {
        calculando = false;
    }
    else
    {
        Console.WriteLine("Resposta Inválida");
    }
}

 //Métodos
static double LerNumero(string mensagem)
{
    Console.WriteLine(mensagem);
    return double.Parse(Console.ReadLine());
}

static void ExibirMenu()
{
    Console.WriteLine("Escolha a operação:");
    Console.WriteLine("1 - Soma");
    Console.WriteLine("2 - Subtração");
    Console.WriteLine("3 - Multiplicação");
    Console.WriteLine("4 - Divisão");
    Console.WriteLine("5 - Média");
    Console.WriteLine("6 - Dobro");
    Console.WriteLine("7 - Resto de divisão");
    Console.WriteLine("8 - Potência");
    Console.WriteLine("9 - Par ou ímpar");
    Console.WriteLine("10 - Raiz Quadrada");
    Console.WriteLine("11 - Raiz");
}

static void Calcular(int opcao, double numero1, double numero2)
{
    switch (opcao)
    {
        case 1:
            Console.WriteLine($"Resultado: {Somar(numero1, numero2):F2}");
            break;
        case 2:
            Console.WriteLine($"Resultado: {Subtrair(numero1, numero2):F2}");
            break;
        case 3:
            Console.WriteLine($"Resultado: {Multiplicar(numero1, numero2):F2}");
            break;
        case 4:
            if(numero2 != 0){
                Console.WriteLine($"Resultado: {Dividir(numero1, numero2):F2}");
            break;
            }
            else
            {
                Console.WriteLine("Não é possível dividir por 0");
                break;
            }
            
        case 5:
            Console.WriteLine($"Resultado: {CalcularMedia(numero1, numero2):F2}");
            break;
        case 6:
            DobroDub(numero1, numero2); 
            break;
        case 7:
            Console.WriteLine($"Resultado: {RestoDivisao(numero1, numero2):F2}"); // Adicionado :F2
            break;
        case 8:
            Console.WriteLine($"Resultado: {Potencia(numero1, numero2):F2}"); // Adicionado :F2
            break;
        case 9:
            ParOuImpar(numero1, numero2);
            break;
        case 10:
            RaizQuadrada(numero1, numero2);
            break;
        case 11: // CORRIGIDO: Recuo e chaves alinhados corretamente
            Console.WriteLine($"Resultado: {RaizDaDupla(numero1, numero2):F2}");
            break;
        default: // CORRIGIDO: Recuo e chaves alinhados corretamente
            Console.WriteLine("Opção inválida.");
            break;
    }
} // CORRIGIDO: Chave de fechamento do método alinhada

static double Somar(double numero1, double numero2)
{
    return numero1 + numero2;
}

static double Subtrair(double numero1, double numero2)
{
    return numero1 - numero2;
}

static double Multiplicar(double numero1, double numero2)
{
    return numero1 * numero2;
}

static double Dividir(double numero1, double numero2)
{
    return numero1 / numero2;
}

static double CalcularMedia(double n1, double n2) 
{
    return (n1 + n2) / 2; 
}

static void DobroDub(double n1, double n2) 
{
    Console.WriteLine($"{(n1 * 2):F2} e {(n2 * 2):F2}"); 
}

static double RestoDivisao(double n1, double n2) 
{
    return (n1 % n2); 
}

static double Potencia(double n1, double n2) 
{
    return Math.Pow(n1, n2);
}

static void ParOuImpar(double n1, double n2) 
{
    if(n1 % 2 != 0 && n2 % 2 != 0)
    {
        Console.WriteLine($"Tanto {n1} quanto {n2} são ímpar");
    }else if(n1 % 2 == 0 && n2 % 2 != 0)
    {
         Console.WriteLine($"{n1} é par enquanto {n2} é ímpar");
    }else if(n1 % 2 != 0 && n2 % 2 == 0)
    {
        Console.WriteLine($"{n1} é ímpar enquanto {n2} é par");
    }
    else
    {
        Console.WriteLine($"Tanto {n1} quanto {n2} são par");
    }
            
}

static double RaizDaDupla(double n1, double n2) 
{
    return Math.Pow(n1, 1.0/ n2);
}

static void RaizQuadrada(double n1, double n2) 
{
    double resultado1 = Math.Pow(n1, 1.0 / 2);
    double resultado2 = Math.Pow(n2, 1.0 / 2);
    Console.WriteLine($"A raiz quadrada de {n1} é {resultado1:F2} e a raiz quadrada de {n2} é {resultado2:F2}"); // Adicionado :F2
}
