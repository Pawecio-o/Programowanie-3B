using z2;

Lampa lampa = new Lampa();
Wentylator wentylator = new Wentylator();
Pilot pilot = new Pilot(lampa);

pilot.Wlacz();
pilot.Zwieksz();
Console.WriteLine("Jasność lampt: " + lampa.Jasnosc + "%");

pilot.Wylacz();
pilot.Zwieksz();
pilot.Wlacz();
Console.WriteLine("Jasność lampy nadal: " + lampa.Jasnosc + "%");

pilot.WybierzUrzadzenie(wentylator);
pilot.Wlacz();
pilot.Zwieksz();
pilot.Zwieksz();
pilot.Zwieksz();
Console.WriteLine("Wentylator pracuje na biegu: " + wentylator.Bieg);

pilot.WybierzUrzadzenie(lampa);
pilot.Wlacz();
pilot.Zwieksz();
Console.WriteLine("Jasność lampy wzrasta do: " + lampa.Jasnosc + "%");