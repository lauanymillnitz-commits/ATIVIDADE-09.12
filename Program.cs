using AULA_08._12;

Produto produto = new Produto();
List<Produto> produtos = new List<Produto>();

int opcao = 0;
                                                                                            
while (opcao != 4)
{
    Console.WriteLine("Escolha a opção que você deseja: \n 1- Adicionar produto \n 2- Calcular total  \n 3-Listar produtos  \n 4-Sair");
    opcao = int.Parse(Console.ReadLine());

    switch (opcao)
    {
        case 1:
            Console.WriteLine("Digite o nome do produto: ");
            produto.Nome = Console.ReadLine();

            Console.WriteLine("Digite a quantidade: ");
            produto.Quantidade = int.Parse(Console.ReadLine());

            Console.WriteLine("Digite o preço: ");
            produto.Preco = double.Parse(Console.ReadLine());
            produtos.Add(produto);
            break;

        case 2:
            double total = 0;
            foreach (var p in produtos)
            {
                total += p.CalcularTotal();
            }
            Console.WriteLine($"O Preço total dos produtos é: {total}");
            break;

        case 3:
            Console.WriteLine("Lista de produtos:");
            foreach (var p in produtos)
            {
                Console.WriteLine($"Nome: {p.Nome}, Quantidade: {p.Quantidade}, Preço: {p.Preco}");
            }
            break;
        case 4:
            Console.WriteLine("Saindo...");
            break;
        default:
            Console.WriteLine("Opção inválida!");
            break;
    }
}