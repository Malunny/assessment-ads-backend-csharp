using AtAdsBackend.Servicos;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace AtAdsBackend.Pages;

public class LerMensagensEmArquivo(MensagemServico mensagemServico) : PageModel
{
    public List<string> Mensagens { get; set; } = new();
    public void OnGet()
    {
        Mensagens = mensagemServico.LerArquivoDeMensagens();
    }
}