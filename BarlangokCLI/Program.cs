using BarlangokCLI;
using System.Security.Cryptography.X509Certificates;
using System.Text;

const string SOLDIR = "S:\\c#\\cli\\Barlangok\\src\\";

List<Barlang> barlangok = new();

using (StreamReader sr = new($"{SOLDIR}\\barlangok.txt", Encoding.UTF8))
{
    _ = sr.ReadLine();
    while (!sr.EndOfStream)
    {
        Barlang b = new(sr.ReadLine());
        barlangok.Add(b);
    }
}

Console.WriteLine($"4. feladat: barlangok szama: {barlangok.Count}");

var miskolciAvg = barlangok.Where(b => b.Telepules.StartsWith("Miskolc")).Average(b => b.Melyseg);

Console.WriteLine($"5. feladat: az atlagos melyseg: {miskolciAvg:0.000} m");

Console.Write("6. feladat: kerem a vedettsegi szintet: ");
string input = Console.ReadLine();

Barlang vedettseg = barlangok.FindAll(x => x.Vedettseg == input).OrderByDescending(x => x.Hossz).First();

Console.WriteLine($"\tAzon: {vedettseg.Azon}\t\n\tNév: {vedettseg.Nev}\n\tHossz: {vedettseg.Hossz} m\n\tMélység: {vedettseg.Melyseg} m\t\n\tTelepülés: {vedettseg.Telepules}");

Console.WriteLine("7. feladat: Statisztika");

Dictionary<string, int> vedettsegStat = new();

var f7grp = barlangok.GroupBy(x => x.Vedettseg);

foreach (var grp in f7grp)
{
    Console.WriteLine($"\t{grp.Key}:".PadRight(30, '-') + $"> {grp.Count(), 3} db");

}

