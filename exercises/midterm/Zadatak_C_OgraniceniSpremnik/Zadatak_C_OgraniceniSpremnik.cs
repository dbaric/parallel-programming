// Domaća zadaća 1, zadatak C: ograničeni spremnik i narudžbe.
// Pokretanje (iz mape zadatka, uvijek u Release):
//   dotnet run -c Release                 sve: tablica koraka 3 (M = 2, 4; K = 1, 50; 10 s), pa varijante koraka 4
//   dotnet run -c Release -- M K          producente zaustavlja tipka Enter (bez tipkovnice: 10 s)
//   dotnet run -c Release -- M K sekundi  producente zaustavlja timer
// Iznos narudžbe: [100, 10^5] centi (u tekstu zadatka je 10^5 ispisano kao »105«; zbrojevi u primjerima to potvrđuju).

using System.Collections.Concurrent;
using System.Diagnostics;
using System.Globalization;

record Narudzba(int Broj, int Iznos);

enum Inacica
{
    Ispravna,          // BlockingCollection(K): Add čeka kad je pun, CompleteAdding + GetConsumingEnumerable za gašenje
    BezOgranicenja,    // korak 4a: spremnik bez kapaciteta, producent provjeri Count < K pa tek onda stavi
    PotrosacOdlazi,    // korak 4b: potrošač završi čim vidi prazan spremnik
}

record Rezultat(int Stvoreno, int Obradeno, long ZbrojStvorenih, long ZbrojObradenih, int ViseNegoJednom, int Nijednom, int Najvise, double Sekundi);

static class Zadatak_C_OgraniceniSpremnik
{
    static int sljedeciBroj;   // jedinstveni redni brojevi u cijelom programu
    static volatile bool stani;

    static Rezultat Pokreni(int m, int k, Inacica inacica, Action cekajZaustavljanje)
    {
        sljedeciBroj = 0;
        stani = false;
        var spremnik = inacica == Inacica.BezOgranicenja ? new BlockingCollection<Narudzba>() : new BlockingCollection<Narudzba>(k);

        var sat = Stopwatch.StartNew();
        var obradeno = new List<Narudzba>[m];
        var potrosaci = new Task[m];
        for (int c = 0; c < m; c++)
        {
            int id = c;
            obradeno[id] = new List<Narudzba>();
            potrosaci[c] = Task.Factory.StartNew(() =>
            {
                var rnd = new Random();
                void Obradi(Narudzba n)
                {
                    Thread.Sleep(rnd.Next(1, 6));
                    obradeno[id].Add(n);
                }
                if (inacica == Inacica.PotrosacOdlazi)
                {
                    while (spremnik.TryTake(out var n))   // prazan spremnik = kraj
                    {
                        Obradi(n);
                    }
                }
                else
                {
                    foreach (var n in spremnik.GetConsumingEnumerable())   // vraća sve preostale narudžbe, pa završi nakon CompleteAdding
                    {
                        Obradi(n);
                    }
                }
            }, TaskCreationOptions.LongRunning);
        }

        var stvoreno = new int[m];
        var zbrojStvorenih = new long[m];
        var najvise = new int[m];
        var producenti = new Task[m];
        for (int p = 0; p < m; p++)
        {
            int id = p;
            producenti[p] = Task.Factory.StartNew(() =>
            {
                var rnd = new Random();
                while (true)
                {
                    Thread.Sleep(rnd.Next(1, 4));
                    if (stani)
                    {
                        return;
                    }
                    var n = new Narudzba(Interlocked.Increment(ref sljedeciBroj), rnd.Next(100, 100_001));
                    stvoreno[id]++;
                    zbrojStvorenih[id] += n.Iznos;
                    switch (inacica)
                    {
                        case Inacica.BezOgranicenja:
                            while (spremnik.Count >= k)   // provjera, pa stavljanje: između njih drugi producent može stati na isto mjesto
                            {
                                Thread.Yield();
                            }
                            Thread.Yield();
                            spremnik.Add(n);
                            break;
                        case Inacica.PotrosacOdlazi:
                            while (!spremnik.TryAdd(n, 50))   // nema potrošača, pa Add ne bi nikad završio; odustani kad se zatraži zaustavljanje
                            {
                                if (stani)
                                {
                                    return;
                                }
                            }
                            break;
                        default:
                            spremnik.Add(n);
                            break;
                    }
                    najvise[id] = Math.Max(najvise[id], spremnik.Count);
                }
            }, TaskCreationOptions.LongRunning);
        }

        cekajZaustavljanje();
        stani = true;
        Task.WaitAll(producenti);
        spremnik.CompleteAdding();   // tek kad su svi producenti gotovi
        Task.WaitAll(potrosaci);
        sat.Stop();

        int ukupnoStvoreno = stvoreno.Sum();
        var puta = new int[ukupnoStvoreno + 1];
        long zbrojObradenih = 0;
        int ukupnoObradeno = 0;
        foreach (var lista in obradeno)
        {
            foreach (var n in lista)
            {
                puta[n.Broj]++;
                zbrojObradenih += n.Iznos;
                ukupnoObradeno++;
            }
        }
        int vise = 0, nijednom = 0;
        for (int i = 1; i <= ukupnoStvoreno; i++)
        {
            if (puta[i] > 1) vise++;
            if (puta[i] == 0) nijednom++;
        }
        return new Rezultat(ukupnoStvoreno, ukupnoObradeno, zbrojStvorenih.Sum(), zbrojObradenih, vise, nijednom, najvise.Max(), sat.Elapsed.TotalSeconds);
    }

