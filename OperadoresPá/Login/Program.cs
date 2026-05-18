// See https://aka.ms/new-console-template for more information
Console.WriteLine("Digite a senha");
string senhaDig = Console.ReadLine();
string senhaFixa = "123456";
if(senhaDig == senhaFixa)
{
    Console.WriteLine("Login realizado!");
}
else
{
     Console.WriteLine("Senha inválida!");
}
