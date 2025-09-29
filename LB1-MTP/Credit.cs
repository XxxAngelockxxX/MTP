using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LB1_MTP
{
    public class Credit
    {
        public int Id { get; set; }
        public decimal Amount { get; set; }
        public DateTime Date { get; set; }

        // Зв'язок багато-до-багатьох
        public List<Client> Clients { get; set; } = new List<Client>();
    }
}
