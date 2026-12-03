using System;
using System.Collections.Generic;
using System.Linq;

public abstract class Unidade
{
    // Valor base por m² (exemplo, pode ser ajustado)
    protected const decimal ValorBaseM2 = 5.00m;

    public string Numero { get; private set; }
    public decimal AreaM2 { get; private set; }

    private List<Morador> moradores = new List<Morador>();
    private List<Taxa> taxas = new List<Taxa>();

    // Somente leitura: quem está fora não consegue dar Add/Remove direto
    public IReadOnlyList<Morador> Moradores => moradores;
    public IReadOnlyList<Taxa> Taxas => taxas;

    protected Unidade(string numero, decimal areaM2)
    {
        if (string.IsNullOrWhiteSpace(numero))
            throw new ArgumentException("O número da unidade não pode ser vazio.");
        if (areaM2 <= 0)
            throw new ArgumentException("A área deve ser maior que zero.");

        Numero = numero.Trim();
        AreaM2 = areaM2;
    }

    // Cada tipo de unidade calcula a taxa do seu jeito
    public abstract decimal CalcularTaxa();

    public void AdicionarMorador(Morador m)
    {
        if (m == null)
            throw new ArgumentException("Morador inválido.");
        if (moradores.Any(x => x.Cpf == m.Cpf))
            throw new ArgumentException("CPF já existente nesta unidade!");

        moradores.Add(m);
    }

    // Retorna o morador com o CPF informado ou null se não existir
    public Morador? BuscarMorador(string cpf)
    {
        return moradores.FirstOrDefault(m => m.Cpf == cpf);
    }

    public void AdicionarTaxa(Taxa t)
    {
        if (t == null)
            throw new ArgumentException("Taxa inválida.");
        if (taxas.Any(x => x.Mes == t.Mes && x.Ano == t.Ano))
            throw new InvalidOperationException(
                $"A unidade {Numero} já tem taxa gerada para {t.Mes:00}/{t.Ano}.");

        taxas.Add(t);
    }

    // Retorna a taxa do mês/ano ou null se não existir
    public Taxa? BuscarTaxa(int mes, int ano)
    {
        return taxas.FirstOrDefault(t => t.Mes == mes && t.Ano == ano);
    }

    // Registra o pagamento da taxa do mês/ano informado
    public void PagarTaxa(int mes, int ano)
    {
        Taxa? taxa = BuscarTaxa(mes, ano);
        if (taxa == null)
            throw new InvalidOperationException(
                $"Não existe taxa de {mes:00}/{ano} para a unidade {Numero}.");

        taxa.Pagar();
    }

    // Inadimplente = tem alguma taxa vencida e não paga
    public bool EstaInadimplente()
    {
        return taxas.Any(t => t.EstaVencida());
    }

    // Soma de tudo que ainda não foi pago
    public decimal TotalEmAberto()
    {
        return taxas.Where(t => !t.Paga).Sum(t => t.Valor);
    }

    public override string ToString()
    {
        return $"Unidade {Numero} - {AreaM2} m² - {moradores.Count} morador(es)";
    }
}