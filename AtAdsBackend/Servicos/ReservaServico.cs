using AtAdsBackend.Modelos;

namespace AtAdsBackend.Servicos;

public class ReservaServico
{
    private ContextoDados _contextoDados;
    
    public ReservaServico(ContextoDados contextoDados)
    {
        _contextoDados = contextoDados;
    }

    public List<Reserva> PegarReservasDePacoteTuristico(PacoteTuristico pacoteTuristico)
    {
        var reservas = _contextoDados.Reservas.Where(reserva => reserva.PacoteTuristicoId == pacoteTuristico.Id).ToList();
        
        return reservas;
    }

}