for (int i = 1; i <= 10; i++)
{
    Console.WriteLine("Digite A: ");
    int A = int.Parse(Console.ReadLine());
    Console.WriteLine("Digite B ");
    int B = int.Parse(Console.ReadLine());
    int modulo = A % B;
    Console.WriteLine("Módulo = " + modulo);
}
