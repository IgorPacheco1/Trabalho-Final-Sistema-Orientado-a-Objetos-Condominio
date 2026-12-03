// Lançada quando uma unidade com taxa vencida tenta reservar área comum
public class UnidadeInadimplenteException : RegraDeNegocioException
{
    public Unidade Unidade { get; private set; }

    public UnidadeInadimplenteException(Unidade unidade)
        : base($"A unidade {unidade.Numero} está inadimplente (R$ {unidade.TotalEmAberto():F2} em aberto) e não pode reservar áreas comuns.")
    {
        Unidade = unidade;
    }
}
