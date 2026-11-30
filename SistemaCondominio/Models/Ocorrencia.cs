public class Ocorrencia
{
    public string Descricao { get; private set; }
    public DateTime Data { get; private set; }
    public SituacaoOcorrencia Situacao { get; private set; }
    public Morador Autor { get; private set; }

    public Ocorrencia(string descricao, Morador autor)
    {
        if (string.IsNullOrWhiteSpace(descricao))
        {
            throw new ArgumentException("Descrição não pode ser nula ou vazia nem conter apenas espaços em branco.");
        }

        if (autor == null)
        {
            throw new ArgumentException("Autor não pode ser nulo.");
        }

        Data = DateTime.Now;
        Situacao = SituacaoOcorrencia.Aberta;
        Descricao = descricao;
        Autor = autor;
    }

    


}