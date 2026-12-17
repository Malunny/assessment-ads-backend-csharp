using AtAdsBackend.Modelos;
using AtAdsBackend.Servicos.Pedidos;
using Microsoft.EntityFrameworkCore;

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

    public Cliente PegarPorId(int id)
    {
        var cliente = _contextoDados
            .Clientes
            .Include(cliente => cliente.Reservas)
            .FirstOrDefault(cliente => cliente.Id == id);

        if (cliente == null)
            throw new Exception($"Cliente de Id {id} não foi encontrado.");
        
        return cliente;
    }

    public List<Cliente> PegarTodos()
    {
        var clientes = _contextoDados
            .Clientes
            .Include(cliente => cliente.Reservas)
            .ToList();
        
        return clientes;
    }
}