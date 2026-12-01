Console.WriteLine("Podaj liczbe: ");
double liczba1 = double.Parse(Console.ReadLine());

Console.WriteLine("Podaj drugą liczbe: ");
double liczba2 = double.Parse(Console.ReadLine());

Console.WriteLine("1 = Dodawanie");
Console.WriteLine("2 = Odejmowanie");
Console.WriteLine("3 = Mnożenie");
Console.WriteLine("4 = Dzielenie");

Console.WriteLine("Wybierz opcje: ");
int opcja = int.Parse(Console.ReadLine());

if (opcja == 1)
{
    Console.WriteLine(liczba1 + liczba2);
}
else if (opcja == 2)
{
    Console.WriteLine(liczba1 - liczba2);
}
else if (opcja == 3)
{
    Console.WriteLine (liczba1 * liczba2);
}
else if (opcja == 4)
{
    if (liczba2 == 0)
    {
        Console.WriteLine("Nie można dzielić przez zero");
    }
    else
    {
        Console.WriteLine (liczba1 / liczba2);
    }
}
else
{
    Console.WriteLine("Źle wybrana opcja!");
}
