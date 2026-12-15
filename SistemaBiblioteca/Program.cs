namespace SistemaBiblioteca;
class Program
{
    static void Main(string[] args)
    {
        List<Livro> livros = [];
        livros.Add(new Livro("O Pequeno Príncipe", "Antoine de Saint-Exupéry", 1943));
        livros.Add(new Livro("A Guerra dos Tronos", "George R. R. Martin", 1996));

        List<Usuario> usuarios = [];
        usuarios.Add(new Usuario("João Matheus", "joao@gmail.com"));
        usuarios.Add(new Usuario("Ana Julia", "ana@gmail.com"));

        while (true) // Loop do sistema.
        {
            Console.Clear();
            Console.WriteLine("--------Sistema de Biblioteca--------");
            ExibirMenu();
            int selecaoMenu = LerInteiro("Escolha uma opção: ", 0, 4);
            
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
                case 3:
                    CadastrarUsuario(usuarios);
                    break;
                case 4:
                    ListarUsuarios(usuarios);
                    break;
            }

            Console.Write("Pressione qualquer tecla para continuar. ");
            Console.ReadKey();
        }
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

    static void ExibirMenu()
    {
        Console.WriteLine("1. Cadastrar livro\n2. Listar livros");
        Console.WriteLine("3. Cadastrar usuário\n4. Listar usuários");
        Console.WriteLine("0. Sair");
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

    static void CadastrarUsuario(List<Usuario> usuarios)
    {
        Console.WriteLine("\n-----Cadastro de usuário-----");
        string nome = LerTexto("Digite o nome do usuário: ");
        Console.Write("Digite uma forma de contato (opcional, Enter para pular): ");
        string? contato = Console.ReadLine();
        if (string.IsNullOrWhiteSpace(contato)) // Deixa contato como nulo se for vazio.
            contato = null;
        Usuario usuario = new(nome, contato);
        usuarios.Add(usuario);
        Console.WriteLine($"Usuário cadastrado com ID {usuario.Id}.\n");
    }

    static void ListarUsuarios(List<Usuario> usuarios)
    {
        if (usuarios.Count == 0)
        {
            Console.WriteLine("\nNenhum usuário cadastrado.\n");
        }
        else
        {
            Console.WriteLine("\n-----Listagem de usuários-----");
            foreach (Usuario usuario in usuarios)
            {
               if (usuario.Contato == null)
                    usuario.Contato = "Não informado";
               Console.WriteLine($"{usuario.Id} - {usuario.Nome}\nContato: {usuario.Contato}");
            }
            Console.WriteLine();
        }
    }
}
