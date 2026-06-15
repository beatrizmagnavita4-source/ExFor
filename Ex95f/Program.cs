double somaIdades = 0;
int qtdMenor170 = 0;
double somaAlturas = 0;
int qtdMaior20 = 0;
for (int i = 1; i <= 45; i++)
{
    Console.Write("Idade: ");
    int idade = int.Parse(Console.ReadLine());
    Console.Write("Altura: ");
    double Altura = double.Parse(Console.ReadLine());
    if (Altura < 1.70)
    {
        somaIdades += idade;
        qtdMenor170++;
    }
    if (idade > 20)
    {
        somaIdades += idade;
        qtdMaior20++;
    }
}
Console.WriteLine("Media das idades ( <1,70m): " + (somaIdades / qtdMenor170));
Console.WriteLine("Media das alturas (>20 anos): " + (somaAlturas / qtdMaior20));
