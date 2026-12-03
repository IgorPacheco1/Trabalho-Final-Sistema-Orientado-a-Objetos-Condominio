using System;

public class Taxa
{
    public int Mes { get; private set; }
    public int Ano { get; private set; }
    public decimal Valor { get; private set; }
    public DateTime Vencimento { get; private set; }
    public bool Paga { get; private set; }
    public DateTime? DataPagamento { get; private set; }

    public Taxa(int mes, int ano, decimal valor, DateTime vencimento)
    {
        if (mes < 1 || mes > 12)
            throw new ArgumentException("O mês deve estar entre 1 e 12.");
        if (ano < 2000)
            throw new ArgumentException("Ano inválido.");
        if (valor <= 0)
            throw new ArgumentException("O valor da taxa deve ser maior que zero.");

        Mes = mes;
        Ano = ano;
        Valor = valor;
        Vencimento = vencimento;
        Paga = false;
    }

    // Vencida = não paga e a data de hoje passou do vencimento
    public bool EstaVencida()
    {
        return !Paga && DateTime.Now.Date > Vencimento.Date;
    }

    public void Pagar()
    {
        if (Paga)
            throw new InvalidOperationException("Essa taxa já foi paga.");

        Paga = true;
        DataPagamento = DateTime.Now;
    }

    public override string ToString()
    {
        string situacao = Paga ? $"Paga em {DataPagamento:dd/MM/yyyy}" : EstaVencida() ? "VENCIDA" : "Em aberto";
        return $"{Mes:00}/{Ano} - R$ {Valor:F2} - Venc.: {Vencimento:dd/MM/yyyy} - {situacao}";
    }
}