namespace AppPartialClass.model;

public partial class Usuario
{
    // Campo estático para controlar o ID na memória
    private static int _contadorId = 0;

    public int Id { get; init; }
    public string Nome { get; set; }

    private string _senha;

    public Usuario(string nome, string senha)
    {
        // Lógica de autoincremento: cada nova instância soma 1 ao contador
        Id = ++_contadorId;
        Nome = nome;
        _senha = senha;

        OnUsuarioCriado();
    }

    partial void OnUsuarioCriado();
}
