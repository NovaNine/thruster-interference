namespace NovaThrusterInterference
{
    public static class Utils
    {
        // Counts the number of set bits in a 32-bit integer using Kernighan's method.
        public static int CountBits(int v)
        {
            int c = 0;
            while (v != 0)
            {
                v &= v - 1;
                c++;
            }
            return c;
        }
    }
}

