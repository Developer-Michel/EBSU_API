namespace EBSU_PRINT_API.Models
{
    public class Pair<T>
    {
        public T item1;
        public T item2;
        public Pair(T item1, T item2)
        {
            this.item1 = item1;
            this.item2 = item2;
        }
    }
}