using LB1_MTP;

class Program
{
    static void Main()
    {
        var repo = new ClientRepository();
        

        var client1 = new Client { Id = 1, FirstName = "Іван", LastName = "Петров" };
        var client2 = new Client { Id = 2, FirstName = "Олена", LastName = "Сидоренко" };

        repo.Add(client1);
        repo.Add(client2);

        repo.PrintAll();

        Console.WriteLine("Введіть ID клієнта для пошуку:");
        var idClient = int.Parse(Console.ReadLine());
        var found = repo.GetById(idClient);
        Console.WriteLine($"Знайдено клієнта: {found.FirstName} {found.LastName}");
        Console.WriteLine("Введіть ID клієнта для видалення з бази:");
        var removeClient = int.Parse(Console.ReadLine());
        repo.Remove(removeClient);
        repo.PrintAll();
    }
}