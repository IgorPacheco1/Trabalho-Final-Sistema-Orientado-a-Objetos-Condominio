// Lançada quando a reserva não cumpre a regra própria da área
// (antecedência do salão, horário da churrasqueira, duração da quadra)
public class RegraDaAreaException : RegraDeNegocioException
{
    public AreaComum Area { get; private set; }

    public RegraDaAreaException(AreaComum area, string mensagem)
        : base(mensagem)
    {
        Area = area;
    }
}
