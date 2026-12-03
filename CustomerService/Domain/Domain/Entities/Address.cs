using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities
{
    public class Address
    {
        public Guid Id { get; set; }
        public Guid CustomerId { get; set; }
        public AddressType Type { get; set; }
        public string City { get; set; }
        public string District { get; set; }//ilçeler
        public string Streeet { get; set; }
        public string HouseNumber { get; set; }
        public string Description { get; set; }
    }
    public class City
    {
       

        public short Id { get; set; }
        public string Name { get; set; }
        public ICollection<District> Districts { get; set; } //İLÇELER nav property erişim için virtual olarak tanımlandı. Bu sayede lazy loading özelliği kullanılabilir.

        public City()
        {
            Districts = new HashSet<District>();
        }

        public City(short ıd, string name, ICollection<District> districts)
        {
            Id = ıd;
            Name = name;
            Districts = districts;
        }
    }
    public class District
    {
        public short Id { get; set; }
        public string Name { get; set; }
        public short CityId { get; set; }
        public virtual City City { get; set; } //nav property erişim için virtual olarak tanımlandı. Bu sayede lazy loading özelliği kullanılabilir.    

        public District(short ıd, string name, short cityId, City city)
        {
            Id = ıd;
            Name = name;
            CityId = cityId;
            City = city;
        }
    }
}
