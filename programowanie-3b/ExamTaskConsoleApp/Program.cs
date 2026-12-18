using static ExamTaskConsoleApp._2022_06_02.Startowa;
//2022-06-02
Console.WriteLine($"Liczba zarejestrowanych osób to: {Osoba.LInstancji}");

Osoba o1 = new Osoba();
o1.WypiszImie("Jan");

Osoba o2 = new Osoba(1, "Piotr");
o2.WypiszImie("Jan");

Osoba o3 = new Osoba(o2);
o2.WypiszImie("Jan");

Console.WriteLine($"Liczba zarejestrowanych osób to: {Osoba.LInstancji}");