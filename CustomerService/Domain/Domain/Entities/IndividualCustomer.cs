namespace Domain.Entities
{
    public class IndividualCustomer : Customer //bşreysel kullanıcılar için ayrı bir sınıf oluşturduk. Customer sınıfından miras alır.

    {
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string NationalIdentity { get; set; }
        public DateTime BirthDate { get; set; }

        public IndividualCustomer()
        {

        }

        public IndividualCustomer(Guid id, string firstName, string lastName, string nationalIdentity, DateTime birthDate) : this()//bşreysel kullanıcılar için ayrı bir sınıf oluşturduk. Customer sınıfından miras alır.
        {
            Id = id;
            FirstName = firstName;
            LastName = lastName;
            NationalIdentity = nationalIdentity;
            BirthDate = birthDate;
        }
    }
    /*
     Ortak özellikleri `Customer` sınıfında toplayarak kod tekrarını önlemek, 
    sınıfları daha sade tutmak ve bireysel/kurumsal müşteri gibi farklı türleri kolayca yönetebilmek için bu şekilde ayrılmıştır.
    */

}
