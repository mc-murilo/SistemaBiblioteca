namespace SistemaBiblioteca;
class Program
{
    static void Main(string[] args)
    {
        List<Livro> livros = [];
        livros.Add(new Livro("O Pequeno Príncipe", "Antoine de Saint-Exupéry", 1943));
        livros.Add(new Livro("A Guerra dos Tronos", "George R. R. Martin", 1996));

        livros[1].Disponivel = false;

        foreach (Livro livro in livros)
        {
            string status = livro.Disponivel ? "Disponível" : "Emprestado";
            Console.WriteLine($"{livro.Id} - {livro.Titulo} ({livro.Autor}, {livro.Ano}) - {status}");
        }
    }
}
