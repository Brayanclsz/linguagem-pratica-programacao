// See https://aka.ms/new-console-template for more information

bool rodando = true;

while(rodando){
    Console.WriteLine("1 - Cadastrar usuário");
    Console.WriteLine("2 - Listar usuários");
    Console.WriteLine("3 - Excluir usuário");
    Console.WriteLine("4 - Sair\n");
    Console.WriteLine("Escolha uma das opções: \n");

    string opcao = Console.ReadLine();

    switch (opcao)
    {
        case "1":
            Console.WriteLine("Sua scolha: Cadastrar Usuario\n");
            break;
    
        case "2":
            Console.WriteLine("Sua scolha: Lista Usuários\n");
            break;

        case "3":
            Console.WriteLine("Sua scolha: Cadastrar Usuario\n");
            break;

        case "4":
            Console.WriteLine("OK! Saindo do sistema!");
            rodando = false;
            break;

        default:
            Console.WriteLine("Opção inválida! Escolha um número de 1 a 4.\n");
            break;
    }
}

