using SistemaDesfazer;

string texto;
int opcao;

EditorTexto editorTexto = new EditorTexto();

do
{
    Console.WriteLine("Escolha uma das opções a seguir:\n1 - Digitar novo texto" +
    "\n2 - Desfazer última ação\n3 - Msotrar histórico\n0 - Sair");
    opcao = int.Parse(Console.ReadLine()!);

    switch (opcao)
    {
        case 1:
            Console.WriteLine("Digite o texto que deseja inserir:");
            texto = Console.ReadLine()!;
            editorTexto.Digitar(texto);
            Console.Clear();
            break;
        case 2:
            editorTexto.Desfazer();
            break;
        case 3:
            editorTexto.MostrarHistorico();
            break;
        default:
            break;
    }

}
while (opcao != 0);