using System;
using System.Collections.Generic;
using System.Text;

namespace z2
{
    abstract class Urzadzenie
    {
        public bool JestWlaczone { get; set; }
        public void Wlacz() { JestWlaczone = true; }
        public void Wylacz() { JestWlaczone = false; }

        public abstract void ZwiekszUstawienie(bool JestWlaczone);

    }

    class Lampa : Urzadzenie
    {
        public int Jasnosc = 25;
        public override void ZwiekszUstawienie(bool JestWlaczone)
        {
            if (JestWlaczone && Jasnosc < 100)
            {
                    Jasnosc += 25;
            }
        }
    }

    class Wentylator : Urzadzenie
    {
        public int Bieg = 1;
        public override void ZwiekszUstawienie(bool JestWlaczone)
        {
            if (JestWlaczone && Bieg < 3)
            {
                    Bieg += 1;
            }
        }
    }

    class Pilot
    {
        private Urzadzenie urzadzenie;
        public bool CzyWlaczone;

        public Pilot(Urzadzenie urzadzenie)
        {
            this.urzadzenie = urzadzenie;
        }

        public void WybierzUrzadzenie(Urzadzenie urzadzenie)
        {
            this.urzadzenie = urzadzenie;
        }

        public void Wlacz()
        {
            urzadzenie.Wlacz();
            CzyWlaczone = true;
        }

        public void Wylacz()
        {
            urzadzenie.Wylacz();
            CzyWlaczone = false;
        }

        public void Zwieksz()
        {
            urzadzenie.ZwiekszUstawienie(CzyWlaczone);
        }
    }
}
