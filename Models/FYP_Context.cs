using Microsoft.EntityFrameworkCore;

namespace FYP__MehfilBook_.Models
{
    public class FYP_Context:DbContext
    {
        private readonly IConfiguration _configuration;

        public FYP_Context(IConfiguration configuration)
        {
            _configuration = configuration;
        }
        public DbSet<Users> Users { get; set; }
        public DbSet<Roles> Roles { get; set; }
        public DbSet<Banquet> banquets { get; set; }
        public DbSet<BanquetImages> banquetImages { get; set; }
        public DbSet<Package> packages { get; set; }
        public DbSet<Foods> foods { get; set; }
        public DbSet<Invoices> invoices { get; set; }
        public DbSet<Quotations> quotations { get; set; }
        public DbSet<SaleOrders> saleOrders { get; set; }
        public DbSet<DiscountCoupons> discountCoupons { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            var connection_data = _configuration.GetConnectionString("connection_string");
            Console.WriteLine("Connection string: " + connection_data);
            optionsBuilder.UseSqlServer(connection_data);
        }
    }
}
