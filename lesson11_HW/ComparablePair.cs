using System;

namespace lesson11_HW
{
    public class ComparablePair<T, U> :
        IComparable<ComparablePair<T, U>>
        where T : IComparable<T>
        where U : IComparable<U>
    {
        public T First { get; }
        public U Second { get; }

        public ComparablePair(T first, U second)
        {
            First = first;
            Second = second;
        }

        public int CompareTo(ComparablePair<T, U>? other)
        {
            if (other == null) return 1;

            int firstCompare = First.CompareTo(other.First);
            if (firstCompare != 0)
                return firstCompare;

            return Second.CompareTo(other.Second);
        }
    }
}