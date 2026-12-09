using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities
{
    public class Customer
    {
      
        public Guid Id { get; set; }
        public string CustomerNumber { get; set; }
        public DateTime CreatedTime { get; set; }
        public DateTime? UpdatedTime { get; set; }//? null geçilebılır alan denir
        public DateTime? DeletedTime { get; set; }

        public virtual ICollection<BillingAccount> BillingAccounts { get; set; }
        public Customer()
        {
            BillingAccounts=new HashSet<BillingAccount>();
        }


    }
    /*
     Ortak özellikleri `Customer` sınıfında toplayarak kod tekrarını önlemek, 
    sınıfları daha sade tutmak ve bireysel/kurumsal müşteri gibi farklı türleri kolayca yönetebilmek için bu şekilde ayrılmıştır.
    */

}
