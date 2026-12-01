Console.WriteLine("Podaj N: ");
int liczba = int.Parse(Console.ReadLine());

for (int i = 1; i <= liczba; i++)
{
    Console.WriteLine($"{i} - kwadrat: {i * i}");
}