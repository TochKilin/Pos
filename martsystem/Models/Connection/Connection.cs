using Microsoft.EntityFrameworkCore;
using martsystem.Models;

namespace martsystem.Data
{
    public class Connection : DbContext
    {
        public Connection(DbContextOptions<Connection> options) : base(options) { }
        public DbSet<CategoryModel> ProductTemplates { get; set; }
        public DbSet<ProductModel> products { get; set; }
        public DbSet<CustomerModel> Customers { get; set; }
        public DbSet<PointModel> Points { get; set; }
        public DbSet<Promotion> Promotions { get; set; }
        public DbSet<PromotionProduct> PromotionProducts { get; set; }
        public DbSet<StockinModel> stock_in { get; set; }
         public DbSet<StockoutModel> stock_out { get; set; }
        public DbSet<SupplierModel> suppliers { get; set; }
        public DbSet<SpentModel> expenses { get; set; }
        public DbSet<UserModel> users { get; set; }
        public DbSet<PrintModel> printer_settings { get; set; }
        public DbSet<SettingModel> Settings { get; set; }
        public DbSet<BusinesModel> businesses { get; set; }
        public DbSet<Invoice> Invoices { get; set; }
        public DbSet<InvoiceDetail> InvoiceDetails { get; set; }
        public DbSet<RecipeModel> Recipes { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<CategoryModel>(entity =>
            {
                entity.ToTable("ProductTemplates");
                entity.HasKey(e => e.Id);
                entity.Property(e => e.TemplateName).HasColumnType("varchar(255)").IsRequired();
                entity.Property(e => e.TypeProduct).HasColumnType("varchar(255)").IsRequired(false);
                entity.Property(e => e.CustomAttribute).HasColumnType("varchar(255)").IsRequired(false);
                entity.Property(e => e.Image).HasColumnType("varchar(255)").IsRequired(false);
                entity.Property(e => e.CreatedAt).HasColumnType("datetime");
                entity.Property(e => e.UpdatedAt).HasColumnType("datetime");
            });

            modelBuilder.Entity<ProductModel>(entity =>
            {
                entity.ToTable("products");
                entity.HasKey(e => e.Id);
                entity.Property(e => e.product_name)
                      .HasColumnType("varchar(255)")
                      .IsRequired();
                entity.Property(e => e.price)
                      .HasColumnType("decimal(10,2)")
                      .IsRequired();
                entity.Property(e => e.stock_quantity)
                      .HasDefaultValue(0);
                entity.Property(e => e.barcode)
                      .HasColumnType("varchar(100)");
                entity.Property(e => e.unit)
                      .HasColumnType("varchar(50)")
                      .HasDefaultValue("Piece");
                entity.Property(e => e.description)
                      .HasColumnType("text");
                entity.Property(e => e.product_image)
                      .HasColumnType("varchar(255)");
                entity.Property(e => e.status)
                      .HasDefaultValue(1);
                entity.Property(e => e.created_at)
                      .HasColumnType("datetime");
            entity.HasOne<CategoryModel>() 
            .WithMany()
            .HasForeignKey(p => p.category_id) 
            .OnDelete(DeleteBehavior.Restrict);
            });
            modelBuilder.Entity<Promotion>(entity =>
            {
            entity.ToTable("Promotions");
            entity.HasKey(p => p.Id);
            entity.Property(p => p.Name).HasColumnName("name");
            entity.Property(p => p.Type).HasColumnName("type");
            entity.Property(p => p.Value).HasColumnName("value");
            entity.Property(p => p.Start_Date).HasColumnName("start_date");
            entity.Property(p => p.End_Date).HasColumnName("end_date");
            entity.Property(p => p.Min_Order).HasColumnName("min_order");
            entity.Property(p => p.Status).HasColumnName("status");
            entity.Property(p => p.Created_At).HasColumnName("created_at");
            });

            modelBuilder.Entity<StockinModel>(entity =>
            {
            entity.ToTable("stock_in");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.product_id).IsRequired();
            entity.Property(e => e.quantity).IsRequired();
            entity.Property(e => e.created_at);
            });

            modelBuilder.Entity<StockoutModel>(entity =>
            {
            entity.ToTable("stock_out");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.product_id).IsRequired();
            entity.Property(e => e.quantity).IsRequired();
            entity.Property(e => e.created_at);
            });

            modelBuilder.Entity<SpentModel>(entity =>
            {
            entity.ToTable("expenses");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.title)
                  .HasColumnType("varchar(255)")
                  .IsRequired();
            entity.Property(e => e.amount)
                  .HasColumnType("decimal(10,2)");
            entity.Property(e => e.note)
                  .HasColumnType("text");
            entity.Property(e => e.created_at)
                  .HasColumnType("datetime");
            entity.HasOne<UserModel>() 
                  .WithMany()
                  .HasForeignKey(e => e.user_id)
                  .OnDelete(DeleteBehavior.SetNull);
            });

            modelBuilder.Entity<PrintModel>(entity =>
            {
            entity.ToTable("printer_settings");
            entity.HasKey(e => e.id);
            entity.Property(e => e.printer_name)
                  .HasColumnType("varchar(255)");
            entity.Property(e => e.printer_type)
                  .HasColumnType("varchar(100)");
            entity.Property(e => e.paper_size)
                  .HasColumnType("varchar(50)");
            entity.Property(e => e.connection)
                  .HasColumnType("varchar(50)");
            entity.Property(e => e.store_name)
                  .HasColumnType("varchar(255)");
            entity.Property(e => e.footer)
                  .HasColumnType("text");
            entity.Property(e => e.header)
                  .HasColumnType("text");
            });
        
        }
    }
}