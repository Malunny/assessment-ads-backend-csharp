using System.ComponentModel.DataAnnotations;

namespace AtAdsBackend.Servicos.Pedidos;

public class PedidoDeSalvarDestino
{
    public int Id { get; set; }
    [Required(ErrorMessage = "Informe o nome do destino.")]
    public string Nome { get; set; }
    [Required(ErrorMessage = "Informe o país do destino.")]
    public string Pais { get; set; }
}