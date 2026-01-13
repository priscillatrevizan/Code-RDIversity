Console.WriteLine("Hello, World!");

Console.WriteLine("---------- CARDÁPIO DIGITAL -----------");
Console.WriteLine("1 - Hambúrguer");
Console.WriteLine("2 - Pizza");
Console.WriteLine("3 - Refrigerante");
Console.WriteLine("4 - Batata Frita");
Console.WriteLine("---------------------------------------");

decimal total = 0m;
bool continuar = true;

while (continuar)
{
    Console.Write("\nDigite o número do próximo item para acrescentar no pedido, ou 'f' para finalizar: ");
    string entrada = Console.ReadLine() ?? string.Empty;

    if (entrada.Trim().Equals("f", StringComparison.OrdinalIgnoreCase))
    {
        continuar = false;
        break;
    }

    if (!int.TryParse(entrada, out int codigo))
    {
        Console.WriteLine("Código inválido.");
        continue;
    }

    switch (codigo)
    {
        case 1:
            Console.WriteLine("Produto: Hambúrguer | Valor: R$ 18,50");
            total += 18.50m;
            break;

        case 2:
            Console.WriteLine("Produto: Pizza | Valor: R$ 35,00");
            total += 35.00m;
            break;

        case 3:
            Console.WriteLine("Produto: Refrigerante | Valor: R$ 6,00");
            total += 6.00m;
            break;

        case 4:
            Console.WriteLine("Produto: Batata Frita | Valor: R$ 12,00");
            total += 12.00m;
            break;

        default:
            Console.WriteLine("Produto não encontrado.");
            break;
    }
}

Console.WriteLine($"\nTotal do pedido: R$ {total:F2}");
