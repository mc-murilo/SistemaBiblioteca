namespace SistemaBiblioteca;
public class Emprestimo
{
    private static int _proximoId = 1;
    public int Id { get; private set; }
    public int LivroId { get; private set; }
    public int UsuarioId { get; private set; }
    public DateTime DataEmprestimo { get; private set; }
    public DateTime? DataDevolucao { get; private set; }
    public bool Ativo => DataDevolucao == null;

    public Emprestimo(int livroId, int usuarioId)
    {
        Id = _proximoId++;
        LivroId = livroId;
        UsuarioId = usuarioId;
        DataEmprestimo = DateTime.Now;
    }

    public bool Devolver() // Registra data de devolução.
    {
        if (!Ativo)
            return false;

        DataDevolucao = DateTime.Now;
        return true;
    }
}