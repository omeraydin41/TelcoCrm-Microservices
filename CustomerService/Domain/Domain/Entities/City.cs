using CoreDomain;

namespace Domain.Entities
{
    public class City : BaseEntity<short>//oluşturduğumuz nuget paketınden miras alıyoruz Id türünu burdan guid olarak belirledik
    {
        public string Name { get; set; }
        public ICollection<District> Districts { get; set; } //İLÇELER nav property erişim için virtual olarak tanımlandı. Bu sayede lazy loading özelliği kullanılabilir.

        public City()
        {
            Districts = new HashSet<District>();
        }

        public City(short ıd, string name) : this()//ilk çalışan bu olmayacak 
        {
            Id = ıd;
            Name = name;
        }
    }
}
