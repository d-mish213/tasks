Random rnd = new Random();
int wylosowana = rnd.Next(1, 101);
int proby = 0;
int odpowiedz;

Console.WriteLine("=== ZGADNIJ LICZBĘ (1-100) ===");

while (true)
{
    Console.Write("Podaj liczbę: ");
    odpowiedz = Convert.ToInt32(Console.ReadLine());
    proby++;

    if (odpowiedz == wylosowana)
    {
        Console.WriteLine();
        Console.WriteLine($"BRAWO! Zgadłeś liczbę {wylosowana} w {proby} prób!");
        break;
    }
    else if (odpowiedz < wylosowana)
    {
        Console.WriteLine("Za mała! Spróbuj jeszcze raz.");
    }
    else
    {
        Console.WriteLine("Za duża! Spróbuj jeszcze raz.");
    }
}

Console.WriteLine("\nKoniec gry. Naciśnij Enter...");
Console.ReadLine();