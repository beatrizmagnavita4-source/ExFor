double graos = 1;
double total = 0;
for (int i = 1; i <= 64; i++)
{
    total += graos;
    graos *= 2;
}
Console.WriteLine("Total de grãos: " + total);
