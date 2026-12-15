using System.ComponentModel.DataAnnotations;

namespace AtAdsBackend.Servicos.Pedidos;

public class PedidoDeCasdastroDeCliente
{
    [Required(ErrorMessage = "O nome é obrigatório.")]
    [MinLength(2, ErrorMessage = "O nome do cliente deve ter pelo menos 2 letras.")]
    public string Nome { get; set; }
    [Required(ErrorMessage = "O email é obrigatório.")]
    [EmailAddress(ErrorMessage = "O campo deve ter formato de email.")]
    public string Email { get; set; }
}