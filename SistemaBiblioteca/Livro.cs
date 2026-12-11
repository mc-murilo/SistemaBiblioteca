namespace SistemaBiblioteca;
public class Livro
{
    private static int _proximoId = 1;
    public int Id { get; private set; }
    public string Titulo { get; set; } = "";
    public string Autor { get; set; } = "";
    public int Ano { get; set; }
    public bool Disponivel { get; set; }

    public Livro(string titulo, string autor, int ano) // Construtor
    {
        Id = _proximoId++;
        Titulo = titulo;
        Autor = autor;
        Ano = ano;
        Disponivel = true;
    }
}