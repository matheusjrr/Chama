using chama.API.ML.Setor;
using System;
using System.Collections.Generic;
using System.Data.SQLite;
using System.IO;

namespace chama.API.DAL
{
    public class SetorDAL
    {
        private static string path = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Chama.db");

        private static SQLiteConnection DbConnection()
        {
            var connection = new SQLiteConnection("Data Source=" + path);
            connection.Open();
            return connection;
        }

        // Retorna todos os setores
        public static List<Setor> GetSetores()
        {
            List<Setor> setores = new List<Setor>();

            try
            {
                using (var connection = DbConnection())
                using (var comando = new SQLiteCommand("SELECT * FROM Setor;", connection))
                using (var reader = comando.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        int id = Convert.ToInt32(reader["Id_setor"]);
                        string nome = reader["Nome_setor"].ToString();

                        Setor setor = new Setor(id, nome);
                        setores.Add(setor);
                    }
                }

                return setores;
            }
            catch (Exception ex)
            {
                Console.WriteLine("Erro ao buscar setores: " + ex.Message);
                throw;
            }
        }

        // Retorna um setor pelo ID
        public static Setor GetSetorById(int id)
        {
            try
            {
                using (var connection = DbConnection())
                using (var comando = new SQLiteCommand("SELECT * FROM Setor WHERE Id_setor = @id;", connection))
                {
                    comando.Parameters.AddWithValue("@id", id);

                    using (var reader = comando.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            string nome = reader["Nome_setor"].ToString();
                            return new Setor(id, nome);
                        }
                    }
                }

                return null;
            }
            catch (Exception ex)
            {
                Console.WriteLine("Erro ao buscar setor por ID: " + ex.Message);
                throw;
            }
        }

        // Cria um novo setor
        public static void CreateSetor(string nome_setor)
        {
            try
            {
                using (var connection = DbConnection())
                using (var comando = new SQLiteCommand("INSERT INTO Setor (Nome_setor) VALUES (@nome);", connection))
                {
                    comando.Parameters.AddWithValue("@nome", nome_setor);
                    comando.ExecuteNonQuery();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Erro ao criar setor: " + ex.Message);
                throw;
            }
        }

        // Atualiza um setor
        public static void UpdateSetor(int id_setor, string nome_setor)
        {
            try
            {
                using (var connection = DbConnection())
                using (var comando = new SQLiteCommand("UPDATE Setor SET Nome_setor = @nome WHERE Id_setor = @id;", connection))
                {
                    comando.Parameters.AddWithValue("@id", id_setor);
                    comando.Parameters.AddWithValue("@nome", nome_setor);
                    comando.ExecuteNonQuery();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Erro ao atualizar setor: " + ex.Message);
                throw;
            }
        }

        // Exclui um setor
        public static void DeleteSetor(int id_setor)
        {
            try
            {
                using (var connection = DbConnection())
                using (var comando = new SQLiteCommand("DELETE FROM Setor WHERE Id_setor = @id;", connection))
                {
                    comando.Parameters.AddWithValue("@id", id_setor);
                    comando.ExecuteNonQuery();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Erro ao deletar setor: " + ex.Message);
                throw;
            }
        }
    }
}
