Console.Write("Quantas vezes deseja executar? ");
int N = int.Parse(Console.ReadLine());
for (int i = 1; i <= N; i++)
{
    Console.WriteLine("Digite A: ");
    int A = int.Parse(Console.ReadLine());
    Console.WriteLine("Digite B: ");
    int B = int.Parse(Console.ReadLine());
    int modulo = A % B;
    Console.WriteLine("Módulo = " + modulo);
}
