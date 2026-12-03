using System;

// Exceção base para regras de negócio do condomínio.
// Herda de InvalidOperationException, então um catch (InvalidOperationException)
// continua pegando essas exceções também.
public class RegraDeNegocioException : InvalidOperationException
{
    public RegraDeNegocioException(string mensagem)
        : base(mensagem)
    {
    }
}
