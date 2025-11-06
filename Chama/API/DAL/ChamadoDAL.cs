using chama.API.ML.Chamado;
using System;
using System.Collections.Generic;
using System.Data.SQLite;
using System.IO;

namespace chama.API.DAL
{
    public class ChamadoDAL
    {
        private static string path = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Chama.db");

        private static SQLiteConnection DbConnection()
        {
            var connection = new SQLiteConnection("Data Source=" + path);
            connection.Open();
            return connection;
        }

        // Retorna todos os chamados
        public static List<Chamado> GetChamados()
        {
            List<Chamado> chamados = new List<Chamado>();

            try
            {
                using (var connection = DbConnection())
                using (var comando = new SQLiteCommand("SELECT * FROM chamados;", connection))
                using (var reader = comando.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        int id = Convert.ToInt32(reader["Id_chamado"]);
                        string descricao = reader["Descricao"].ToString();
                        int numero_chamado = Convert.ToInt32(reader["Numero_chamado"]);
                        DateTime data_abertura = Convert.ToDateTime(reader["Data_abertura"]);
                        string status = reader["Status"].ToString();
                        int id_usuario = Convert.ToInt32(reader["Id_usuario"]);
                        int id_categoria = Convert.ToInt32(reader["Id_categoria"]);

                        Chamado chamado = new Chamado(id, descricao, numero_chamado, data_abertura, status, id_usuario, id_categoria);
                        chamados.Add(chamado);
                    }
                }

                return chamados;
            }
            catch (Exception ex)
            {
                Console.WriteLine("Erro ao buscar chamados: " + ex.Message);
                throw;
            }
        }

        // Retorna um chamado pelo ID
        public static Chamado GetChamadoById(int id)
        {
            try
            {
                using (var connection = DbConnection())
                using (var comando = new SQLiteCommand("SELECT * FROM chamados WHERE Id_chamado = @id;", connection))
                {
                    comando.Parameters.AddWithValue("@id", id);

                    using (var reader = comando.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            string descricao = reader["Descricao"].ToString();
                            int numero_chamado = Convert.ToInt32(reader["Numero_chamado"]);
                            DateTime data_abertura = Convert.ToDateTime(reader["Data_abertura"]);
                            string status = reader["Status"].ToString();
                            int id_usuario = Convert.ToInt32(reader["Id_usuario"]);
                            int id_categoria = Convert.ToInt32(reader["Id_categoria"]);

                            return new Chamado(id, descricao, numero_chamado, data_abertura, status, id_usuario, id_categoria);
                        }
                    }
                }

                return null;
            }
            catch (Exception ex)
            {
                Console.WriteLine("Erro ao buscar chamado por ID: " + ex.Message);
                throw;
            }
        }

        // Cria um novo chamado
        public static void CreateChamado(string descricao, int numero_chamado, DateTime data_abertura, string status, int id_usuario, int id_categoria)
        {
            try
            {
                using (var connection = DbConnection())
                using (var comando = new SQLiteCommand("INSERT INTO chamados (Descricao, Numero_chamado, Data_abertura, Status, Id_usuario, Id_categoria) VALUES (@descricao, @numero_chamado, @data_abertura, @status, @id_usuario, @id_categoria);", connection))
                {
                    comando.Parameters.AddWithValue("@descricao", descricao);
                    comando.Parameters.AddWithValue("@numero_chamado", numero_chamado);
                    comando.Parameters.AddWithValue("@data_abertura", data_abertura);
                    comando.Parameters.AddWithValue("@status", status);
                    comando.Parameters.AddWithValue("@id_usuario", id_usuario);
                    comando.Parameters.AddWithValue("@id_categoria", id_categoria);
                    comando.ExecuteNonQuery();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Erro ao criar chamado: " + ex.Message);
                throw;
            }
        }

        // Atualiza um chamado
        public static void UpdateChamado(int id_chamado, string descricao, int numero_chamado, DateTime data_abertura, string status, int id_usuario, int id_categoria)
        {
            try
            {
                using (var connection = DbConnection())
                using (var comando = new SQLiteCommand("UPDATE chamados SET Descricao = @descricao, Numero_chamado = @numero_chamado, Data_abertura = @data_abertura, Status = @status, Id_usuario = @id_usuario, Id_categoria = @id_categoria WHERE Id_chamado = @id_chamado;", connection))
                {
                    comando.Parameters.AddWithValue("@id_chamado", id_chamado);
                    comando.Parameters.AddWithValue("@descricao", descricao);
                    comando.Parameters.AddWithValue("@numero_chamado", numero_chamado);
                    comando.Parameters.AddWithValue("@data_abertura", data_abertura);
                    comando.Parameters.AddWithValue("@status", status);
                    comando.Parameters.AddWithValue("@id_usuario", id_usuario);
                    comando.Parameters.AddWithValue("@id_categoria", id_categoria);
                    comando.ExecuteNonQuery();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Erro ao atualizar chamado: " + ex.Message);
                throw;
            }
        }

        // Exclui um chamado
        public static void DeleteChamado(int id_chamado)
        {
            try
            {
                using (var connection = DbConnection())
                using (var comando = new SQLiteCommand("DELETE FROM chamados WHERE Id_chamado = @id_chamado;", connection))
                {
                    comando.Parameters.AddWithValue("@id_chamado", id_chamado);
                    comando.ExecuteNonQuery();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Erro ao deletar chamado: " + ex.Message);
                throw;
            }
        }
    }
}
