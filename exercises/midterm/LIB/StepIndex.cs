namespace LIB
{
    public class StepIndex
    {
        protected int i;
        protected int j;

        public StepIndex(int i, int j)
        {
            this.i = i;
            this.j = j;
        }

        public int I
        {
            get
            {
                return this.i;
            }
        }

        public int J
        {
            get
            {
                return this.j;
            }
        }
    }
}
