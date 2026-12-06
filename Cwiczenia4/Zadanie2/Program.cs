Console.WriteLine("Podaj liczbe: ");
int liczba = int.Parse(Console.ReadLine());

int suma = 0;
int licznikcyfr = 0;

while (liczba > 0)
{
    suma = suma + liczba % 10;
    licznikcyfr++;
    liczba = liczba / 10;
}
Console.WriteLine($"Liczba cyfr: {licznikcyfr}");
Console.WriteLine($"Suma cyfr: {suma}");
