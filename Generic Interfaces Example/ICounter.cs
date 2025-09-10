namespace Generic_Interfaces_Example
{
    public interface ICounter<T>
    {
        int Count { get;}

        T get(int index);
    }

    public interface ICollections<T> : ICounter<T>
    {
        void Add(T item);
    }

    public class Collection<T> : ICollections<T>
    {

        private int counter;
        private T[] store;

        public Collection()
        {
            counter = 0;
            store = new T[10];
        }

        public int Count { get { return counter; } }

        public void Add(T item)
        {
            store[counter] = item;
            counter++;
        }

        public T get(int index)
        {
            return store[index];
        }
    }

    public class Author
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Family { get; set; }

        public Author(int id, string name, string family)
        {
            Id = id;
            Name = name;
            Family = family;
        }
    }
}
