namespace SistemaBiblioteca;
class Program
{
    const int LimiteEmprestimos = 3;
    static void Main(string[] args)
    {
        List<Livro> livros = [];
        livros.Add(new Livro("O Pequeno Príncipe", "Antoine de Saint-Exupéry", 1943));
        livros.Add(new Livro("A Guerra dos Tronos", "George R. R. Martin", 1996));

        List<Usuario> usuarios = [];
        usuarios.Add(new Usuario("João Matheus", "joao@gmail.com"));
        usuarios.Add(new Usuario("Ana Julia", "ana@gmail.com"));

        List<Emprestimo> emprestimos = [];

        while (true) // Loop do sistema
        {
            Console.Clear();
            Console.WriteLine("--------Sistema de Biblioteca--------");
            ExibirMenu();
            int selecaoMenu = LerInteiro("Escolha uma opção: ", 0, 7);
            
            if (selecaoMenu == 0) // Termina loop do sistema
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
                case 5:
                    EmprestarLivro(livros, usuarios, emprestimos);
                    break;
                case 6:
                    DevolverLivro(livros, emprestimos);
                    break;
                case 7:
                    ListarEmprestimosAtivos(livros, usuarios, emprestimos);
                    break;
            }

            Console.Write("Pressione qualquer tecla para continuar. ");
            Console.ReadKey();
        }
    }

    // Método para garantir que o usuário irá digitar um valor correto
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

    // Método para garantir que o usuário irá digitar o texto corretamente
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
        Console.WriteLine("5. Emprestar livro\n6. Devolver livro");
        Console.WriteLine("7. Ver empréstimos ativos\n0. Sair");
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

    static Livro? BuscarLivro(List<Livro> livros)
    {
        while (true) // Loop para digitação correta de um Id de Livro
        {
            int livroId = LerInteiro("Digite o ID do livro (0 para cancelar): ", 0, int.MaxValue);
            if (livroId == 0)
            {
                Console.WriteLine("Operação cancelada!\n");
                return null;
            }
            Livro? livro = livros.Find(l => l.Id == livroId);
            if (livro != null)
                return livro;
            Console.WriteLine("Livro não encontrado.");
        }
    }

    static void CadastrarUsuario(List<Usuario> usuarios)
    {
        Console.WriteLine("\n-----Cadastro de usuário-----");
        string nome = LerTexto("Digite o nome do usuário: ");
        Console.Write("Digite uma forma de contato (opcional, Enter para pular): ");
        string? contato = Console.ReadLine();
        if (string.IsNullOrWhiteSpace(contato)) // Deixa contato como nulo se for vazio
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

    static Usuario? BuscarUsuario(List<Usuario> usuarios)
    {
        while (true) // Loop para digitação correta de um Id de Usuário
        {
            int usuarioId = LerInteiro("Digite o ID do usuário (0 para cancelar): ", 0, int.MaxValue);
            if (usuarioId == 0)
            {
                Console.WriteLine("Operação cancelada!\n");
                return null;
            }
            Usuario? usuario = usuarios.Find(u => u.Id == usuarioId);
            if (usuario != null)
                return usuario;
            Console.WriteLine("Usuário não encontrado.");
        }
    }

    static void EmprestarLivro(List<Livro> livros, List<Usuario> usuarios, List<Emprestimo> emprestimos)
    {
        Console.WriteLine("\n-----Emprestar livro-----");
        Usuario? usuario = BuscarUsuario(usuarios);
        if (usuario == null)
            return;
        int ativos = emprestimos.Count(e => e.UsuarioId == usuario.Id && e.DataDevolucao == null);
        if (ativos >= LimiteEmprestimos) // Usuário não pode ultrapassar limite de livros emprestados
        {
            Console.WriteLine($"Usuário já possui {LimiteEmprestimos} empréstimos ativos.\n");
            return;
        }
        
        Livro? livro = BuscarLivro(livros);
        if (livro == null)
            return;
        if (!livro.Disponivel)
        {
            Console.WriteLine($"O livro \"{livro.Titulo}\" está indisponível\n");
            return;
        }
        emprestimos.Add(new Emprestimo(livro.Id, usuario.Id));
        livro.Disponivel = false;
        Console.WriteLine($"Empréstimo de \"{livro.Titulo}\" para {usuario.Nome}!\n");
    }

    static void DevolverLivro(List<Livro> livros, List<Emprestimo> emprestimos)
    {
        Console.WriteLine("\n-----Devolver livro-----");
        Livro? livro = BuscarLivro(livros);
        if (livro == null)
            return;
        Emprestimo? emprestimo = emprestimos.Find(e => e.LivroId == livro.Id && e.DataDevolucao == null);
        if (emprestimo == null)
        {
            Console.WriteLine("Este livro não está emprestado.\n");
            return;
        }
        emprestimo.DataDevolucao = DateTime.Now;
        livro.Disponivel = true;
        Console.WriteLine($"\"{livro.Titulo}\" foi devolvido!\n");
    }

    static void ListarEmprestimosAtivos(List<Livro> livros, List<Usuario> usuarios, List<Emprestimo> emprestimos)
    {
        Console.WriteLine("\n-----Empréstimos ativos-----");
        int cont = 0;
        foreach (Emprestimo emprestimo in emprestimos)
        {
            if (emprestimo.DataDevolucao != null) continue; // Pula empréstimos já devolvidos

            Livro? livro = livros.Find(l => l.Id == emprestimo.LivroId);
            Usuario? usuario = usuarios.Find(u => u.Id == emprestimo.UsuarioId);
            if (livro == null || usuario == null) continue;

            Console.WriteLine($"\"{livro.Titulo}\" emprestado para {usuario.Nome} - {emprestimo.DataEmprestimo:dd/MM/yyyy}");
            cont++;
        }
        if (cont == 0) Console.WriteLine("Nenhum empréstimo ativo.");
        Console.WriteLine();
    }
}
