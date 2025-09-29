using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LB1_MTP
{
    internal class ClientRepository
    {
        private List<Client> clients = new List<Client>();

        // Додавання нового клієнта
        public void Add(Client client)
        {
            clients.Add(client);
        }

        // Видалення клієнта
        public bool Remove(int clientId)
        {
            var client = clients.FirstOrDefault(c => c.Id == clientId);
            if (client != null)
            {
                clients.Remove(client);
                return true;
            }
            return false;
        }

        // Пошук клієнта
        public Client GetById(int clientId)
        {
            return clients.FirstOrDefault(c => c.Id == clientId);
        }

        public List<Client> GetByLastName(string lastName)
        {
            return clients.Where(c => c.LastName.Equals(lastName, StringComparison.OrdinalIgnoreCase)).ToList();
        }

        // Вивід списку всіх клієнтів
        public void PrintAll()
        {
            foreach (var client in clients)
            {
                Console.WriteLine($"ID: {client.Id}, Name: {client.FirstName} {client.LastName}");
            }
        }
    }
}
