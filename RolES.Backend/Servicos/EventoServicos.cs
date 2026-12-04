using System.Globalization;
using MySql.Data.MySqlClient;
using RolES.Backend.Dados;
using RolES.Backend.Modelos;

namespace RolES.Backend.Servicos;

public class EventoServicos(BdConexao conexao)
{
    public async Task AdicionarEventoAsync(Evento evento, int usuarioId)
    {
        const string sql = """
                           INSERT INTO eventos(titulo, descricao, cep, logradouro, numero, data_evento, usuario_id)
                           VALUES (@titulo, @descricao, @cep, @logradouro, @numero, @data_evento, @usuario_id);
                           """;
        
        await using var conexaoDb = await conexao.CriarConexaoAsync();
        await using var mySqlComando = new MySqlCommand(sql, conexaoDb);

        mySqlComando.Parameters.AddWithValue("@titulo", evento.Titulo);
        mySqlComando.Parameters.AddWithValue("@descricao", evento.Descricao);
        mySqlComando.Parameters.AddWithValue("@cep", evento.Cep);
        mySqlComando.Parameters.AddWithValue("@logradouro", evento.Logradouro);
        mySqlComando.Parameters.AddWithValue("@numero", evento.Numero);
        mySqlComando.Parameters.AddWithValue("@data_evento", evento.DataEvento.ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture));
        mySqlComando.Parameters.AddWithValue("@usuario_id", usuarioId);

        await mySqlComando.ExecuteNonQueryAsync();
    }
    
    public async Task<IReadOnlyList<Evento>> PegarTodosEventosAsync(CancellationToken cancellationToken)
    {
        const string sql = """
                           SELECT id, titulo, descricao, cep, logradouro, numero, data_evento 
                           FROM eventos 
                           LIMIT 10
                           """;
        
        await using var conexaoDb = await conexao.CriarConexaoAsync(); 
        await using var mySqlComando = new MySqlCommand(sql, conexaoDb);
        
        await using var leitor = await mySqlComando.ExecuteReaderAsync(cancellationToken);
        
        var eventos = new List<Evento>();
        
        if (!await leitor.ReadAsync(cancellationToken))
            return eventos;

        var ordId = leitor.GetOrdinal("id");
        var ordTitulo = leitor.GetOrdinal("titulo");
        var ordDescricao = leitor.GetOrdinal("descricao");
        var ordCep = leitor.GetOrdinal("cep");
        var ordLogradouro = leitor.GetOrdinal("logradouro");
        var ordNumero = leitor.GetOrdinal("numero");
        var ordDataEvento = leitor.GetOrdinal("data_evento");

        do
        {
            var evento = new Evento(
                leitor.GetInt32(ordId),
                leitor.GetString(ordTitulo),
                leitor.GetString(ordDescricao),
                leitor.GetString(ordCep),
                leitor.GetString(ordLogradouro),
                leitor.GetString(ordNumero),
                leitor.GetDateTime(ordDataEvento)
            );
            eventos.Add(evento);
        } while (await leitor.ReadAsync(cancellationToken));

        return eventos;
    }
}