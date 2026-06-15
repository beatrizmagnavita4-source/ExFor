
Console.Write("Digite um numero: ");
int n = int.Parse(Console.ReadLine());
long fatorial = 1;
for (int i = 1; i <= n; i++)
{
    fatorial *= i;
}
Console.WriteLine("Fatorial = " + fatorial);