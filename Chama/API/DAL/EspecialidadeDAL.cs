using chama.API.ML.Especialidade;
using System;
using System.Collections.Generic;
using System.Data.SQLite;
using System.IO;

namespace chama.API.DAL
{
    public class EspecialidadeDAL
    {
        private static string path = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Chama.db");

        private static SQLiteConnection DbConnection()
        {
            var connection = new SQLiteConnection("Data Source=" + path);
            connection.Open();
            return connection;
        }

        // Retorna todas as especialidades
        public static List<Especialidade> GetEspecialidades()
        {
            List<Especialidade> especialidades = new List<Especialidade>();

            try
            {
                using (var connection = DbConnection())
                using (var comando = new SQLiteCommand("SELECT * FROM Especialidade;", connection))
                using (var reader = comando.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        int id = Convert.ToInt32(reader["Id_especialidade"]);
                        string nome = reader["Nome_especialidade"].ToString();

                        Especialidade especialidade = new Especialidade(id, nome);
                        especialidades.Add(especialidade);
                    }
                }

                return especialidades;
            }
            catch (Exception ex)
            {
                Console.WriteLine("Erro ao buscar especialidades: " + ex.Message);
                throw;
            }
        }

        // Retorna uma especialidade pelo ID
        public static Especialidade GetEspecialidadeById(int id)
        {
            try
            {
                using (var connection = DbConnection())
                using (var comando = new SQLiteCommand("SELECT * FROM Especialidade WHERE Id_especialidade = @id;", connection))
                {
                    comando.Parameters.AddWithValue("@id", id);

                    using (var reader = comando.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            string nome = reader["Nome_especialidade"].ToString();
                            return new Especialidade(id, nome);
                        }
                    }
                }

                return null;
            }
            catch (Exception ex)
            {
                Console.WriteLine("Erro ao buscar especialidade por ID: " + ex.Message);
                throw;
            }
        }

        // Cria uma nova especialidade
        public static void CreateEspecialidade(string nome_especialidade)
        {
            try
            {
                using (var connection = DbConnection())
                using (var comando = new SQLiteCommand("INSERT INTO Especialidade (Nome_especialidade) VALUES (@nome);", connection))
                {
                    comando.Parameters.AddWithValue("@nome", nome_especialidade);
                    comando.ExecuteNonQuery();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Erro ao criar especialidade: " + ex.Message);
                throw;
            }
        }

        // Atualiza uma especialidade
        public static void UpdateEspecialidade(int id_especialidade, string nome_especialidade)
        {
            try
            {
                using (var connection = DbConnection())
                using (var comando = new SQLiteCommand("UPDATE Especialidade SET Nome_especialidade = @nome WHERE Id_especialidade = @id;", connection))
                {
                    comando.Parameters.AddWithValue("@id", id_especialidade);
                    comando.Parameters.AddWithValue("@nome", nome_especialidade);
                    comando.ExecuteNonQuery();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Erro ao atualizar especialidade: " + ex.Message);
                throw;
            }
        }

        // Exclui uma especialidade
        public static void DeleteEspecialidade(int id_especialidade)
        {
            try
            {
                using (var connection = DbConnection())
                using (var comando = new SQLiteCommand("DELETE FROM Especialidade WHERE Id_especialidade = @id;", connection))
                {
                    comando.Parameters.AddWithValue("@id", id_especialidade);
                    comando.ExecuteNonQuery();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Erro ao deletar especialidade: " + ex.Message);
                throw;
            }
        }
    }
}
