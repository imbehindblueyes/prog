namespace Lab4
{
    public interface SortingStrategy
    {
        void sort(int[] array);
    }

    public class BubbleSortStrategy : SortingStrategy
    {
        public void sort(int[] array)
        {
            for (int i = 0; i < array.Length - 1; i++)
            {
                for (int j = 0; j < array.Length - 1 - i; j++)
                {
                    if (array[j] > array[j + 1])
                    {
                        int t = array[j];
                        array[j] = array[j + 1];
                        array[j + 1] = t;
                    }
                }
            }
        }
    }

    public class SelectionSortStrategy : SortingStrategy
    {
        public void sort(int[] array)
        {
            for (int i = 0; i < array.Length - 1; i++)
            {
                int k = i;

                for (int j = i + 1; j < array.Length; j++)
                {
                    if (array[j] < array[k])
                    {
                        k = j;
                    }
                }

                int t = array[i];
                array[i] = array[k];
                array[k] = t;
            }
        }
    }

    public class Sorter
    {
        private SortingStrategy strategy;

        public Sorter(SortingStrategy strategy)
        {
            this.strategy = strategy;
        }

        public void setStrategy(SortingStrategy strategy)
        {
            this.strategy = strategy;
        }

        public void sortArray(int[] array)
        {
            strategy.sort(array);
        }
    }
}