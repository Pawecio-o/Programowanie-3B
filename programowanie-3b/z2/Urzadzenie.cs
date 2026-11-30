using System;
using System.Collections.Generic;
using System.Text;

namespace z2
{
    internal abstract class Urzadzenie
    {
        bool JestWlaczone { get; set; }
        public void Wlacz() { JestWlaczone = true; }
        public void Wylacz() { JestWlaczone = false; }

        public abstract void ZwiększUstawienie(bool JestWlaczone);
    }

    internal class Lampa : Urzadzenie
    {
        public override void ZwiększUstawienie(bool JestWlaczone)
        {
            int Jasnosc = 25;

            if (JestWlaczone)
            {
                if(Jasnosc < 100)
                {
                    Jasnosc += 25;
                }
            }
        }
    }

    internal class Wentylator : Urzadzenie
    {
        public override void ZwiększUstawienie(bool JestWlaczone)
        {
            int Bieg = 1;
            if (JestWlaczone)
            {
                if (Bieg < 3)
                {
                    Bieg += 1;
                }
            }
        }
    }
}
