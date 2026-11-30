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

    // Korak 2.
    static void JediRedom(int i, object[] vilice, int[] obroci)
    {
    }

    // Korak 3.
    static void JediKonobar(int i, object[] vilice, int[] obroci)
    {
    }

    // Korak 5 (neobavezno).
    static void JediVratiPaPonovi(int i, object[] vilice, int[] obroci)
    {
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
        Console.WriteLine($"{naziv}: {(zavrsili ? "završili" : "nisu završili")} nakon {sat.ElapsedMilliseconds} ms, obroka po filozofu: {string.Join(" ", obroci)}");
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
