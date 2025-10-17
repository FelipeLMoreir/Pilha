using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SistemaDesfazer
{
    internal class EditorTexto 
    {
        public Pilha Historico 
        {
            get;
            
            set
            {
                value.Topo = this.texto;
            }  
        }

        public string texto { get; set; }

        public void Digitar(string t)
        {
            Historico.Empilhar(t);
            t = this.texto;
        }
        public void Desfazer()
        {
            if (Historico == null)
            {
                Console.WriteLine("Não há nada para desfazer");
            }
            else
            {
                Historico.Desempilhar();
            }
        }
        public void MostrarHistorico()
        {
            Historico.ExibirPilha();
        }
        public override string ToString()
        {
            return $"{this.Historico}";
        }

    }
}
