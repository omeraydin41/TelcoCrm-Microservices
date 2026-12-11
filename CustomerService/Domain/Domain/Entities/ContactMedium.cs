using CoreDomain;
using Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities
{
    public class ContactMedium : BaseEntity<Guid>//oluşturduğumuz nuget paketınden miras alıyoruz Id türünu burdan guid olarak belirledik
    {
        public Guid CustomerId { get; set; }
        public ContactMediumType MyProperty { get; set; }
        public string Value { get; set; }
        public bool IsPrimary { get; set; }
        public virtual Customer Customer { get; set; } //nav property erişim için virtual olarak tanımlandı. Bu sayede lazy loading özelliği kullanılabilir.

        public ContactMedium()
        {
        }
        public ContactMedium(Guid ıd, Guid customerId, ContactMediumType myProperty, string value, bool ısPrimary, Customer customer)
        {
            Id = ıd;
            CustomerId = customerId;
            MyProperty = myProperty;
            Value = value;
            IsPrimary = ısPrimary;
            Customer = customer;
        }

       
        //Lazy loading, bir nesnenin ilişkili verilerini yalnızca ihtiyaç duyulduğunda yüklemeye olanak tanır.
        //Bu, performansı artırabilir ve gereksiz veri yüklemelerini önleyebilir.
        //virtual: C# dilinde bir metot, özellik veya özelliğin türetilmiş sınıflarda override anahtar kelimesi kullanılarak yeniden tanımlanabilmesine olanak sağlayan anahtar kelimedir.



    }
}
