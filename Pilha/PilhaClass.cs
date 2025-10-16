using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pilha
{
    internal class PilhaClass
    {
        private Roupas Top {  get; set; }
        public PilhaClass()
        {
            this.Top = null;
        }
        public bool Vazia()
        {
            if (this.Top == null)
            {
                return true;
            }
            else
            {
                return false;
            }
        }
        public void Empilhar(Roupas r)
        {
            if (Vazia())
            {
                this.Top = r;
            }
            else
            {
                r.proximo = Top;
                this.Top = r;
            }
        }
        public Roupas Desempilhar()
        {
            if (Vazia())
            {
                Console.WriteLine("Pilha Vazia!");
                return null;
            }
            else
            {
                Roupas aux = Top;
                this.Top = this.Top.proximo;
                return aux;
            }
        }
        public void MostrarPilha()
        {
            if (Vazia())
            {
                Console.WriteLine("Pilha Vazia");
            }
            else
            {
                Console.WriteLine("Roupas na Pilha: ");
                Roupas aux = this.Top;
                while (aux != null)
                {
                    Console.WriteLine(aux.ToString());
                    aux = aux.proximo;
                }
            }
        }
    }
}
