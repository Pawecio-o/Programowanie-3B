using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Security.Cryptography.X509Certificates;
using System.Text;

namespace ExamTaskConsoleApp._2022_06_02
{
    internal class Startowa
    {
        public void Start()
        {
            
        }
        public class Osoba
        {
            private int Id { get; set; }
            private string Imie { get; set; }
            public static int LInstancji = 0;

            public Osoba()
            {
                this.Id = 0;
                this.Imie = "";
                LInstancji++;
            }
            public Osoba(int id, string imie)
            {
                this.Id = id;
                this.Imie = imie;
                LInstancji++;
            }
            public Osoba(Osoba innaOsoba)
            {
                if (innaOsoba != null)
                {
                    this.Id = innaOsoba.Id;
                    this.Imie = innaOsoba.Imie;
                    LInstancji++;
                }
                else
                {
                    this.Id = 0;
                    this.Imie = "";
                    LInstancji++;
                }
            }
            public void WypiszImie(string ArgumentImie)
            {
                if(Imie != null && Imie != "")
                {
                    Console.WriteLine($"Cześć {ArgumentImie} Mam na imię {Imie}");
                }
                else 
                {
                    Console.WriteLine("Brak danych");
                }
            }
        }
    }
}