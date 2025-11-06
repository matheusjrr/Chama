using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace chama.API.ML.Categoria
{
    public class Categoria
    {
        public int Id_categoria { get; set; }

        public string Nome_categoria { get; set; }

        public Categoria(int id_categoria, string nome_categoria)
        {
            Id_categoria = id_categoria;
            Nome_categoria = nome_categoria;
        }

        public Categoria() { }
    }
}

