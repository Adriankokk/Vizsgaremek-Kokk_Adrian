using fociVB;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace fociVB
{
    internal class Vilagbajnoksag
    {
        public int Ev {  get; set; }
        public string Rendezo { get; set; }
        public string Bajnok { get; set; }

        public Vilagbajnoksag(int ev, string rendezo, string bajnok)
        {
            Ev = ev;
            Rendezo = rendezo;
            Bajnok = bajnok;
        }

        public Vilagbajnoksag(string sor) 
        {
            string[] adatok = sor.Split(',');
            Ev = int.Parse(adatok[0]);
            Rendezo = adatok[1];
            Bajnok = adatok[2];
        }
        static void Main(string[] args)
        {
            List<Vilagbajnoksag> vbLista = new List<Vilagbajnoksag>();

            string[] sorok = File.ReadAllLines("focivb.txt");
            for (int i = 1; i < sorok.Length; i++)
            {
                vbLista.Add(new Vilagbajnoksag(sorok[i]));
            }

            Console.WriteLine($"Világbajnokságok száma: {vbLista.Count} db");
            
            List<Vilagbajnoksag> rendezettVB = vbLista.OrderBy(vb => vb.Ev).ToList();
            Vilagbajnoksag elso = rendezettVB.First();
            Vilagbajnoksag utolso = rendezettVB.Last();
            Console.WriteLine($"\tElső VB: {elso.Ev} - Rendező: {elso.Rendezo}, Győztes: {elso.Bajnok}");
            Console.WriteLine($"\tUtolsó VB: {utolso.Ev} - Rendező: {utolso.Rendezo}, Győztes: {utolso.Bajnok}");

            // 6. Keresés évszám alapján – 10 pont
            Console.Write("6. feladat: Kérek egy évszámot: ");
            int keresettEv = int.Parse(Console.ReadLine());

            Vilagbajnoksag talalat = vbLista.FirstOrDefault(vb => vb.Ev == keresettEv);
            if (talalat != null)
            {
                Console.WriteLine($"\tRendező: {talalat.Rendezo}, Világbajnok: {talalat.Bajnok}");
            }
            else
            {
                Console.WriteLine("\tEbben az évben nem volt világbajnokság.");
            }

            // 7. Világbajnoki címek száma – 15 pont
            Console.Write("7. feladat: Kérek egy országnevet: ");
            string keresettOrszag = Console.ReadLine();

            int cimekSzama = vbLista.Count(vb => vb.Bajnok.Equals(keresettOrszag, StringComparison.OrdinalIgnoreCase));
            Console.WriteLine($"\t{keresettOrszag} világbajnoki címeinek száma: {cimekSzama}");

            // 8. Rendezés – 10 pont
            Console.WriteLine("8. feladat: Világbajnokságok csökkenő sorrendben:");
            var csokkenoLista = vbLista.OrderByDescending(vb => vb.Ev);

            Console.WriteLine($"{"Év",-6} {"Rendező",-20} {"Világbajnok",-20}");
            foreach (var vb in csokkenoLista)
            {
                Console.WriteLine($"{vb.Ev,-6} {vb.Rendezo,-20} {vb.Bajnok,-20}");
            }

            Console.ReadKey();
        }
    }
}
