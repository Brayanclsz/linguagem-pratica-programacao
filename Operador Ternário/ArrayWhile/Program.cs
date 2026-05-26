// See https://aka.ms/new-console-template for more information

// string[] meses = {
//     "Janeiro", 
//     "Fevereiro", 
//     "Março", 
//     "Abril"
// };

// int contador = 0;

// while(contador <= meses.Length)
// {
//     Console.WriteLine(meses[contador]);

//     contador ++;
// };

using System.Diagnostics.Contracts;

String[] usuarios = new string[50];

bool sair = true;
int contador = 0;

while (sair)
{
    Console.WriteLine("1 - Cadastrar: ");
    Console.WriteLine("2 - Listar: ");
    Console.WriteLine("3 - Sair: ");
    Console.WriteLine("Escolha uma das opções: ");

    string op = Console.ReadLine();
    
    switch (op)
    {
        case "1":
            Console.WriteLine("Digite o nome do usuario: ");
            string noomeUsuario = Console.ReadLine();

            usuarios[contador] = noomeUsuario;
            contador ++;
            break;
        
        case "2":
            Console.WriteLine("Segue a lista atual: ");
            int contadorInterno = 0;

            while(contadorInterno <= usuarios.Length)
            {
                if(usuarios[contadorInterno] != null)
                {
                    Console.WriteLine(usuarios[contadorInterno]);
                }
                contadorInterno ++;
            }
            break;

        default:
            sair = false;
            break;
    }
}