    static void Ispisi(string naziv, Rezultat r)
    {
        Console.WriteLine($"{naziv}: stvoreno {r.Stvoreno:N0}, obrađeno {r.Obradeno:N0}; zbroj stvorenih {r.ZbrojStvorenih:N0}, " +
                          $"zbroj obrađenih {r.ZbrojObradenih:N0}; obrađenih više puta {r.ViseNegoJednom}, nijednom {r.Nijednom:N0}; " +
                          $"najviše u spremniku {r.Najvise}; obrađenih u sekundi {r.Obradeno / r.Sekundi:N0}");
    }

    static void Main(string[] args)
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        CultureInfo.CurrentCulture = CultureInfo.GetCultureInfo("hr-HR");

        if (args.Length >= 2)
        {
            int m = int.Parse(args[0]), k = int.Parse(args[1]);
            Action cekaj;
            if (args.Length >= 3)
            {
                int sekundi = int.Parse(args[2]);
                cekaj = () => Thread.Sleep(sekundi * 1000);
            }
            else
            {
                cekaj = () =>
                {
                    Console.WriteLine("Pritisnite Enter za zaustavljanje producenata.");
                    if (Console.IsInputRedirected || Console.ReadLine() == null)
                    {
                        Console.WriteLine("Nema tipkovnice: zaustavljam nakon 10 s.");
                        Thread.Sleep(10_000);
                    }
                };
            }
            Ispisi($"M = {m}, K = {k}", Pokreni(m, k, Inacica.Ispravna, cekaj));
            return;
        }

        Console.WriteLine("Korak 3: producenti se zaustavljaju nakon 10 s");
        foreach (int m in new[] { 2, 4 })
        {
            foreach (int k in new[] { 1, 50 })
            {
                Ispisi($"M = {m}, K = {k}", Pokreni(m, k, Inacica.Ispravna, () => Thread.Sleep(10_000)));
            }
        }

        Console.WriteLine();
        Console.WriteLine("Korak 4: M = 4, K = 1, 5 s");
        Ispisi("a) bez ograničenja + provjera Count < K", Pokreni(4, 1, Inacica.BezOgranicenja, () => Thread.Sleep(5_000)));
        Ispisi("b) potrošač završi na praznom spremniku", Pokreni(4, 1, Inacica.PotrosacOdlazi, () => Thread.Sleep(5_000)));
    }
}
