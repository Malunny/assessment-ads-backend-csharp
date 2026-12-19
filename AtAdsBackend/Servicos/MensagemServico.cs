namespace AtAdsBackend.Servicos;

public class MensagemServico
{
    private readonly string _caminhoDeLogs = Path.Combine(Projeto.Diretorio, "Mensagens");
    public static List<string> MensagensEmMemoria = new();
    public string MontarMensagem(string mensagem)
    {
        return $"[INFO] - {mensagem}" + Environment.NewLine;
    }
    public void LogToConsole(string mensagem)
    {
        Console.Write(MontarMensagem(mensagem));
    }

    public void LogToFile(string mensagem)
    {
        var mensagemFormatada = MontarMensagem(mensagem);
        var caminhoDoArquivo = Path.Combine(_caminhoDeLogs, "mensagens.txt");

        Directory.CreateDirectory(_caminhoDeLogs);
        
        File.AppendAllText(caminhoDoArquivo, mensagemFormatada);
    }

    public List<string> LerArquivoDeMensagens()
    {
        var caminhoDoArquivo = Path.Combine(_caminhoDeLogs, "mensagens.txt");
        return File.ReadAllText(caminhoDoArquivo).Split(Environment.NewLine).ToList();
    }

    public void LogToMemory(string mensagem)
    {
        var mensagemFormatada = MontarMensagem(mensagem);
        MensagensEmMemoria.Add(mensagemFormatada);
    }
}
