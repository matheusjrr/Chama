using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace chama.API.ML.Tecnico
{
    public class Tecnico
    {
        public int Id_tecnico { get; set; }

        public string Nome_tecnico { get; set; }

        public string Funcional { get; set; }

        public string Senha { get; set; }

        public int Id_setor { get; set; }

        public Tecnico(int id_tecnico, string nome_tecnico, string funcional, string senha, int id_setor)
        {
            Id_tecnico = id_tecnico;
            Nome_tecnico = nome_tecnico;
            Funcional = funcional;
            Senha = senha;
            Id_setor = id_setor;
        }

        public Tecnico() { }
    }
}
