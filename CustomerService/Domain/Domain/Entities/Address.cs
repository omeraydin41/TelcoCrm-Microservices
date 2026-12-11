using CoreDomain;
using Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities
{
    public class Address : BaseEntity<Guid>//oluşturduğumuz nuget paketınden miras alıyoruz Id türünu burdan guid olarak belirledik
    {
        public Guid CustomerId { get; set; }
        public AddressType Type { get; set; }
        public short DistrictId { get; set; }
        public string Streeet { get; set; }
        public string HouseNumber { get; set; }
        public string Description { get; set; }

        public virtual Customer Customer { get; set; } //nav property erişim için virtual olarak tanımlandı. Bu sayede lazy loading özelliği kullanılabilir.
        public virtual District District { get; set; } //nav property erişim için virtual olarak tanımlandı. Bu sayede lazy loading özelliği kullanılabilir.

        public virtual ICollection<BillingAccount> BillingAccounts { get; set; }//addresin birden fazla BillingAccount değeri olabılır 

        public Address()
        {
            BillingAccounts = new List<BillingAccount>();
        }

        public Address(Guid ıd, Guid customerId, AddressType type, short districtId, string streeet, string houseNumber, string description)
        {
            Id = ıd;
            CustomerId = customerId;
            Type = type;
            DistrictId = districtId;
            Streeet = streeet;
            HouseNumber = houseNumber;
            Description = description;
        }

       
    }
}
