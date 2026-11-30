// Zadatak 1: filozofi za stolom
// 5 filozofa (taskova) i 5 vilica (brava). Filozof i jede s vilicama i (lijeva) i (i + 1) % 5 (desna) i dok jede drži obje.
// Main pokreće svaku inačicu, čeka najviše 5 s i ispisuje je li završila, vrijeme i broj obroka po filozofu.
// Mjeriti u Release konfiguraciji: dotnet run -c Release

using System.Diagnostics;
using System.Globalization;

static class Zadatak1_Filozofi
{
    const int F = 5;
    const int Obroka = 20_000;

    // Zadano: jedan obrok (filozof drži obje vilice).
    static void Jedi(int i, int[] obroci)
    {
        obroci[i]++;
        Thread.SpinWait(200);
    }

    // Zadano: lijeva, pa desna vilica.
    static void JediLijevaPaDesna(int i, object[] vilice, int[] obroci)
    {
        int lijeva = i, desna = (i + 1) % F;
        for (int k = 0; k < Obroka; k++)
        {
            lock (vilice[lijeva])
            {
                Thread.SpinWait(200);
                lock (vilice[desna])
                {
                    Jedi(i, obroci);
                }
            }
        }
    }

    // Korak 2: sve vilice imaju redni broj, a svi uzimaju prvo vilicu s manjim brojem (nema kružnog čekanja).
    static void JediRedom(int i, object[] vilice, int[] obroci)
    {
        int prva = Math.Min(i, (i + 1) % F), druga = Math.Max(i, (i + 1) % F);
        for (int k = 0; k < Obroka; k++)
        {
            lock (vilice[prva])
            {
                Thread.SpinWait(200);
                lock (vilice[druga])
                {
                    Jedi(i, obroci);
                }
            }
        }
    }

    // Korak 3: konobar pušta za stol najviše F − 1 = 4 filozofa, pa barem jedan uvijek dobije obje vilice.
    static readonly SemaphoreSlim konobar = new(F - 1);

    static void JediKonobar(int i, object[] vilice, int[] obroci)
    {
        int lijeva = i, desna = (i + 1) % F;
        for (int k = 0; k < Obroka; k++)
        {
            konobar.Wait();
            try
            {
                lock (vilice[lijeva])
                {
                    Thread.SpinWait(200);
                    lock (vilice[desna])
                    {
                        Jedi(i, obroci);
                    }
                }
            }
            finally
            {
                konobar.Release();
            }
        }
    }

    // Korak 5 (neobavezno): ako desna vilica nije slobodna, vrati lijevu i pokušaj ponovno.
    static void JediVratiPaPonovi(int i, object[] vilice, int[] obroci)
    {
        int lijeva = i, desna = (i + 1) % F;
        for (int k = 0; k < Obroka; k++)
        {
            while (true)
            {
                lock (vilice[lijeva])
                {
                    Thread.SpinWait(200);
                    if (Monitor.TryEnter(vilice[desna]))
                    {
                        try
                        {
                            Jedi(i, obroci);
                        }
                        finally
                        {
                            Monitor.Exit(vilice[desna]);
                        }
                        break;
                    }
                }
                Thread.Yield();
            }
        }
    }

    static void Pokreni(string naziv, Action<int, object[], int[]> jedi)
    {
        var vilice = new object[F];
        for (int v = 0; v < F; v++)
        {
            vilice[v] = new object();
        }
        var obroci = new int[F];
        var sat = Stopwatch.StartNew();
        var filozofi = new Task[F];
        for (int i = 0; i < F; i++)
        {
            int filozof = i;
            filozofi[i] = Task.Factory.StartNew(() => jedi(filozof, vilice, obroci), TaskCreationOptions.LongRunning);
        }
        bool zavrsili = Task.WaitAll(filozofi, 5000);
        Console.WriteLine($"{naziv}: {(zavrsili ? "završili" : "nisu završili")} nakon {sat.ElapsedMilliseconds} ms, obroka po filozofu: {string.Join(" ", obroci)}");   // zadano: nisu završili nakon 5007 ms, 130 12 3 7 0 (zastoj); JediRedom: 1355 ms; JediKonobar: 1585 ms; JediVratiPaPonovi: 3582 ms; svi 20.000 obroka
    }

    static void Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        CultureInfo.CurrentCulture = CultureInfo.GetCultureInfo("hr-HR");
        Console.WriteLine($"{F} filozofa, svaki {Obroka:N0} obroka, rok 5 s");
        Pokreni("Zadano, lijeva pa desna", JediLijevaPaDesna);
        Pokreni("Korak 2, JediRedom", JediRedom);
        Pokreni("Korak 3, JediKonobar", JediKonobar);
        Pokreni("Korak 5, JediVratiPaPonovi", JediVratiPaPonovi);
    }
}
