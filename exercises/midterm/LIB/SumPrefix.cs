//#define TEST

// Biblioteka sa SumPrefix algoritmom koju studenti dobivaju uz zadatke (mapa »Zadatak-2« u tekstovima zadataka).
// Izvor: LIB iz arhive kolegija (RijeseniZadaci), prenesen na .NET 10. Ispravci su označeni s »Ispravak«.
// Broj procesora nije ograničen: svaki korak stvara po jedan task za svaki par elemenata (model PRAM).
// Reduce, DownSweep i Prescan mijenjaju niz predan konstruktoru (rade na mjestu).

using System.Numerics;
using System.Text;

namespace LIB
{
    public class SumPrefixIdeal<T>
    {
        protected T[] a;
        protected T sum = default!;

        public SumPrefixIdeal(T[] a)
        {
            this.a = a;
            if (!this.IsIdeal)
            {
                throw new ArgumentException("Duljina niza nije potencija broja 2");
            }
        }

        public T[] A
        {
            get
            {
                return this.a;
            }
        }

        public T Sum
        {
            get
            {
                return this.sum;
            }
        }

        // Ispravak: izvorno se uspoređivao Math.Log(n, 2) s cijelim brojem, a Math.Log(2^29, 2) = 29,000000000000004,
        // pa niz duljine 2^29 nije bio prepoznat. Potencija broja 2 ima točno jedan bit 1.
        public bool IsIdeal
        {
            get
            {
                return this.a.Length > 0 && (this.a.Length & (this.a.Length - 1)) == 0;
            }
        }

        public int Logn
        {
            get
            {
                return BitOperations.Log2((uint)this.a.Length);
            }
        }

        public T Reduce(Func<T, T, T> operation)
        {
            for (int d = 0; d < this.Logn; d++)
            {
                List<Task> tasks = new List<Task>();
                int q = (int)Math.Pow(2, d + 1);
                for (int i = q - 1; i < a.Length; i += q)
                {
                    int j = i - q / 2;
                    StepIndex si = new StepIndex(i, j);
                    // VAŽNO: Broj procesora nije ograničen!!
                    Task t = Task.Factory.StartNew
                    (
                        (object? s) =>
                        {
                            StepIndex step = (StepIndex)s!;
                            this.a[step.I] = operation(this.a[step.J], this.a[step.I]);
#if (TEST)
                            Console.WriteLine("{0} + {1} => {2}", step.I, step.J, this.ToString());
#endif
                        }, si
                    );
                    tasks.Add(t);
                }
                Task.WaitAll(tasks.ToArray());
#if (TEST)
                Console.WriteLine("-----------------------------");
#endif
            }
            this.sum = this.a[a.Length - 1];
            return this.sum;
        }

        public void DownSweep(Func<T, T, T> operation, T neutral)
        {
            this.a[this.a.Length - 1] = neutral;

            for (int e = this.Logn - 1; e >= 0; e--)
            {
                List<Task> tasks = new List<Task>();
                int q = (int)Math.Pow(2, e + 1);
                for (int i = q - 1; i < this.a.Length; i += q)
                {
                    int j = i - q / 2;
                    StepIndex si = new StepIndex(i, j);

                    Task t = Task.Factory.StartNew
                    (
                        (object? s) =>
                        {
                            StepIndex step = (StepIndex)s!;
                            T tmp = this.a[step.J];
                            this.a[step.J] = this.a[step.I];
                            // Ispravak: izvorno operation(tmp, this.a[step.I]). Desni dobiva »sve lijevo od lijevog
                            // podstabla« pa tek onda zbroj lijevog podstabla; za zbrajanje je svejedno, ali za
                            // operaciju koja nije komutativna (npr. spajanje nizova) izvorni redoslijed je pogrešan.
                            this.a[step.I] = operation(this.a[step.I], tmp);
#if (TEST)
                            Console.WriteLine("{0} + {1} => {2}", step.J, step.I, this.ToString());
#endif
                        }, si
                    );
                    tasks.Add(t);
                }
                Task.WaitAll(tasks.ToArray());
#if (TEST)
                Console.WriteLine("------------------------------------------");
#endif
            }
        }

        public T Prescan(Func<T, T, T> operation, T neutral)
        {
            this.Reduce(operation);
            this.DownSweep(operation, neutral);

            return this.sum;
        }

        public T[] Scan(Func<T, T, T> operation, T neutral)
        {
            Prescan(operation, neutral);

            T[] ret = new T[a.Length];
            for (int i = 1; i < ret.Length; i++)
            {
                ret[i - 1] = a[i];
            }
            ret[a.Length - 1] = sum;
            return ret;
        }

        // Ispravak: izvorno je za niz kraći od 4 elementa bacao IndexOutOfRangeException.
        public override string ToString()
        {
            StringBuilder sb = new StringBuilder();

            for (int i = 0; i < 4 && i < a.Length; i++)
            {
                sb.AppendFormat("{0} ", this.a[i]);
            }

            if (sb.ToString().EndsWith(" "))
                sb.Length--;

            if (a.Length > 8)
            {
                sb.Append(" ...");
            }

            int index = sb.ToString().Length;
            for (int i = a.Length - 1; i >= 4 && i > a.Length - 5; i--)
            {
                sb.Insert(index, this.a[i]);
                sb.Insert(index, " ");
            }

            return sb.ToString();
        }
    }
}
