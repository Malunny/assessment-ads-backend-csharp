namespace AtAdsBackend.Modelos;

public class PacoteTuristico
{
    public int Id { get; set; }
    public string Titulo { get; set; }
    public DateTime DataInicio { get; set; }
    public int CapacidadeMaxima { get; set; }
    public decimal Preco { get; set; }
    public List<Reserva> Reservas { get; set; } = new();
    public List<Destino> Destinos { get; set; } = new();
}