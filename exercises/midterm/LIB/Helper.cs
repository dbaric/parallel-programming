namespace LIB
{
    public class Helper<T>
    {
        public static string WriteArray(T[] input)
        {
            string result = "";

            foreach (T el in input)
            {
                result = result + el + " ";
            }

            return result;
        }

        // Vremenska složenost O(1)
        public static T[] Copy(T[] input)
        {
            T[] result = new T[input.Length];
            // Recimo da je na raspolaganju input.Length procesora
            List<Task> list = new List<Task>();
            for (int i = 0; i < input.Length; i++)
            {
                Task t = Task.Factory.StartNew((obj) =>
                {
                    int I = (int)obj!;
                    result[I] = input[I];
                }, i);
                list.Add(t);
            }

            Task.WaitAll(list.ToArray());
            return result;
        }

        public static int GetIdealSize(int n)
        {
            int q = 1;
            while (q < n)
            {
                q *= 2;
            }
            return q;
        }
    }
}
