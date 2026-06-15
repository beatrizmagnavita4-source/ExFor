double totalHotel = 0;
for (int i = 1; i <= 30; i++)
{
    Console.Write("Nome do cliente: ");
    string nome = Console.ReadLine();
    Console.Write("Número de diarias: ");
    int diarias = int.Parse(Console.ReadLine());
    double taxa;

    if (diarias < 15)
    {
        taxa = 4.00;
    }
    else if (diarias == 15)
    {
        taxa = 3.60;
    }
    else
    {
            taxa = 3.00;
        }
        double totalConta = diarias * (50 + taxa);
        Console.WriteLine("Cliente: " + nome);
        Console.WriteLine("Total da conta: R$ " + totalConta);
        totalHotel += totalConta;
    }
Console.WriteLine("Total ganho pelo hotel: R$ " + totalHotel);