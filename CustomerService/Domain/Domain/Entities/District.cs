namespace Domain.Entities
{
    public class District
    {
        public short Id { get; set; }
        public string Name { get; set; }
        public short CityId { get; set; }
        public virtual City City { get; set; } //nav property erişim için virtual olarak tanımlandı. Bu sayede lazy loading özelliği kullanılabilir.    

        public virtual ICollection<Address> Addresses { get; set; } //ADRESLER nav property erişim için virtual olarak tanımlandı. Bu sayede lazy loading özelliği kullanılabilir.
        public District(short ıd, string name, short cityId, City city)
        {
            Id = ıd;
            Name = name;
            CityId = cityId;
        }

        public District()
        {
            Addresses = new HashSet<Address>();
        }
    }
}
