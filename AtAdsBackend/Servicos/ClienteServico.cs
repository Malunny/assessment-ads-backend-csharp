using AtAdsBackend.Modelos;
using AtAdsBackend.Servicos.Pedidos;

namespace AtAdsBackend.Servicos;

public class ClienteServico
{
    private ContextoDados _contextoDados;
    
    public ClienteServico(ContextoDados contextoDados)
    {
        _contextoDados = contextoDados;
    }

    public void CadastrarCliente(PedidoDeCasdastroDeCliente pedido)
    {
        var cliente = new Cliente
        {
            Nome = pedido.Nome,
            Email = pedido.Email,
        };
        
        _contextoDados.Clientes.Add(cliente);
        _contextoDados.SaveChanges();
    }
}