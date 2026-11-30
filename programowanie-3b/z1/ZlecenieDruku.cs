using System;
using System.Collections.Generic;
using System.Text;

namespace z1
{
    internal abstract class ZlecenieDruku
    {
        protected ZlecenieDruku(string name, int liczbaSztuk)
        {
            Name = name;
            LiczbaSztuk = liczbaSztuk;
        }
        public string Name { get; set; }
        public int LiczbaSztuk { get; set; }
        public decimal CenaZaSztuke = 2;
        public virtual decimal ObliczKoszt()
        {
            return CenaZaSztuke * LiczbaSztuk;
        }

        public abstract int ObliczCzasRealizacji();
    }

    internal class DrukDokumentu : ZlecenieDruku
    {
        public DrukDokumentu(string Name, int LiczbaSztuk)
        : base(Name, LiczbaSztuk)
        {

        }
        public override int ObliczCzasRealizacji()
        {
            return ((LiczbaSztuk + 19) / 20);
        }
    }

    internal class DrukPlakatu : ZlecenieDruku
    {
        public DrukPlakatu(string Name, int LiczbaSztuk)
        : base(Name, LiczbaSztuk)
        {

        }
        public override decimal ObliczKoszt()
        {
            return (CenaZaSztuke * LiczbaSztuk) + 12;
        }
        public override int ObliczCzasRealizacji()
        {
            return ((LiczbaSztuk * 3) + 5);
        }
    }

}
