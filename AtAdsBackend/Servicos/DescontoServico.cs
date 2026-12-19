namespace AtAdsBackend.Servicos;

public class DescontoServico
{
    public decimal CalcularDesconto(CalculateDelegate calculdorDeDesconto, decimal valor)
    {
        return calculdorDeDesconto(valor);
    }

    public Dictionary<string, CalculateDelegate> GerarDescontadores()
    {
        return new Dictionary<string, CalculateDelegate>()
        {
            ["Desconto de 10%"] = DescontoPorPorcentagem(0.1f),
            ["Desconto de 20%"] = DescontoPorPorcentagem(0.2f),
            ["Desconto de R$ 100,00"] = DescontoPorValor(100)
        };
    }

    public CalculateDelegate DescontoPorPorcentagem(float porcentagem)
    {
        return (decimal valor) =>
        {
            return -(valor * (decimal)porcentagem) + valor;
        };
    }

    public CalculateDelegate DescontoPorValor(decimal valorDescontado)
    {
        return (decimal valor) =>
        {
            return valor - valorDescontado;
        };
    }
}

public delegate decimal CalculateDelegate(decimal valor);
