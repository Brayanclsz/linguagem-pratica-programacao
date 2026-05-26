// See https://aka.ms/new-console-template for more information


using System;
using System.Collections.Generic;


class Program
{
    static List<Usuario> listaUsuarios = new List<Usuario>();


    static void Main()
    {
        while(true)
        {
            Console.WriteLine("1 - Cadastrar usuário");
            Console.WriteLine("2 - Listar usuários");
            Console.WriteLine("3 - Excluir usuário");
            Console.WriteLine("4 - Sair\n");
            Console.WriteLine("Escolha uma das opções: \n");
            
            string op = Console.ReadLine();
           
            if (op == "1") Cadastrar();
            else if (op == "2") Listar();
            else if (op == "3") Excluir();
            else break;
        }
    }


    static void Cadastrar()
    {
        Usuario novo = new Usuario();


        Console.WriteLine("Digite o nome: ");
        novo.Nome = Console.ReadLine();


        Console.WriteLine("Digite a senha: ");
        novo.Senha = Console.ReadLine();


        listaUsuarios.Add(novo);
        Console.WriteLine("Sucesso!");
    }


    static void Listar()
    {
        Console.WriteLine("---Lista");
        foreach (var u in listaUsuarios)
        {
            Console.WriteLine($"Nome: {u.Nome} Senha: {u.Senha}");
        }
    }

    static void Excluir()
    {
        Console.WriteLine("Digite o nome do usuário que deseja excluir: ");
        string nomeBusca = Console.ReadLine();

        Usuario usuarioEncontrado = listaUsuarios.Find(u => u.Nome == nomeBusca);

        if (usuarioEncontrado != null)
        {
            listaUsuarios.Remove(usuarioEncontrado);
            Console.WriteLine("Excluído com sucesso!");
        }
        else
        {
            Console.WriteLine("Usuário não encontrado.");
        }
    }
}

class Usuario
{
    public string Nome { get; set; }
    public string Senha { get; set; }
}

