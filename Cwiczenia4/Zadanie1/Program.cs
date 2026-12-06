Console.WriteLine("Podaj liczbe N: ");
int liczba = int.Parse(Console.ReadLine());

Console.WriteLine("Podzielne przez 3: ");
for (int i = 1; i <= liczba; i++)
{
    if (i % 3 == 0)
    {
        Console.Write(i + " ");
    }
}
Console.WriteLine();
Console.WriteLine("Podzielne przez 5: ");
for (int i = 1; i <= liczba; i++)
{
    if (i % 5 == 0)
    {
        Console.Write(i + " ");
    }
}
Console.WriteLine();
Console.WriteLine("Podzielne przez 3 i 5: ");
for (int i = 1; i <= liczba; i++)
{
    if (i % 3 == 0 && i % 5 == 0)
    {
        Console.Write(i + " ");
    }
}