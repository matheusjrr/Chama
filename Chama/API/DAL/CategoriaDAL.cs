using chama.API.ML.Categoria;
using System;
using System.Collections.Generic;
using System.Data.SQLite;
using System.IO;

namespace chama.API.DAL
{
    public class CategoriaDAL
    {
        private static string path = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Chama.db");

        private static SQLiteConnection DbConnection()
        {
            var connection = new SQLiteConnection("Data Source=" + path);
            connection.Open();
            return connection;
        }

        // Retorna todas as categorias
        public static List<Categoria> GetCategorias()
        {
            List<Categoria> categorias = new List<Categoria>();

            try
            {
                using (var connection = DbConnection())
                using (var comando = new SQLiteCommand("SELECT * FROM Categoria;", connection))
                using (var reader = comando.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        int id = Convert.ToInt32(reader["Id_categoria"]);
                        string nome = reader["Nome_categoria"].ToString();

                        Categoria categoria = new Categoria(id, nome);
                        categorias.Add(categoria);
                    }
                }

                return categorias;
            }
            catch (Exception ex)
            {
                Console.WriteLine("Erro ao buscar categorias: " + ex.Message);
                throw;
            }
        }

        // Retorna uma categoria pelo ID
        public static Categoria GetCategoriaById(int id)
        {
            try
            {
                using (var connection = DbConnection())
                using (var comando = new SQLiteCommand("SELECT * FROM Categoria WHERE Id_categoria = @id;", connection))
                {
                    comando.Parameters.AddWithValue("@id", id);

                    using (var reader = comando.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            string nome = reader["Nome_categoria"].ToString();
                            return new Categoria(id, nome);
                        }
                    }
                }

                return null;
            }
            catch (Exception ex)
            {
                Console.WriteLine("Erro ao buscar categoria por ID: " + ex.Message);
                throw;
            }
        }

        // Cria uma nova categoria
        public static void CreateCategoria(string nome_categoria)
        {
            try
            {
                using (var connection = DbConnection())
                using (var comando = new SQLiteCommand("INSERT INTO Categoria (Nome_categoria) VALUES (@nome);", connection))
                {
                    comando.Parameters.AddWithValue("@nome", nome_categoria);
                    comando.ExecuteNonQuery();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Erro ao criar categoria: " + ex.Message);
                throw;
            }
        }

        // Atualiza uma categoria
        public static void UpdateCategoria(int id_categoria, string nome_categoria)
        {
            try
            {
                using (var connection = DbConnection())
                using (var comando = new SQLiteCommand("UPDATE Categoria SET Nome_categoria = @nome WHERE Id_categoria = @id;", connection))
                {
                    comando.Parameters.AddWithValue("@id", id_categoria);
                    comando.Parameters.AddWithValue("@nome", nome_categoria);
                    comando.ExecuteNonQuery();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Erro ao atualizar categoria: " + ex.Message);
                throw;
            }
        }

        // Exclui uma categoria
        public static void DeleteCategoria(int id_categoria)
        {
            try
            {
                using (var connection = DbConnection())
                using (var comando = new SQLiteCommand("DELETE FROM Categoria WHERE Id_categoria = @id;", connection))
                {
                    comando.Parameters.AddWithValue("@id", id_categoria);
                    comando.ExecuteNonQuery();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Erro ao deletar categoria: " + ex.Message);
                throw;
            }
        }
    }
}
