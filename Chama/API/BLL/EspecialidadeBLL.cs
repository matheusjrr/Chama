using chama.API.DAL;
using chama.API.ML.Especialidade;
using System;
using System.Collections.Generic;

namespace chama.API.BLL
{
    public class EspecialidadeBLL
    {
        public static List<Especialidade> ListarEspecialidades()
        {
            try
            {
                return EspecialidadeDAL.GetEspecialidades();
            }
            catch (Exception ex)
            {
                throw new Exception("Erro ao buscar as especialidades na camada de negócios.", ex);
            }
        }

        public static Especialidade GetEspecialidadeById(int id)
        {
            if (id <= 0)
                throw new ArgumentException("O ID da especialidade deve ser maior que zero.");

            try
            {
                var especialidade = EspecialidadeDAL.GetEspecialidadeById(id);

                if (especialidade == null)
                    throw new Exception("Especialidade não encontrada.");

                return especialidade;
            }
            catch (Exception ex)
            {
                throw new Exception("Erro ao buscar especialidade na camada de negócios.", ex);
            }
        }

        public static void CriarEspecialidade(string nome_especialidade)
        {
            if (string.IsNullOrWhiteSpace(nome_especialidade))
                throw new ArgumentException("O nome da especialidade é obrigatório.");

            try
            {
                EspecialidadeDAL.CreateEspecialidade(nome_especialidade);
            }
            catch (Exception ex)
            {
                throw new Exception("Erro ao criar especialidade na camada de negócios.", ex);
            }
        }

        public static void AtualizarEspecialidade(int id_especialidade, string nome_especialidade)
        {
            if (id_especialidade <= 0)
                throw new ArgumentException("O ID da especialidade deve ser maior que zero.");

            try
            {
                EspecialidadeDAL.UpdateEspecialidade(id_especialidade, nome_especialidade);
            }
            catch (Exception ex)
            {
                throw new Exception("Erro ao atualizar especialidade na camada de negócios.", ex);
            }
        }

        public static void DeletarEspecialidade(int id_especialidade)
        {
            if (id_especialidade <= 0)
                throw new ArgumentException("O ID da especialidade deve ser maior que zero.");

            try
            {
                EspecialidadeDAL.DeleteEspecialidade(id_especialidade);
            }
            catch (Exception ex)
            {
                throw new Exception("Erro ao deletar especialidade na camada de negócios.", ex);
            }
        }
    }
}
