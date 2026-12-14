namespace SistemaBiblioteca;
class Program
{
    static void Main(string[] args)
    {
        List<Livro> livros = [];
        livros.Add(new Livro("O Pequeno Príncipe", "Antoine de Saint-Exupéry", 1943));
        livros.Add(new Livro("A Guerra dos Tronos", "George R. R. Martin", 1996));

        while (true) // Loop do sistema.
        {
            // Console.Clear
            Console.WriteLine("--------Sistema de Biblioteca--------");
            ExibirMenu();
            int selecaoMenu = LerInteiro("Escolha uma opção: ", 0, 2);
            
            if (selecaoMenu == 0) // Termina loop do sistema.
            {
                Console.WriteLine("\nObrigado por usar o sistema!");
                break;
            }

            switch (selecaoMenu) // Switch para a seleção do menu.
            {
                case 1:
                    break;
                case 2:
                    break;
            }
        }
    }
    static void ExibirMenu() // Exibe menu do sistema.
    {
        Console.WriteLine("1. Cadastrar livro");
        Console.WriteLine("2. Listar livros");
        Console.WriteLine("0. Sair");
    }

    // Loop para garantir que o usuário irá digitar um valor correto.
    static int LerInteiro(string mensagem, int minimo, int maximo) 
    {
        Console.Write(mensagem);
        while (true)
        {
            string entrada = (Console.ReadLine() ?? "");
            if (int.TryParse(entrada, out int valor) && valor >= minimo && valor <= maximo)
            {
                return valor;
            }
            else
            {
                Console.Write("Entrada inválida. Digite novamente: ");
            }
        }
    }
}
