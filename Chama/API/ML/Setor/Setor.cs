using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace chama.API.ML.Setor
{
    public class Setor
    {
        public int Id_setor { get; set; }

        public string Nome_setor { get; set; }

        public Setor(int id_setor, string nome_setor)
        {
            Id_setor = id_setor;
            Nome_setor = nome_setor;
        }

        public Setor() { }
    }
}
