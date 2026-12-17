namespace AtAdsBackend.Modelos;

public class Destino
{
    public int Id { get; set; }
    public string Nome { get; set; }
    public string Pais { get; set; }
    public List<PacoteTuristico> PacoteTuristicos { get; set; } = new();
}