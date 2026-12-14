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
            Console.Clear();
            Console.WriteLine("--------Sistema de Biblioteca--------");
            ExibirMenu();
            int selecaoMenu = LerInteiro("Escolha uma opção: ", 0, 2);
            
            if (selecaoMenu == 0) // Termina loop do sistema.
            {
                Console.WriteLine("\nObrigado por usar o sistema!");
                break;
            }

            switch (selecaoMenu)
            {
                case 1:
                    CadastrarLivro(livros);
                    break;
                case 2:
                    ListarLivros(livros);
                    break;
            }

            Console.Write("Pressione qualquer tecla para continuar. ");
            Console.ReadKey();
        }
    }
    static void ExibirMenu()
    {
        Console.WriteLine("1. Cadastrar livro");
        Console.WriteLine("2. Listar livros");
        Console.WriteLine("0. Sair");
    }

    // Método para garantir que o usuário irá digitar um valor correto.
    static int LerInteiro(string mensagem, int minimo, int maximo) 
    {
        while (true)
        {
            Console.Write(mensagem);
            string entrada = Console.ReadLine() ?? "";
            if (int.TryParse(entrada, out int valor) && valor >= minimo && valor <= maximo)
                return valor;

            Console.WriteLine("Entrada inválida.");
        }
    }

    // Método para garantir que o usuário irá digitar o texto corretamente.
    static string LerTexto(string mensagem)
    {
        while (true)
        {
            Console.Write(mensagem);
            string? texto = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(texto))
                return texto.Trim();
            
            Console.WriteLine("Este campo não pode ficar vazio.");
        }
    }

    static void CadastrarLivro(List<Livro> livros)
    {
        Console.WriteLine("\n-----Cadastro de livro-----");
        string titulo = LerTexto("Digite o título do livro: ");
        string autor = LerTexto("Digite o nome do autor: ");
        int ano = LerInteiro("Digite o ano do livro: ", 1, DateTime.Now.Year);
        livros.Add(new Livro(titulo, autor, ano));
        Console.WriteLine("Livro cadastrado com sucesso!\n");
    }

    static void ListarLivros(List<Livro> livros)
    {
        if (livros.Count == 0)
        {
            Console.WriteLine("\nNenhum livro cadastrado.\n");
        }
        else
        {
            Console.WriteLine("\n-----Listagem de livros-----");
            foreach (Livro livro in livros)
            {
               string status = livro.Disponivel ? "Disponível" : "Emprestado";
               Console.WriteLine($"{livro.Id} - {livro.Titulo} ({livro.Autor}, {livro.Ano}) - {status}");
            }
            Console.WriteLine();
        }
    }
}
