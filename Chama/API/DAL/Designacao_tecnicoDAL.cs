using chama.API.ML.Designacao_tecnico;
using System;
using System.Collections.Generic;
using System.Data.SQLite;
using System.IO;

namespace chama.API.DAL
{
    public class Designacao_tecnicoDAL
    {
        private static string path = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Chama.db");

        private static SQLiteConnection DbConnection()
        {
            var connection = new SQLiteConnection("Data Source=" + path);
            connection.Open();
            return connection;
        }

        // Retorna todas as designações
        public static List<Designacao_tecnico> GetDesignacoes()
        {
            List<Designacao_tecnico> designacoes = new List<Designacao_tecnico>();

            try
            {
                using (var connection = DbConnection())
                using (var comando = new SQLiteCommand("SELECT * FROM Designacao_tecnico;", connection))
                using (var reader = comando.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        int id_designacao = Convert.ToInt32(reader["Id_designacao"]);
                        int id_chamado = Convert.ToInt32(reader["Id_chamado"]);
                        int id_tecnico = Convert.ToInt32(reader["Id_tecnico"]);
                        DateTime data_designacao = Convert.ToDateTime(reader["Data_designacao"]);
                        string observacao = reader["Observacao"].ToString();
                        string status_atendimento = reader["Status_atendimento"].ToString();

                        Designacao_tecnico designacao = new Designacao_tecnico(id_designacao, id_chamado, id_tecnico, data_designacao, observacao, status_atendimento);
                        designacoes.Add(designacao);
                    }
                }

                return designacoes;
            }
            catch (Exception ex)
            {
                Console.WriteLine("Erro ao buscar designações: " + ex.Message);
                throw;
            }
        }

        // Retorna uma designação pelo ID
        public static Designacao_tecnico GetDesignacaoById(int id)
        {
            try
            {
                using (var connection = DbConnection())
                using (var comando = new SQLiteCommand("SELECT * FROM Designacao_tecnico WHERE Id_designacao = @id;", connection))
                {
                    comando.Parameters.AddWithValue("@id", id);

                    using (var reader = comando.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            int id_chamado = Convert.ToInt32(reader["Id_chamado"]);
                            int id_tecnico = Convert.ToInt32(reader["Id_tecnico"]);
                            DateTime data_designacao = Convert.ToDateTime(reader["Data_designacao"]);
                            string observacao = reader["Observacao"].ToString();
                            string status_atendimento = reader["Status_atendimento"].ToString();

                            return new Designacao_tecnico(id, id_chamado, id_tecnico, data_designacao, observacao, status_atendimento);
                        }
                    }
                }

                return null;
            }
            catch (Exception ex)
            {
                Console.WriteLine("Erro ao buscar designação por ID: " + ex.Message);
                throw;
            }
        }

        // Cria uma nova designação
        public static void CreateDesignacao(int id_chamado, int id_tecnico, DateTime data_designacao, string observacao, string status_atendimento)
        {
            try
            {
                using (var connection = DbConnection())
                using (var comando = new SQLiteCommand("INSERT INTO Designacao_tecnico (Id_chamado, Id_tecnico, Data_designacao, Observacao, Status_atendimento) VALUES (@id_chamado, @id_tecnico, @data_designacao, @observacao, @status_atendimento);", connection))
                {
                    comando.Parameters.AddWithValue("@id_chamado", id_chamado);
                    comando.Parameters.AddWithValue("@id_tecnico", id_tecnico);
                    comando.Parameters.AddWithValue("@data_designacao", data_designacao);
                    comando.Parameters.AddWithValue("@observacao", observacao);
                    comando.Parameters.AddWithValue("@status_atendimento", status_atendimento);
                    comando.ExecuteNonQuery();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Erro ao criar designação: " + ex.Message);
                throw;
            }
        }

        // Atualiza uma designação
        public static void UpdateDesignacao(int id_designacao, int id_chamado, int id_tecnico, DateTime data_designacao, string observacao, string status_atendimento)
        {
            try
            {
                using (var connection = DbConnection())
                using (var comando = new SQLiteCommand("UPDATE Designacao_tecnico SET Id_chamado = @id_chamado, Id_tecnico = @id_tecnico, Data_designacao = @data_designacao, Observacao = @observacao, Status_atendimento = @status_atendimento WHERE Id_designacao = @id_designacao;", connection))
                {
                    comando.Parameters.AddWithValue("@id_designacao", id_designacao);
                    comando.Parameters.AddWithValue("@id_chamado", id_chamado);
                    comando.Parameters.AddWithValue("@id_tecnico", id_tecnico);
                    comando.Parameters.AddWithValue("@data_designacao", data_designacao);
                    comando.Parameters.AddWithValue("@observacao", observacao);
                    comando.Parameters.AddWithValue("@status_atendimento", status_atendimento);
                    comando.ExecuteNonQuery();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Erro ao atualizar designação: " + ex.Message);
                throw;
            }
        }

        // Exclui uma designação
        public static void DeleteDesignacao(int id_designacao)
        {
            try
            {
                using (var connection = DbConnection())
                using (var comando = new SQLiteCommand("DELETE FROM Designacao_tecnico WHERE Id_designacao = @id_designacao;", connection))
                {
                    comando.Parameters.AddWithValue("@id_designacao", id_designacao);
                    comando.ExecuteNonQuery();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Erro ao deletar designação: " + ex.Message);
                throw;
            }
        }
    }
}
