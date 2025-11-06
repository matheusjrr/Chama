using chama.API.ML.Tecnico;
using System;
using System.Collections.Generic;
using System.Data.SQLite;
using System.IO;

namespace chama.API.DAL
{
    public class TecnicoDAL
    {
        private static string path = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Chama.db");

        private static SQLiteConnection DbConnection()
        {
            var connection = new SQLiteConnection("Data Source=" + path);
            connection.Open();
            return connection;
        }

        // Retorna todos os técnicos
        public static List<Tecnico> GetTecnicos()
        {
            List<Tecnico> tecnicos = new List<Tecnico>();

            try
            {
                using (var connection = DbConnection())
                using (var comando = new SQLiteCommand("SELECT * FROM Tecnico;", connection))
                using (var reader = comando.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        int id = Convert.ToInt32(reader["Id_tecnico"]);
                        string nome = reader["Nome_tecnico"].ToString();
                        string funcional = reader["Funcional"].ToString();
                        string senha = reader["Senha"].ToString();
                        int id_setor = Convert.ToInt32(reader["Id_setor"]);

                        Tecnico tecnico = new Tecnico(id, nome, funcional, senha, id_setor);
                        tecnicos.Add(tecnico);
                    }
                }

                return tecnicos;
            }
            catch (Exception ex)
            {
                Console.WriteLine("Erro ao buscar técnicos: " + ex.Message);
                throw;
            }
        }

        // Retorna um técnico pelo ID
        public static Tecnico GetTecnicoById(int id)
        {
            try
            {
                using (var connection = DbConnection())
                using (var comando = new SQLiteCommand("SELECT * FROM Tecnico WHERE Id_tecnico = @id;", connection))
                {
                    comando.Parameters.AddWithValue("@id", id);

                    using (var reader = comando.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            string nome = reader["Nome_tecnico"].ToString();
                            string funcional = reader["Funcional"].ToString();
                            string senha = reader["Senha"].ToString();
                            int id_setor = Convert.ToInt32(reader["Id_setor"]);

                            return new Tecnico(id, nome, funcional, senha, id_setor);
                        }
                    }
                }

                return null;
            }
            catch (Exception ex)
            {
                Console.WriteLine("Erro ao buscar técnico por ID: " + ex.Message);
                throw;
            }
        }

        // Cria um novo técnico
        public static void CreateTecnico(string nome_tecnico, string funcional, string senha, int id_setor)
        {
            try
            {
                using (var connection = DbConnection())
                using (var comando = new SQLiteCommand(
                    "INSERT INTO Tecnico (Nome_tecnico, Funcional, Senha, Id_setor) VALUES (@nome, @funcional, @senha, @id_setor);", connection))
                {
                    comando.Parameters.AddWithValue("@nome", nome_tecnico);
                    comando.Parameters.AddWithValue("@funcional", funcional);
                    comando.Parameters.AddWithValue("@senha", senha);
                    comando.Parameters.AddWithValue("@id_setor", id_setor);
                    comando.ExecuteNonQuery();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Erro ao criar técnico: " + ex.Message);
                throw;
            }
        }

        // Atualiza um técnico
        public static void UpdateTecnico(int id_tecnico, string nome_tecnico, string funcional, string senha, int id_setor)
        {
            try
            {
                using (var connection = DbConnection())
                using (var comando = new SQLiteCommand(
                    "UPDATE Tecnico SET Nome_tecnico = @nome, Funcional = @funcional, Senha = @senha, Id_setor = @id_setor WHERE Id_tecnico = @id;", connection))
                {
                    comando.Parameters.AddWithValue("@id", id_tecnico);
                    comando.Parameters.AddWithValue("@nome", nome_tecnico);
                    comando.Parameters.AddWithValue("@funcional", funcional);
                    comando.Parameters.AddWithValue("@senha", senha);
                    comando.Parameters.AddWithValue("@id_setor", id_setor);
                    comando.ExecuteNonQuery();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Erro ao atualizar técnico: " + ex.Message);
                throw;
            }
        }

        // Exclui um técnico
        public static void DeleteTecnico(int id_tecnico)
        {
            try
            {
                using (var connection = DbConnection())
                using (var comando = new SQLiteCommand("DELETE FROM Tecnico WHERE Id_tecnico = @id;", connection))
                {
                    comando.Parameters.AddWithValue("@id", id_tecnico);
                    comando.ExecuteNonQuery();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Erro ao deletar técnico: " + ex.Message);
                throw;
            }
        }
    }
}
