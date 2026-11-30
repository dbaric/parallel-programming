// Zadatak 4: pet grešaka
// Svaka od pet metoda ima jednu grešku iz tjedana 1–6. Main svaku pokrene tri puta i ispiše očekivano i dobiveno.
// Popravite svaku metodu tako da uvijek daje očekivano. Ne mijenjajte što metoda računa, nego kako.

using System.Globalization;

static class Zadatak4_PetGresaka
{
    // 1. Kvadrati brojeva 0 … n − 1, svaki u svom tasku. Vraća zbroj kvadrata.
    static long Kvadrati(int n)
    {
        var kvadrati = new long[n];
        var taskovi = new Task[n];
        for (int i = 0; i < n; i++)
        {
            taskovi[i] = Task.Run(() => kvadrati[i] = (long)i * i);
        }
        Task.WaitAll(taskovi);
        return kvadrati.Sum();
    }

    // 2. 12 taskova, svaki 100.000 puta poveća brojač.
    static long Brojac()
    {
        long brojac = 0;
        var taskovi = new Task[12];
        for (int t = 0; t < taskovi.Length; t++)
        {
            taskovi[t] = Task.Run(() =>
            {
                for (int k = 0; k < 100_000; k++)
                {
                    brojac++;
                }
            });
        }
        Task.WaitAll(taskovi);
        return brojac;
    }

    // 3. 12 taskova, svaki 100.000 puta poveća brojač unutar locka.
    static long Brava()
    {
        long brojac = 0;
        var taskovi = new Task[12];
        for (int t = 0; t < taskovi.Length; t++)
        {
            taskovi[t] = Task.Run(() =>
            {
                var brava = new object();
                for (int k = 0; k < 100_000; k++)
                {
                    lock (brava)
                    {
                        brojac++;
                    }
                }
            });
        }
        Task.WaitAll(taskovi);
        return brojac;
    }

    // 4. Suma prefiksa (scan) niza a; vraća zbroj svih elemenata rezultata.
    static long Prefiksi(int[] a)
    {
        var b = new long[a.Length];
        b[0] = a[0];
        Parallel.For(1, a.Length, i => { b[i] = b[i - 1] + a[i]; });
        return b.Sum();
    }

    // 5. Zbroj brojeva 1 … n na k taskova; svaki task zbroji svoj dio.
    static long Zbroj(int n, int k)
    {
        var dio = new long[k];
        var taskovi = new Task[k];
        int naTask = n / k;
        for (int t = 0; t < k; t++)
        {
            int task = t;
            taskovi[t] = Task.Run(() =>
            {
                int od = task * naTask + 1;
                int doUklj = od + naTask - 1;
                for (int x = od; x <= doUklj; x++)
                {
                    dio[task] += x;
                }
            });
        }
        Task.WaitAll(taskovi);
        return dio.Sum();
    }

    static void Provjeri(string naziv, long ocekivano, Func<long> metoda)
    {
        var dobiveno = new List<string>();
        for (int pokusaj = 0; pokusaj < 3; pokusaj++)
        {
            try
            {
                dobiveno.Add(metoda().ToString("N0"));
            }
            catch (Exception e)
            {
                Exception u = e is AggregateException a && a.InnerException != null ? a.InnerException : e;
                dobiveno.Add(u.GetType().Name);
            }
        }
        bool isto = dobiveno.All(d => d == ocekivano.ToString("N0"));
        Console.WriteLine($"{naziv}: očekivano {ocekivano:N0}, dobiveno {string.Join(" / ", dobiveno)}, isto: {(isto ? "da" : "ne")}");
    }

    static void Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        CultureInfo.CurrentCulture = CultureInfo.GetCultureInfo("hr-HR");

        int n = 1000;
        long kvadrati = 0;
        for (long i = 0; i < n; i++) kvadrati += i * i;
        Provjeri("1. Kvadrati(1000)", kvadrati, () => Kvadrati(n));
        Provjeri("2. Brojac()", 1_200_000, Brojac);
        Provjeri("3. Brava()", 1_200_000, Brava);

        var slucajni = new Random(2026);
        var a = new int[1_000_000];
        for (int i = 0; i < a.Length; i++) a[i] = slucajni.Next(0, 10);
        long prefiksi = 0, s = 0;
        foreach (int x in a) { s += x; prefiksi += s; }
        Provjeri("4. Prefiksi(10^6)", prefiksi, () => Prefiksi(a));

        Provjeri("5. Zbroj(1.000.003, 8)", 1_000_003L * 1_000_004 / 2, () => Zbroj(1_000_003, 8));
    }
}
