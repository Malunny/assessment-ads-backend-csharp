using System.ComponentModel.DataAnnotations;
using AtAdsBackend.Modelos;

namespace AtAdsBackend.Servicos.Pedidos;

public class PedidoDeSalvarPacoteTuristico
{
    public int Id { get; set; }
    [Required(ErrorMessage="Informe o título do pacote.")]
    public string Titulo { get; set; }
    [Required(ErrorMessage="Informe a data de início do pacote.")]
    public DateTime DataInicio { get; set; }
    [Required(ErrorMessage="Informe a capacidade máxima do pacote.")]
    public int CapacidadeMaxima { get; set; }
    [Required(ErrorMessage="Informe o preço do pacote.")]
    public decimal Preco { get; set; }
    public List<int> DestinosIds { get; set; } = new List<int>();

    public PedidoDeSalvarPacoteTuristico()
    {
        
    }

    public PedidoDeSalvarPacoteTuristico(PacoteTuristico pacoteTuristico)
    {
        Id = pacoteTuristico.Id;
        Titulo = pacoteTuristico.Titulo;
        DataInicio = pacoteTuristico.DataInicio;
        CapacidadeMaxima = pacoteTuristico.CapacidadeMaxima;
        Preco = pacoteTuristico.Preco;
        DestinosIds = pacoteTuristico.Destinos.Select(p => p.Id).ToList();
    }
}