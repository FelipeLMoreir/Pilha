using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pilha
{
    internal class Roupas
    {
        private string Nome {  get; set; }
        private string Descricao { get; set; }

        public Roupas proximo { get; set; }
        public Roupas(string nome, string desc)
        {
            this.Nome = nome;
            this.Descricao = desc;
        }

        public override string ToString()
        {
            return $"Nome: {Nome} \nDescrição: {Descricao}";
        }
    }
}
