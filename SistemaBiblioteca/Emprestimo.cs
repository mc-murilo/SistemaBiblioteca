namespace SistemaBiblioteca;
public class Emprestimo
{
    private static int _proximoId = 1;
    public int Id { get; private set; }
    public int LivroId { get; private set; }
    public int UsuarioId { get; private set; }
    public DateTime DataEmprestimo { get; private set; }
    public DateTime? DataDevolucao { get; set; }

    public Emprestimo(int livroId, int usuarioId) // Construtor
    {
        Id = _proximoId++;
        LivroId = livroId;
        UsuarioId = usuarioId;
        DataEmprestimo = DateTime.Now;
    }
}