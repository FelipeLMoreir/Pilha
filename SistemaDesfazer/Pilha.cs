using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SistemaDesfazer
{
    internal class Pilha
    {
        private string Top { get; set; }
        public string proximo { get; set; }

        public Pilha()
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
        public bool Cheia()
        {
            if (this.Top != null)
            {
                return true;
            }
            else
            {
                return false;
            }
        }
        public void Empilhar(string t)
        {
            if (Vazia())
            {
                this.Top = t;
            }
            else if (Cheia())
            {
                Console.WriteLine("A pilha está cheia tente remover um item");
            }
            else
            {
                proximo = Top;
                this.Top = t;
            }
        }
        public string Topo()
        {
            if (Vazia())
            {
                Console.WriteLine("Pilha Vazia!");
                return null;
            }
            else
            {

                return Top;
            }
        }
        public string Desempilhar()
        {
            if (Vazia())
            {
                Console.WriteLine("Pilha Vazia!");
                return null;
            }
            else
            {

                string aux = Top;
                Console.WriteLine($"O elemento retirado é {aux}");
                this.Top = proximo;
                return aux;
            }
        }
        public void ExibirPilha()
        {
            if (Vazia())
            {
                Console.WriteLine("Pilha Vazia");
            }
            else
            {
                Console.WriteLine("Textos na Pilha: ");
                string aux = this.Top;
                while (aux != null)
                {
                    Console.WriteLine(aux.ToString());
                    aux = proximo;
                }
            }
        }
    }
}
