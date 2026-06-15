Console.Write("Quantidade de funcionarios: ");
int qtd = int.Parse(Console.ReadLine());
double somaSalarios = 0;
double maiorSalario = 0;
double menorSalario = 0;
for (int i = 1; i <= qtd; i++)
{
    Console.Write("Nome: ");
    string nome = Console.ReadLine();
    Console.Write("Salario: ");
    double salario = double.Parse(Console.ReadLine());
    somaSalarios += salario;
    if (i == 1)
    {
        maiorSalario = salario;
        menorSalario = salario;
    }
    if (salario > maiorSalario)
    {
        maiorSalario = salario;
    }
    if (salario < menorSalario)
    {
        menorSalario = salario;
    }
}
double media = somaSalarios / qtd;
Console.WriteLine("Média dos salarios: " + media);
Console.WriteLine("Maior salário: " + maiorSalario);
Console.WriteLine("Menor salario: " + menorSalario);

