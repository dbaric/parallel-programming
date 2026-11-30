// Domaća zadaća 1, zadatak P5: svojstva niza (suma prefiksa, biblioteka LIB).
// Pokretanje (iz mape zadatka): dotnet run -c Release
// Sve provjere radi biblioteka LIB (Reduce nad nizom duljine potencije broja 2); nadopuna je uvijek neutralni element operacije.
// Slijedna verzija za provjeru: jedna petlja.

using System.Diagnostics;
using System.Globalization;
using LIB;

record Svojstva(bool Sortiran, bool PostojiAiI, bool ParanBrojNegativnih, int Negativnih, int SortiraniPocetak);

static class Zadatak_P5_SvojstvaNiza
{
    // Nadopuni niz do potencije broja 2 neutralnim elementom. Uvijek novi niz (biblioteka mijenja niz na mjestu); prazan niz postaje [neutralni].
    static T[] Nadopuni<T>(T[] niz, T neutralni)
    {
        var r = new T[Helper<T>.GetIdealSize(niz.Length)];
        Array.Fill(r, neutralni);
        Array.Copy(niz, r, niz.Length);
        return r;
    }

    static T Reduciraj<T>(T[] niz, T neutralni, Func<T, T, T> op) => new SumPrefixIdeal<T>(Nadopuni(niz, neutralni)).Reduce(op);

    // b[i] = (a[i] <= a[i + 1]), i = 0 … n − 2
    static bool[] Poredak(int[] a)
    {
        var b = new bool[Math.Max(0, a.Length - 1)];
        for (int i = 0; i < b.Length; i++)
        {
            b[i] = a[i] <= a[i + 1];
        }
        return b;
    }

    static Svojstva Paralelno(int[] a)
    {
        int n = a.Length;
        // Tri provjere istodobno, svaka u svom tasku i svaka bibliotekom.
        var sortiran = Task.Run(() => Reduciraj(Poredak(a), true, (x, y) => x && y));                                    // AND, nadopuna true
        var postoji = Task.Run(() => Reduciraj(Enumerable.Range(0, n).Select(i => a[i] == i).ToArray(), false, (x, y) => x || y));   // OR, nadopuna false
        var negativni = Task.Run(() =>
        {
            var neg = a.Select(x => x < 0).ToArray();
            bool neparan = Reduciraj(neg, false, (x, y) => x ^ y);                                                       // XOR, nadopuna false
            int broj = Reduciraj(neg.Select(x => x ? 1 : 0).ToArray(), 0, (x, y) => x + y);                              // samo za ispis broja
            return (paran: !neparan, broj);
        });
        // Najdulji sortirani početak: indeks prvog i s a[i] > a[i + 1] je minimum po tim i; nadopuna int.MaxValue (neutralni za min).
        var b = Poredak(a);
        var pocetak = Task.Run(() =>
        {
            var prvi = Reduciraj(Enumerable.Range(0, b.Length).Select(i => b[i] ? int.MaxValue : i).ToArray(), int.MaxValue, Math.Min);
            return Math.Min(prvi, n - 1) + 1;
        });
        Task.WaitAll(sortiran, postoji, negativni, pocetak);
        return new Svojstva(sortiran.Result, postoji.Result, negativni.Result.paran, negativni.Result.broj, pocetak.Result);
    }

    static Svojstva Slijedno(int[] a)
    {
        int neg = 0, pocetak = a.Length;
        bool sortiran = true, postoji = false;
        for (int i = 0; i < a.Length; i++)
        {
            postoji |= a[i] == i;
            neg += a[i] < 0 ? 1 : 0;
            if (i + 1 < a.Length && a[i] > a[i + 1] && sortiran)
            {
                sortiran = false;
                pocetak = i + 1;
            }
        }
        return new Svojstva(sortiran, postoji, neg % 2 == 0, neg, pocetak);
    }

    static string Da(bool b) => b ? "da" : "ne";

    // Ispis uz primjere; svjedoci (indeksi, prvi prekid) traže se slijedno samo za ispis.
    static void Ispisi(int[] a, Svojstva s)
    {
        int n = a.Length;
        if (n <= 12)
        {
            Console.WriteLine($"  niz: {string.Join(" ", a)}");
        }
        else
        {
            Console.WriteLine($"  prvih 5 brojeva: {string.Join(" ", a.Take(5))}");
        }
        int prekid = Enumerable.Range(0, n - 1).FirstOrDefault(i => a[i] > a[i + 1], -1);
        Console.WriteLine($"  sortiran: {Da(s.Sortiran)}" + (prekid >= 0 ? $" (a[{prekid}] = {a[prekid]} > a[{prekid + 1}] = {a[prekid + 1]})" : ""));
        var indeksi = Enumerable.Range(0, n).Where(i => a[i] == i).ToList();
        Console.WriteLine($"  postoji a[i] = i: {Da(s.PostojiAiI)}" + (indeksi.Count > 0 ? $" (i = {string.Join(", ", indeksi.Take(5))}{(indeksi.Count > 5 ? $", … ukupno {indeksi.Count:N0}" : "")})" : ""));
        Console.WriteLine($"  paran broj negativnih: {Da(s.ParanBrojNegativnih)} (negativnih: {s.Negativnih:N0})");
        Console.WriteLine($"  najdulji sortirani početak: {s.SortiraniPocetak:N0}" + (n <= 12 || s.SortiraniPocetak <= 5 ? $" ({string.Join(" ", a.Take(s.SortiraniPocetak))})" : ""));
    }

