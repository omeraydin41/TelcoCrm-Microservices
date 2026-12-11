using CoreDomain;
using Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities
{
    public class BillingAccount : BaseEntity<Guid>//oluşturduğumuz nuget paketınden miras alıyoruz Id türünu burdan guid olarak belirledik
    {
        public Guid CustomerId { get; set; }
        public Guid BillingAddressId { get; set; }
        public string Number { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public BillingAccountType BillingAccountType { get; set; }
        public BillingAccountStatus BillingAccountStatus { get; set; }

        public virtual Customer Customer { get; set; }//VİRTUAL : alt classlatda override edilebilir. gerktiği yere öre ezilip yenıden tanımlanabilir.
        public virtual Address BillingAddress { get; set; }

        public BillingAccount()
        {
        }

        public BillingAccount(Guid ıd, Guid customerId, Guid billingAddressId, string number, string name, string description, 
            BillingAccountType billingAccountType, BillingAccountStatus billingAccountStatus)
        {
            Id = ıd;
            CustomerId = customerId;
            BillingAddressId = billingAddressId;
            Number = number;
            Name = name;
            Description = description;
            BillingAccountType = billingAccountType;
            BillingAccountStatus = billingAccountStatus;
        }
    }
}
