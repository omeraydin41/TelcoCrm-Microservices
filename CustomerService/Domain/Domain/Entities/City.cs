namespace Domain.Entities
{
    public class City
    {
       

        public short Id { get; set; }
        public string Name { get; set; }
        public ICollection<District> Districts { get; set; } //İLÇELER nav property erişim için virtual olarak tanımlandı. Bu sayede lazy loading özelliği kullanılabilir.

        public City()
        {
            Districts = new HashSet<District>();
        }

        public City(short ıd, string name, ICollection<District> districts) : this()//ilk çalışan bu olmayacak 
        {
            Id = ıd;
            Name = name;
            Districts = districts;
        }
    }
}
