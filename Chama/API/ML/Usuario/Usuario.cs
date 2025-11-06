using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace chama.API.ML.Usuario
{
    public class Usuario
    {
        public int Id_usuario { get; set; }

        public string Nome_usuario { get; set; }

        public string Funcional { get; set; }

        public string Senha { get; set; }

        public string Tipo_usuario { get; set; }

        public int Id_setor { get; set; }

        public Usuario(int id_usuario, string nome_usuario, string funcional, string senha, string tipo_usuario, int id_setor)
        {
            Id_usuario = id_usuario;
            Nome_usuario = nome_usuario;
            Funcional = funcional;
            Senha = senha;
            Tipo_usuario = tipo_usuario;
            Id_setor = id_setor;
        }

        public Usuario() { }
    }
}
