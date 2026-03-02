namespace lesson11_HW
{
    public class Pair<S, T>
    {
        public S First { get; }
        public T Second { get; }

        public Pair(S first, T second)
        {
            First = first;
            Second = second;
        }
    }
}