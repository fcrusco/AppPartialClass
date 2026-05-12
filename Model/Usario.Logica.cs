namespace AppPartialClass.model;

public partial class Usuario
{
    public void ExibirPerfil()
    {
        // O ID aqui vem do arquivo de Dados, mas o comportamento está aqui
        Console.WriteLine($"[PERFIL] ID: {Id} | Nome: {Nome}");
    }

    public bool Autenticar(string senhaInformada)
    {
        return _senha == senhaInformada;
    }

    partial void OnUsuarioCriado()
    {
        Console.WriteLine($"[SISTEMA]: Usuário #{Id} criado com sucesso.");
    }
}
