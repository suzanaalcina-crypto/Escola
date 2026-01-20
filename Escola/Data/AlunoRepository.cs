using System;
using MySqlConnector;
using Escola.Models;

namespace Escola.Data
{
     public class AlunoRepository
    {
        public void Inserir(Alunos aluno)
        {
            string sql = "INSERT INTO Alunos (Nome, Idade) VALUES (@Nome, @Idade)";

            using var conn = new MySqlConnection(DataBase.ConnectionString);

            conn.Open();

            using var cmd = new MySqlCommand(sql, conn);

            cmd.Parameters.AddWithValue("@Nome", aluno.Nome);
            cmd.Parameters.AddWithValue("@Idade", aluno.Idade);
            cmd.ExecuteNonQuery();
        }

        public List<Alunos> Listar()
        {
            var alunos = new List<Alunos>();

            string sql = "SELECT id, nome, idade FROM alunos";

            using var conn = new MySqlConnection(DataBase.ConnectionString);
            conn.Open();

            using var cmd = new MySqlCommand(sql, conn);
            using var reader = cmd.ExecuteReader();

            if (!reader.HasRows)
            {
                Console.WriteLine("⚠ Nenhum registro encontrado no SELECT.");
                return alunos;
            }

            while (reader.Read())
            {
                alunos.Add(new Alunos
                {
                    Id = reader.GetInt32(0),
                    Nome = reader.GetString(1),
                    Idade = reader.GetInt32(2)
                });
            }

            return alunos;
        }
        public void Atualizar(Alunos aluno)
        {
            string sql = "UPDATE Alunos SET Nome = @Nome, Idade = @Idade WHERE Id = @Id";

            using var conn = new MySqlConnection(DataBase.ConnectionString);

            conn.Open();

            using var cmd = new MySqlCommand(sql, conn);

            cmd.Parameters.AddWithValue("@Nome", aluno.Nome);
            cmd.Parameters.AddWithValue("@Idade", aluno.Idade);
            cmd.Parameters.AddWithValue("@Id", aluno.Id);

            cmd.ExecuteNonQuery();
        }

        public void Deletar(int id)
        {
            string sql = "DELETE FROM Alunos WHERE Id = @Id";

            using var conn = new MySqlConnection(DataBase.ConnectionString);

            conn.Open();

            using var cmd = new MySqlCommand(sql, conn);

            cmd.Parameters.AddWithValue("@Id", id);

            cmd.ExecuteNonQuery();
        }
    }
}
