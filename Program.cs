using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace Belepteto
{

    class Program
    {
        static void Main(string[] args)
        {
            // 1. feladat
            List<Esemeny> adatok = File.ReadAllLines("bedat.txt")
                                       .Select(sor => new Esemeny(sor))
                                       .ToList();

            // 2. feladat

            var elso = adatok.First(e => e.Kod == 1);
            var utolso = adatok.Last(e => e.Kod == 2);

            Console.WriteLine("2. feladat");
            Console.WriteLine($"Az első tanuló {elso.Idopont}-kor lépett be a főkapun.");
            Console.WriteLine($"Az utolsó tanuló {utolso.Idopont}-kor lépett ki a főkapun.");

            // 3. feladat
            var kesok = adatok.Where(e => e.Kod == 1 && e.Percben > 7 * 60 + 50 && e.Percben <= 8 * 60 + 15)
                              .Select(e => $"{e.Idopont} {e.TanuloKod}");
            File.WriteAllLines("kesok.txt", kesok);

            // 4. feladat
            int ebedelokSzama = adatok.Count(e => e.Kod == 3);
            Console.WriteLine("4. feladat");
            Console.WriteLine($"A menzán aznap {ebedelokSzama} tanuló ebédelt.");

            // 5. feladat
            int konyvtarosokSzama = adatok.Where(e => e.Kod == 4)
                                         .Select(e => e.TanuloKod)
                                         .Distinct()
                                         .Count();

            Console.WriteLine("5. feladat");
            Console.WriteLine($"Aznap {konyvtarosokSzama} tanuló kölcsönzött a könyvtárban.");
            if (konyvtarosokSzama > ebedelokSzama)
                Console.WriteLine("Többen voltak, mint a menzán.");
            else
                Console.WriteLine("Nem voltak többen, mint a menzán.");

            // 6. feladat
            var erintettek = adatok.Where(e => e.Kod == 1 && e.Percben > 10 * 60 + 50 && e.Percben < 11 * 60)
                                   .Select(e => e.TanuloKod)
                                   .ToList();

            Console.WriteLine("6. feladat");
            Console.WriteLine("Az érintett tanulók:");
            Console.WriteLine(string.Join(" ", erintettek));

            // 7. feladat
            Console.WriteLine("7. feladat");
            Console.Write("Egy tanuló azonosítója=");
            string bekertKod = Console.ReadLine();

            var tanuloEsemenyei = adatok.Where(e => e.TanuloKod == bekertKod).ToList();

            if (!tanuloEsemenyei.Any())
            {
                Console.WriteLine("Ilyen azonosítójú tanuló aznap nem volt az iskolában.");
            }
            else
            {
                var elsoBe = tanuloEsemenyei.First(e => e.Kod == 1);
                var utolsoKi = tanuloEsemenyei.Last(e => e.Kod == 2);

                int kulonbsegPerc = utolsoKi.Percben - elsoBe.Percben;
                int ora = kulonbsegPerc / 60;
                int perc = kulonbsegPerc % 60;

                Console.WriteLine($"A tanuló érkezése és távozása között {ora} óra {perc} perc telt el.");
            }
        }
    }
}