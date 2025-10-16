using Pilha;

Console.WriteLine("Pilha de Roupas");
PilhaClass pilha = new PilhaClass();
string nome = "", desc = "";
int op;

do
{
    Console.WriteLine("Escolha uma opção:\n1 - Adicionar Roupa" +
       "\n2 - Remover Roupa" +
       "\n3 - Exibir a Pilha de Roupas\n0 - Sair");
    op = int.Parse(Console.ReadLine()!);

    switch (op)
    {
        case 1:
            Console.WriteLine("Digite o nome da roupa que deseja adicionar:");
            nome = Console.ReadLine()!;
            Console.WriteLine("Digite a descrição da roupa que deseja adicionar:");
            desc = Console.ReadLine()!;
            Roupas r = new(nome, desc);
            pilha.Empilhar(r);
            Console.Clear();
            break;
        case 2:
            pilha.Desempilhar();
            break;
        case 3:
            pilha.MostrarPilha();
            break;
        default:
            break;
    }
}
while (op != 0);