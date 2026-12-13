using CoreDomain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities
{

    public class Customer : BaseEntity<Guid> // oluşturduğumuz nuget paketınden miras alıyoruz Id türünu burdan guid olarak belirledik
    {
        public string CustomerNumber { get; set; }

        public virtual ICollection<Address> Addresses { get; set; }
        public virtual ICollection<BillingAccount> BillingAccounts { get; set; }

        public Customer()
        {
            Addresses = new HashSet<Address>();
            BillingAccounts = new HashSet<BillingAccount>();
        }
    }
    /*
     Ortak özellikleri `Customer` sınıfında toplayarak kod tekrarını önlemek, 
    sınıfları daha sade tutmak ve bireysel/kurumsal müşteri gibi farklı türleri kolayca yönetebilmek için bu şekilde ayrılmıştır.
    */

}
