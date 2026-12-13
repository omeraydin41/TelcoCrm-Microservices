using CorePersistence.Contexts;
using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace Persistence.Contexts
{
    public class CustomerDbContext:EfDbContextBase
    {
        public CustomerDbContext(DbContextOptions<CustomerDbContext> options):base(options)
        {
            
        }
        public DbSet<Customer> Customers { get; set; }//veritabanına yansıyacak  tabloarı temsıl eden class ve isimleri 
        public DbSet<IndividualCustomer> IndividualCustomers { get; set; }
        public DbSet<Address> Addresses { get; set; }
        public DbSet<City> Cities { get; set; }
        public DbSet<District> Districts { get; set; }
        public DbSet<ContactMedium> ContactMediums { get; set; }
        public DbSet<BillingAccount> billingAccounts { get; set; }
        
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
        }
        /*OnModelCreating, Entity Framework Core'da veritabanı tabloları ve ilişkilerinin kurallarını tanımladığınız yerdir.
        modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly()) ise bu projenin içindeki tüm IEntityTypeConfiguration<T> 
        konfigürasyon sınıflarını tek tek çağırmadan otomatik bulup modele uygular.
        Böylece DbContext kalabalıklaşmaz; her entity'nin kuralını ayrı dosyada tutup otomatik kaydetmiş olursunuz.
        
         seed data için lazım olabılır 
        otomatık uygulamalarda lazım olabaılı */
    }
}
