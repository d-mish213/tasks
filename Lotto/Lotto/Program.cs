Console.WriteLine("---- LOTTO - wybierz 6 liczb (od 1 do 49) ----");

int[] choose = new int[6];

for (int i = 0; i < 6; i++)
{
    int num;
    do
    {
        Console.Write($"Podaj liczbę {i + 1}/6 (1-49): ");
        num = Convert.ToInt32(Console.ReadLine());

        if (num < 1 || num > 49)
            Console.WriteLine("  Błąd: liczba musi być od 1 do 49!");
        else if (Array.IndexOf(choose, num) != -1 && Array.IndexOf(choose, num) < i)
            Console.WriteLine("  Błąd: ta liczba już była!");
        else
            break;

    } while (true);

    choose[i] = num;
}

Array.Sort(choose);

Random rnd = new Random();
int[] wylosowane = new int[6];
int idx = 0;
while (idx < 6)
{
    int los = rnd.Next(1, 50);
    if (Array.IndexOf(wylosowane, los) == -1)
    {
        wylosowane[idx] = los;
        idx++;
    }
}
Array.Sort(wylosowane);

int trafienia = 0;

Console.WriteLine();
Console.Write("Trafione liczby: ");

for (int i = 0; i < 6; i++)
{
    for (int j = 0; j < 6; j++)
    {
        if (choose[i] == wylosowane[j])
        {
            Console.Write(choose[i] + " ");
            trafienia++;
            break;
        }
    }
}

Console.WriteLine($"\n\nTwoje liczby:     {string.Join(", ", choose)}");
Console.WriteLine($"Wylosowane:       {string.Join(", ", wylosowane)}");

Console.WriteLine();
Console.WriteLine($"Trafiłeś: {trafienia} liczb(y)!");

if (trafienia >= 3)
    Console.WriteLine(trafienia == 6 ? "SZÓSTKA! JESTEŚ BOGACZEM!" : "Gratulacje! Masz wygraną!");

Console.WriteLine();
Console.WriteLine("Koniec. Naciśnij Enter...");
Console.ReadLine();