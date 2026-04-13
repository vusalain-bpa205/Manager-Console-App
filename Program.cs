namespace ConsoleApp23
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Manager<Product> m = new Manager<Product>();

            m.Add(new Product { Id = 1, Name = "kitab", Price = 15 });
            m.Add(new Product { Id = 2, Name = "qelem", Price = 2 });
            m.Add(new Product { Id = 3, Name = "defter", Price = 5 });
            m.Add(new Product { Id = 1, Name = "test", Price = 1 });

            Console.WriteLine("siyahi:");
            var list = m.GetAll();

            for (int i = 0; i < list.Count; i++)
            {
                Console.WriteLine(list[i].Id + " " + list[i].Name + " " + list[i].Price);
            }

            Console.WriteLine("-----");

            var a = m.GetById(2);
            if (a != null)
            {
                Console.WriteLine("tapildi: " + a.Name);
            }

            m.Update(new Product { Id = 3, Name = "defter boyuk", Price = 7 });

            m.Remove(1);

            Console.WriteLine("son siyahi:");
            var list2 = m.GetAll();

            for (int i = 0; i < list2.Count; i++)
            {
                Console.WriteLine(list2[i].Id + " " + list2[i].Name + " " + list2[i].Price);
            }
        }
    }
}
