using System;

/*
Klasa: Notatka
Opis: Przechowuje informacje o notatce.
Pola: licznik, id, tytul, tresc
Metody: Wyswietl, Diagnostyka
Autor: 3 Eryk Karabin
*/

class Notatka
{
    private static int licznik = 0;
    private int id;

    protected string tytul;
    protected string tresc;

    public Notatka(string tytul, string tresc)
    {
        licznik++;
        id = licznik;
        this.tytul = tytul;
        this.tresc = tresc;
    }

    public void Wyswietl()
    {
        Console.WriteLine("Tytul: " + tytul);
        Console.WriteLine("Tresc: " + tresc);
    }

    public void Diagnostyka()
    {
        Console.WriteLine(licznik + ";" + id + ";" + tytul + ";" + tresc);
    }
}

class Program
{
    static void Main()
    {
        Notatka notatka1 = new Notatka(
            "Nauka C#",
            "Powtorzyc klasy i konstruktory."
        );

        Notatka notatka2 = new Notatka(
            "Zakupy",
            "Kupic zeszyt i dlugopis."
        );

        Console.WriteLine("Pierwsza notatka:");
        notatka1.Wyswietl();
        notatka1.Diagnostyka();

        Console.WriteLine();

        Console.WriteLine("Druga notatka:");
        notatka2.Wyswietl();
        notatka2.Diagnostyka();
    }
}