using z1;

ZlecenieDruku z1 = new DrukDokumentu("D-101", 45);
ZlecenieDruku z2 = new DrukPlakatu("P-102", 4);
ZlecenieDruku z3 = new DrukDokumentu("D-103", 20);
static void WyswietlPodsumowanie(ZlecenieDruku zlecenie)
{
    Console.WriteLine($"{zlecenie.Name} Przewidywany koszt:{zlecenie.ObliczKoszt()} zł, czas {zlecenie.ObliczCzasRealizacji()} min");
}

WyswietlPodsumowanie(z1);
WyswietlPodsumowanie(z2);
WyswietlPodsumowanie(z3);