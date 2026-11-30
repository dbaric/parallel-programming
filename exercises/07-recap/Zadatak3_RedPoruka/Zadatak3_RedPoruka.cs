// Zadatak 3: red poruka
// RedPoruka: Stavi dodaje poruku, Uzmi čeka dok poruke nema i vraća je, a nakon Zatvori i praznog reda vraća null.
// Main tri puta: 1 producent stavi 200.000 poruka (0, 1, 2, …) i zatvori red; 4 potrošača uzimaju dok ne dobiju null.
// Ispisuje koliko je poruka uzeto, koliko je puta Uzmi bacio iznimku i je li svaka poruka uzeta točno jednom.

using System.Globalization;

class RedPoruka
{
    readonly Queue<int> red = new();
    readonly object brava = new();
    bool zatvoren;

    public void Stavi(int poruka)
    {
        lock (brava)
        {
            red.Enqueue(poruka);
            Monitor.PulseAll(brava);
        }
    }

    public void Zatvori()
    {
        lock (brava)
        {
            zatvoren = true;
            Monitor.PulseAll(brava);
        }
    }

    // Vraća poruku ili null ako je red zatvoren i prazan.
    public int? Uzmi()
    {
        lock (brava)
        {
            // while, ne if: nakon buđenja drugi potrošač je možda već uzeo poruku, pa uvjet treba provjeriti ponovno.
            while (red.Count == 0 && !zatvoren)
            {
                Monitor.Wait(brava);
            }
            if (red.Count == 0 && zatvoren)
            {
                return null;
            }
            return red.Dequeue();
        }
    }
}

static class Zadatak3_RedPoruka
{
    const int Poruka = 200_000;

    static void Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        CultureInfo.CurrentCulture = CultureInfo.GetCultureInfo("hr-HR");
        for (int pokusaj = 1; pokusaj <= 3; pokusaj++)
        {
            var red = new RedPoruka();
            var uzeta = new int[Poruka];
            int iznimki = 0;
            var potrosaci = new Task[4];
            for (int p = 0; p < potrosaci.Length; p++)
            {
                potrosaci[p] = Task.Factory.StartNew(() =>
                {
                    while (true)
                    {
                        int? poruka;
                        try
                        {
                            poruka = red.Uzmi();
                        }
                        catch (InvalidOperationException)
                        {
                            Interlocked.Increment(ref iznimki);
                            continue;
                        }
                        if (poruka == null)
                        {
                            return;
                        }
                        Interlocked.Increment(ref uzeta[poruka.Value]);
                    }
                }, TaskCreationOptions.LongRunning);
            }
            for (int i = 0; i < Poruka; i++)
            {
                red.Stavi(i);
                Thread.SpinWait(100);   // producent je malo sporiji od potrošača
            }
            red.Zatvori();
            Task.WaitAll(potrosaci);
            bool tocnoJednom = uzeta.All(x => x == 1);
            Console.WriteLine($"Pokušaj {pokusaj}: uzeto {uzeta.Sum():N0}, Uzmi bacio iznimku {iznimki:N0} puta, svaka poruka točno jednom: {(tocnoJednom ? "da" : "ne")}");   // sva tri pokušaja: uzeto 200.000, iznimki 0, točno jednom: da
        }
    }
}
