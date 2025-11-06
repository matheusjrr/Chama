using chama.API.ML.Usuario;
using System;
using System.Collections.Generic;
using System.Data.SQLite;
using System.IO;

namespace chama.API.DAL
{
    public class UsuarioDAL
    {
        private static string path = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Chama.db");

        private static SQLiteConnection DbConnection()
        {
            var connection = new SQLiteConnection("Data Source=" + path);
            connection.Open();
            return connection;
        }

        // Retorna todos os usuários
        public static List<Usuario> GetUsuarios()
        {
            List<Usuario> usuarios = new List<Usuario>();

            try
            {
                using (var connection = DbConnection())
                using (var comando = new SQLiteCommand("SELECT * FROM Usuario;", connection))
                using (var reader = comando.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        int id = Convert.ToInt32(reader["Id_usuario"]);
                        string nome = reader["Nome_usuario"].ToString();
                        string funcional = reader["Funcional"].ToString();
                        string senha = reader["Senha"].ToString();
                        string tipo = reader["Tipo_usuario"].ToString();
                        int id_setor = Convert.ToInt32(reader["Id_setor"]);

                        Usuario usuario = new Usuario(id, nome, funcional, senha, tipo, id_setor);
                        usuarios.Add(usuario);
                    }
                }

                return usuarios;
            }
            catch (Exception ex)
            {
                Console.WriteLine("Erro ao buscar usuários: " + ex.Message);
                throw;
            }
        }

        // Retorna um usuário pelo ID
        public static Usuario GetUsuarioById(int id)
        {
            try
            {
                using (var connection = DbConnection())
                using (var comando = new SQLiteCommand("SELECT * FROM Usuario WHERE Id_usuario = @id;", connection))
                {
                    comando.Parameters.AddWithValue("@id", id);

                    using (var reader = comando.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            string nome = reader["Nome_usuario"].ToString();
                            string funcional = reader["Funcional"].ToString();
                            string senha = reader["Senha"].ToString();
                            string tipo = reader["Tipo_usuario"].ToString();
                            int id_setor = Convert.ToInt32(reader["Id_setor"]);

                            return new Usuario(id, nome, funcional, senha, tipo, id_setor);
                        }
                    }
                }

                return null;
            }
            catch (Exception ex)
            {
                Console.WriteLine("Erro ao buscar usuário por ID: " + ex.Message);
                throw;
            }
        }

        // Cria um novo usuário
        public static void CreateUsuario(string nome_usuario, string funcional, string senha, string tipo_usuario, int id_setor)
        {
            try
            {
                using (var connection = DbConnection())
                using (var comando = new SQLiteCommand(
                    "INSERT INTO Usuario (Nome_usuario, Funcional, Senha, Tipo_usuario, Id_setor) VALUES (@nome, @funcional, @senha, @tipo, @id_setor);", connection))
                {
                    comando.Parameters.AddWithValue("@nome", nome_usuario);
                    comando.Parameters.AddWithValue("@funcional", funcional);
                    comando.Parameters.AddWithValue("@senha", senha);
                    comando.Parameters.AddWithValue("@tipo", tipo_usuario);
                    comando.Parameters.AddWithValue("@id_setor", id_setor);
                    comando.ExecuteNonQuery();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Erro ao criar usuário: " + ex.Message);
                throw;
            }
        }

        // Atualiza um usuário
        public static void UpdateUsuario(int id_usuario, string nome_usuario, string funcional, string senha, string tipo_usuario, int id_setor)
        {
            try
            {
                using (var connection = DbConnection())
                using (var comando = new SQLiteCommand(
                    "UPDATE Usuario SET Nome_usuario = @nome, Funcional = @funcional, Senha = @senha, Tipo_usuario = @tipo, Id_setor = @id_setor WHERE Id_usuario = @id;", connection))
                {
                    comando.Parameters.AddWithValue("@id", id_usuario);
                    comando.Parameters.AddWithValue("@nome", nome_usuario);
                    comando.Parameters.AddWithValue("@funcional", funcional);
                    comando.Parameters.AddWithValue("@senha", senha);
                    comando.Parameters.AddWithValue("@tipo", tipo_usuario);
                    comando.Parameters.AddWithValue("@id_setor", id_setor);
                    comando.ExecuteNonQuery();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Erro ao atualizar usuário: " + ex.Message);
                throw;
            }
        }

        // Exclui um usuário
        public static void DeleteUsuario(int id_usuario)
        {
            try
            {
                using (var connection = DbConnection())
                using (var comando = new SQLiteCommand("DELETE FROM Usuario WHERE Id_usuario = @id;", connection))
                {
                    comando.Parameters.AddWithValue("@id", id_usuario);
                    comando.ExecuteNonQuery();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Erro ao deletar usuário: " + ex.Message);
                throw;
            }
        }
    }
}
