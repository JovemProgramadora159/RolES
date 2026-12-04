using RolES.Backend.Excecoes;

namespace RolES.Backend.Modelos;

public class Evento
{
    public int Id { get; private set; }
    public string Titulo { get; private set; }
    public string Descricao { get; private set; }
    public string Cep { get; private set; }
    public string Logradouro { get; private set; }
    public string Numero { get; private set; }
    public DateTime DataEvento { get; private set; }

    public Evento(int id, string titulo, string descricao, string cep, string logradouro, string numero, DateTime dataEvento)
    {
        Id = id;
        Titulo = titulo;
        Descricao = descricao;
        Cep = cep;
        Logradouro = logradouro;
        Numero = numero;
        DataEvento = dataEvento;
    }

    public Evento(string titulo, string descricao, string cep, string logradouro, string numero, DateTime dataEvento)
    {
        Validar(titulo, descricao, cep, logradouro, numero, dataEvento);

        Titulo = titulo;
        Descricao = descricao;
        Cep = cep;
        Logradouro = logradouro;
        Numero = numero;
        DataEvento = dataEvento;
    }
    

    private static void Validar(string titulo, string descricao, string cep, string logradouro, string numero,
        DateTime dataEvento)
    {
        if (string.IsNullOrWhiteSpace(titulo))
            throw new RequisicaoInvalidaException("O titulo do evento é obrigatório.");
        if (string.IsNullOrWhiteSpace(descricao))
            throw new RequisicaoInvalidaException("A descrição do evento é obrigatório.");
        if (string.IsNullOrWhiteSpace(cep))
            throw new RequisicaoInvalidaException("O CEP é obrigatório para o evento.");
        if (cep.Length != 8)
            throw new RequisicaoInvalidaException("O CEP precisa ter obrigatoriamente 8 dígitos.");
        if (string.IsNullOrWhiteSpace(logradouro))
            throw new RequisicaoInvalidaException("O logradouro é obrigatório para o evento.");
        if (string.IsNullOrWhiteSpace(numero))
            throw new RequisicaoInvalidaException("O numero do local é obrigatório para o evento.");
        if (dataEvento < DateTime.UtcNow.AddDays(1))
            throw new RequisicaoInvalidaException("O evento precisa ser agendado a partir de amanhã.");
    }
}