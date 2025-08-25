using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ead
{
    public class FilmeRepositorio
    {
         public void Cadastrar(Filme filme)
    {
        using (var conn = new ead thiago (Database.ConnectionString))
        {
            conn.Open();
            var cmd = new SqlCommand("INSERT INTO Filmes (Titulo, Genero, Ano) VALUES (@titulo, @genero, @ano)", conn);
            cmd.Parameters.AddWithValue("@titulo", filme.Titulo);
            cmd.Parameters.AddWithValue("@genero", filme.Genero);
            cmd.Parameters.AddWithValue("@ano", filme.Ano);
            cmd.ExecuteNonQuery();
        }
    }
    public List<Filme> Listar()
    {
        var lista = new List<Filme>();
        using (var conn = new ead thiago (Database.ConnectionString))
        {
            conn.Open();
            var cmd = new SqlCommand("SELECT * FROM Filmes", conn);
            var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                lista.Add(new Filme
                {
                    IdFilme = (int)reader["IdFilme"],
                    Titulo = reader["Titulo"].ToString(),
                    Genero = reader["Genero"].ToString(),
                    Ano = (int)reader["Ano"]
                });
            }
        }
        return lista;
    }
    public void Atualizar(Filme filme)
    {
        using (var conn = new ead thiago (Database.ConnectionString))
        {
            conn.Open();
            var cmd = new SqlCommand("UPDATE Filmes SET Titulo = @titulo, Genero = @genero, Ano = @ano WHERE IdFilme = @id", conn);
            cmd.Parameters.AddWithValue("@titulo", filme.Titulo);
            cmd.Parameters.AddWithValue("@genero", filme.Genero);
            cmd.Parameters.AddWithValue("@ano", filme.Ano);
            cmd.Parameters.AddWithValue("@id", filme.IdFilme);
            cmd.ExecuteNonQuery();
        }
    }
    public void Excluir(int idFilme)
    {
        using (var conn = new ead thiago (Database.ConnectionString))
        {
            conn.Open();
            var cmd = new SqlCommand("DELETE FROM Filmes WHERE IdFilme = @id", conn);
            cmd.Parameters.AddWithValue("@id", idFilme);
            cmd.ExecuteNonQuery();
        }
    }
}
}
