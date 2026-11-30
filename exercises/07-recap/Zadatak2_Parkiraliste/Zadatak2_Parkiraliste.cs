// Zadatak 2: parkiralište
// Parkiralište ima 3 mjesta; 20 auta (taskova) dolazi istodobno. Auto se parkira, stoji 50 ms i ode (Stoji).
// Main pokreće dva dijela: bez kvarova, pa s kvarovima (neki auti se pokvare na parkiralištu: Stoji baci iznimku).
// Za svaki dio ispisuje koliko je auta bilo istodobno na parkiralištu i jesu li svi otišli (čeka najviše 3 s).

using System.Globalization;

static class Zadatak2_Parkiraliste
{
    const int Auta = 20;
    const int Mjesta = 3;

    static SemaphoreSlim mjesta = new(Mjesta);
    static int naParkiralistu;
    static int najvise;

    // Zadano: auto stoji na parkiralištu. Ako su kvarovi uključeni, svaki četvrti auto se pokvari (iznimka).
    static void Stoji(int auto, bool kvarovi)
    {
        int sada = Interlocked.Increment(ref naParkiralistu);
        int staro;
        while ((staro = Volatile.Read(ref najvise)) < sada && Interlocked.CompareExchange(ref najvise, sada, staro) != staro)
        {
        }
        Thread.Sleep(50);
        Interlocked.Decrement(ref naParkiralistu);
        if (kvarovi && auto % 4 == 0)
        {
            throw new InvalidOperationException($"auto {auto} se pokvario");
        }
    }

    // Semafor pušta najviše 3 auta; Release je u finally pa se mjesto oslobodi i kad se auto pokvari.
    static void Parkiraj(int auto, bool kvarovi)
    {
        mjesta.Wait();
        try
        {
            Stoji(auto, kvarovi);
        }
        finally
        {
            mjesta.Release();
        }
    }

    static void Dio(string naziv, bool kvarovi)
    {
        mjesta = new SemaphoreSlim(Mjesta);
        naParkiralistu = 0;
        najvise = 0;
        var auti = new Task[Auta];
        for (int a = 0; a < Auta; a++)
        {
            int auto = a;
            auti[a] = Task.Run(() => Parkiraj(auto, kvarovi));
        }
        try
        {
            Task.WaitAll(auti, 3000);
        }
        catch (AggregateException)
        {
        }
        int otisli = auti.Count(t => t.IsCompleted);
        // bez kvarova: najviše 3, otišlo 20 od 20; s kvarovima: najviše 3, otišlo 20 od 20 (Release u finally)
        Console.WriteLine($"{naziv}: najviše istodobno {najvise} (najviše {Mjesta}: {(najvise <= Mjesta ? "da" : "ne")}), " +
                          $"otišlo {otisli} od {Auta} (svi otišli: {(otisli == Auta ? "da" : "ne")})");
    }

    static void Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        CultureInfo.CurrentCulture = CultureInfo.GetCultureInfo("hr-HR");
        Dio("Bez kvarova", false);
        Dio("S kvarovima", true);
    }
}
