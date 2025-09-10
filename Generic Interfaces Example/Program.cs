using Generic_Interfaces_Example;

Collection<Author> Authors = new Collection<Author>();

Author a1 = new Author(1, "John", "Doe");
Author a2 = new Author(2, "Jane", "Smith");
Author a3 = new Author(3, "Michael", "Johnson");

Authors.Add(a1);
Authors.Add(a2);
Authors.Add(a3);

for (int i = 0; i < Authors.Count; i++)
{
    Author a = Authors.get(i);
    Console.WriteLine($"Id: {a.Id}, Name: {a.Name}, Family: {a.Family}");
}