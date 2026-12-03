using System;

public class SalaComercial : Unidade
{
    private const decimal ValorM2Comercial = 7.00m;
    private const decimal TaxaColetaLixo = 50.00m;

    public string RamoAtividade { get; private set; }

    public SalaComercial(string numero, decimal areaM2, string ramoAtividade)
        : base(numero, areaM2)
    {
        if (string.IsNullOrWhiteSpace(ramoAtividade))
            throw new ArgumentException("O ramo de atividade é obrigatório.");
        RamoAtividade = ramoAtividade.Trim();
    }

    public override decimal CalcularTaxa()
    {
        return AreaM2 * ValorM2Comercial + TaxaColetaLixo;
    }

    public override string ToString()
    {
        return "Sala comercial - " + base.ToString() + $" - ramo: {RamoAtividade}";
    }
}