    static void Primjer(int[] a)
    {
        var p = Paralelno(a);
        Ispisi(a, p);
        Console.WriteLine($"  isto: {Da(p == Slijedno(a))}");
    }

    static double Najkrace(Action f)
    {
        double najbolje = double.MaxValue;
        for (int i = 0; i < 3; i++)
        {
            var sat = Stopwatch.StartNew();
            f();
            najbolje = Math.Min(najbolje, sat.Elapsed.TotalMilliseconds);
        }
        return najbolje;
    }

    static int[] Slucajni(int n)
    {
        var rnd = new Random(2026);
        var a = new int[n];
        for (int i = 0; i < n; i++) a[i] = rnd.Next(-n, n + 1);
        return a;
    }

    static void Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        CultureInfo.CurrentCulture = CultureInfo.GetCultureInfo("hr-HR");
        int jezgri = Environment.ProcessorCount;
        Console.WriteLine($"Logičkih jezgri: {jezgri}");

        Console.WriteLine("\nPrimjeri");
        foreach (var a in new[] { new[] { 0, 2, 2, 5, 4, -1 }, new[] { 1, 3, 5, 7, 9 }, new[] { -3, -1, 2, 3, 0 }, Slucajni(1000) })
        {
            Primjer(a);
        }

        Console.WriteLine("\nSvaki n od 1 do 300 (i nizovi uzastopnih duljina, slučajni, sortirani): provjera protiv slijedne verzije");
        bool sve = true;
        for (int n = 1; n <= 300; n++)
        {
            var slucajan = Slucajni(n);
            var sortiran = Enumerable.Range(0, n).Select(i => 2 * i + 1).ToArray();
            foreach (var a in new[] { slucajan, sortiran })
            {
                sve &= Paralelno(a) == Slijedno(a);
            }
        }
        Console.WriteLine($"  isto: {Da(sve)}");

        Console.WriteLine("\nZamka: nadopuna niza b vrijednošću false (a = 1 3 5 7 9 11, b ima 5 elemenata, nadopuna do 8)");
        var uzlazni = new[] { 1, 3, 5, 7, 9, 11 };
        var b = Poredak(uzlazni);
        Console.WriteLine($"  AND, nadopuna false: sortiran {Da(Reduciraj(b, false, (x, y) => x && y))}   // kriva: sortirani niz proglašen nesortiranim");   // ne
        Console.WriteLine($"  AND, nadopuna true:  sortiran {Da(Reduciraj(b, true, (x, y) => x && y))}   // ispravno: true je neutralni element za AND");   // da
        Console.WriteLine($"  OR,  nadopuna true:  postoji a[i] = i: {Da(Reduciraj(Enumerable.Range(0, 6).Select(i => uzlazni[i] == i).ToArray(), true, (x, y) => x || y))}   // kriva: OR traži false");   // da
        Console.WriteLine($"  XOR, nadopuna true:  paran broj negativnih: {Da(!Reduciraj(new bool[6], true, (x, y) => x ^ y))}   // kriva: XOR traži false (nema negativnih, treba da)");   // ne

        Console.WriteLine($"\nMjerenja (Release, najkraće od 3), N = {jezgri} (broj taskova određuje biblioteka)");
        Console.WriteLine("  niz                          n          slijedno ms   LIB ms        S       E");
        foreach (int n in new[] { 1000, 1 << 20, 1_000_000 })
        {
            var nizovi = new (string naziv, int[] a)[]
            {
                ("2i + 1", Enumerable.Range(0, n).Select(i => 2 * i + 1).ToArray()),
                ("2i + 1, zadnja dva zamijenjena", Enumerable.Range(0, n).Select(i => 2 * i + 1).ToArray()),
                ("slučajni", Slucajni(n)),
            };
            (nizovi[1].a[n - 1], nizovi[1].a[n - 2]) = (nizovi[1].a[n - 2], nizovi[1].a[n - 1]);
            foreach (var (naziv, a) in nizovi)
            {
                bool isto = Paralelno(a) == Slijedno(a);
                double t1 = Najkrace(() => Slijedno(a)), tn = Najkrace(() => Paralelno(a));
                double s = t1 / tn;
                Console.WriteLine($"  {naziv,-30} {n,9:N0}  {t1,11:F3}  {tn,10:F1}  {s,8:F4}  {s / jezgri,7:F5}   isto: {Da(isto)}");
            }
        }

        Console.WriteLine("\nSuma prefiksa: LIB Scan i slijedna (long), najkraće od 3");
        Console.WriteLine("  n           slijedno ms   LIB ms        S        E");
        foreach (int n in new[] { 1 << 12, 1 << 16, 1 << 20 })
        {
            var rnd = new Random(2026);
            var a = new long[n];
            for (int i = 0; i < n; i++) a[i] = rnd.Next(-n, n + 1);
            long[] slijedno = null!, lib = null!;
            double t1 = Najkrace(() =>
            {
                slijedno = new long[n];
                long s = 0;
                for (int i = 0; i < n; i++) { s += a[i]; slijedno[i] = s; }
            });
            double tn = Najkrace(() => lib = new SumPrefixIdeal<long>((long[])a.Clone()).Scan((x, y) => x + y, 0));
            Console.WriteLine($"  {n,9:N0}  {t1,11:F3}  {tn,10:F1}  {t1 / tn,8:F5}  {t1 / tn / jezgri,8:F6}   isto: {Da(slijedno.SequenceEqual(lib))}");
        }
    }
}
