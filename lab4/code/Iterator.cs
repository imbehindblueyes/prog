using System;

namespace Lab4
{
    public interface Iterator
    {
        bool hasNext();
        int next();
    }

    public class ArrayIterator : Iterator
    {
        private int[] items;
        private int position;

        public ArrayIterator(int[] items)
        {
            this.items = items;
            position = 0;
        }

        public bool hasNext()
        {
            return position < items.Length;
        }

        public int next()
        {
            if (!hasNext())
            {
                throw new InvalidOperationException("Элементы закончились.");
            }

            int item = items[position];
            position++;

            return item;
        }
    }
}