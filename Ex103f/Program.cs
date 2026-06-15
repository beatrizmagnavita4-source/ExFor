Console.Write("Massa inicial (gramas): ");
double massa = double.Parse(Console.ReadLine());
int tempo = 0;
while (massa >+0.05)
{
    massa = massa / 2;
    tempo += 50;
}
Console.WriteLine("Tempo necessario: " + tempo + " segundos");