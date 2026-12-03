using System;

public class Cobertura : Unidade
{
    private const decimal AdicionalPiscina = 150.00m;

    public decimal AreaTerraco { get; private set; }
    public bool PossuiPiscina { get; private set; }

    public Cobertura(string numero, decimal areaM2, decimal areaTerraco, bool possuiPiscina)
        : base(numero, areaM2)
    {
        if (areaTerraco < 0)
            throw new ArgumentException("A área do terraço não pode ser negativa.");
        AreaTerraco = areaTerraco;
        PossuiPiscina = possuiPiscina;
    }

    public override decimal CalcularTaxa()
    {
        decimal valor = (AreaM2 + AreaTerraco / 2) * ValorBaseM2;
        if (PossuiPiscina)
            valor += AdicionalPiscina;
        return valor;
    }

    public override string ToString()
    {
        return "Cobertura - " + base.ToString()
             + $" - terraço {AreaTerraco} m² - piscina: {(PossuiPiscina ? "sim" : "não")}";
    }
}