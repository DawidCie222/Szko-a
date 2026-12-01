Console.WriteLine("Podaj liczbe: ");
int liczba = int.Parse(Console.ReadLine());
Console.WriteLine("Liczba odrotna: ");

while (liczba > 0)
{
    Console.Write(liczba % 10);
    liczba = liczba / 10;
}