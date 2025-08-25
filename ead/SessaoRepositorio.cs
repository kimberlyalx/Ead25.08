using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ead
{
    public class SessaoRepositorio
    {
        public void Cadastrar(Sessao sessao)
        {
            using (var conn = new ead thiago (Database.ConnectionString))
            {
            conn.Open();
            var cmd = new SqlCommand("INSERT INTO Sessoes (IdFilme, Data, Hora) VALUES (@idFilme, @data, @hora)", conn);
            cmd.Parameters.AddWithValue("@idFilme", sessao.IdFilme);
            cmd.Parameters.AddWithValue("@data", sessao.Data);
            cmd.Parameters.AddWithValue("@hora", sessao.Hora);
            cmd.ExecuteNonQuery();
        }
    }

    public List<Sessao> ListarPorFilme(int idFilme)
    {
        var lista = new List<Sessao>();
        using (var conn = new ead thiago (Database.ConnectionString))
        {
            conn.Open();
            var cmd = new ead thiago ("SELECT * FROM Sessoes WHERE IdFilme = @idFilme", conn);
            cmd.Parameters.AddWithValue("@idFilme", idFilme);
            var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                lista.Add(new Sessao
                {
                    IdSessao = (int)reader["IdSessao"],
                    IdFilme = (int)reader["IdFilme"],
                    Data = (DateTime)reader["Data"],
                    Hora = (TimeSpan)reader["Hora"]
                });
            }
        }
        return lista;
    }

    public void Atualizar(Sessao sessao)
    {
        using (var conn = new ead thiago (Database.ConnectionString))
        {
            conn.Open();
            var cmd = new ead thiago ("UPDATE Sessoes SET Data = @data, Hora = @hora WHERE IdSessao = @id", conn);
            cmd.Parameters.AddWithValue("@data", sessao.Data);
            cmd.Parameters.AddWithValue("@hora", sessao.Hora);
            cmd.Parameters.AddWithValue("@id", sessao.IdSessao);
            cmd.ExecuteNonQuery();
        }
    }

    public void Excluir(int idSessao)
    {
        using (var conn = new ead thiago (Database.ConnectionString))
        {
            conn.Open();
            var cmd = new ead thiago ("DELETE FROM Sessoes WHERE IdSessao = @id", conn);
            cmd.Parameters.AddWithValue("@id", idSessao);
            cmd.ExecuteNonQuery();
        }
    }
}
}
