using chama.API.DAL;
using chama.API.ML.Usuario;
using System;
using System.Collections.Generic;

namespace chama.API.BLL
{
    public class UsuarioBLL
    {
        public static List<Usuario> ListarUsuarios()
        {
            try
            {
                return UsuarioDAL.GetUsuarios();
            }
            catch (Exception ex)
            {
                throw new Exception("Erro ao buscar os usuários na camada de negócios.", ex);
            }
        }

        public static Usuario GetUsuarioById(int id)
        {
            if (id <= 0)
                throw new ArgumentException("O ID do usuário deve ser maior que zero.");

            try
            {
                var usuario = UsuarioDAL.GetUsuarioById(id);

                if (usuario == null)
                    throw new Exception("Usuário não encontrado.");

                return usuario;
            }
            catch (Exception ex)
            {
                throw new Exception("Erro ao buscar usuário na camada de negócios.", ex);
            }
        }

        public static void CriarUsuario(string nome_usuario, string funcional, string senha, string tipo_usuario, int id_setor)
        {
            if (string.IsNullOrWhiteSpace(nome_usuario))
                throw new ArgumentException("O nome do usuário é obrigatório.");

            if (string.IsNullOrWhiteSpace(funcional))
                throw new ArgumentException("O funcional do usuário é obrigatório.");

            if (string.IsNullOrWhiteSpace(senha))
                throw new ArgumentException("A senha do usuário é obrigatória.");

            if (string.IsNullOrWhiteSpace(tipo_usuario))
                throw new ArgumentException("O tipo do usuário é obrigatório.");

            try
            {
                UsuarioDAL.CreateUsuario(nome_usuario, funcional, senha, tipo_usuario, id_setor);
            }
            catch (Exception ex)
            {
                throw new Exception("Erro ao criar usuário na camada de negócios.", ex);
            }
        }

        public static void AtualizarUsuario(int id_usuario, string nome_usuario, string funcional, string senha, string tipo_usuario, int id_setor)
        {
            if (id_usuario <= 0)
                throw new ArgumentException("O ID do usuário deve ser maior que zero.");

            try
            {
                UsuarioDAL.UpdateUsuario(id_usuario, nome_usuario, funcional, senha, tipo_usuario, id_setor);
            }
            catch (Exception ex)
            {
                throw new Exception("Erro ao atualizar usuário na camada de negócios.", ex);
            }
        }

        public static void DeletarUsuario(int id_usuario)
        {
            if (id_usuario <= 0)
                throw new ArgumentException("O ID do usuário deve ser maior que zero.");

            try
            {
                UsuarioDAL.DeleteUsuario(id_usuario);
            }
            catch (Exception ex)
            {
                throw new Exception("Erro ao deletar usuário na camada de negócios.", ex);
            }
        }
    }
}
