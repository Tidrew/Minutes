using System;

class Program
{
    static (int heures, int minutes) ConvertirMinutes(int nbMin)
    {
        int heures = nbMin / 60;
        int minutes = nbMin % 60;
        return (heures, minutes);
    }

    static void Main()
    {
        Console.Write("Entrez un nombre de minutes : ");
        int nbMin = int.Parse(Console.ReadLine());

        var resultat = ConvertirMinutes(nbMin);

        Console.WriteLine($"Équivalent : {resultat.heures}h {resultat.minutes}min");
    }
}