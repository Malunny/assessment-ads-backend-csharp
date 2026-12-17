namespace AtAdsBackend.Servicos.Pedidos;

public class PedidoReserva
{
    public DateTime DataDesejada { get; set; }
    public int PacoteTuristicoId { get; set; }
    public int ClienteId { get; set; }
}