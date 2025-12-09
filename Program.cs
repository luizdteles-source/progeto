
using _08_12_25;

Mercado m = new Mercado();
int opçao =0;
bool produtoemEstoque = false;

while (opçao != 4)
{
    Console.WriteLine("1- Cadastrar Produto");
    Console.WriteLine("2- Verificar Produto em Estoque");
    Console.WriteLine("3- Ver Total do Produto em Estoque");
    Console.WriteLine("4- Sair");
   
    opçao = int.Parse(Console.ReadLine());


    switch (opçao)
    {
        case 1:
            Console.WriteLine("Digite o nome do produto:");
            m.Nome = Console.ReadLine();
            Console.WriteLine("Digite o preço do produto:");
            m.Preço = double.Parse(Console.ReadLine());
            Console.WriteLine("Digite a quantidade do produto:");
            m.QuantosTem = int.Parse(Console.ReadLine());
            produtoemEstoque = true;
            break;
        case 2:
            if (produtoemEstoque)
            {
                Console.WriteLine($"Produto {m.Nome} está em estoque com {m.QuantosTem} unidades.");
            }
            else
            {
                Console.WriteLine("Nenhum produto cadastrado.");
            }
            break;
        case 3:
            if (produtoemEstoque)
            {
                Console.WriteLine($"Total do produto em estoque: R$ {m.Total()}");
            }
            else
            {
                Console.WriteLine("Nenhum produto cadastrado.");
            }
            break;
            case 4:
            Console.WriteLine("Saindo...");
            break;
    }
}
//////////////////////////////////////////////////////////////////
