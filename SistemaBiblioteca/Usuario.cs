namespace SistemaBiblioteca;
public class Usuario
{
    private static int _proximoId = 1;
    public int Id { get; private set; }
    public string Nome { get; set; } = "";
    public string? Contato { get; set; }

    public Usuario(string nome, string? contato = null) // Construtor
    {
        Id = _proximoId++;
        Nome = nome;
        Contato = contato;
    }
}