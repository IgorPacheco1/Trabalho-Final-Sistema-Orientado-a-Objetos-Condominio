using System;

public class Apartamento : Unidade
{
    private const decimal ValorPorVaga = 30.00m;

    public int QuantidadeVagas { get; private set; }

    public Apartamento(string numero, decimal areaM2, int quantidadeVagas)
        : base(numero, areaM2)
    {
        if (quantidadeVagas < 0)
            throw new ArgumentException("A quantidade de vagas não pode ser negativa.");
        QuantidadeVagas = quantidadeVagas;
    }

    public override decimal CalcularTaxa()
    {
        return AreaM2 * ValorBaseM2 + QuantidadeVagas * ValorPorVaga;
    }

    public override string ToString()
    {
        return "Apartamento - " + base.ToString() + $" - {QuantidadeVagas} vaga(s)";
    }
}