using CarMicroservice.API.src.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace CarMicroservice.API.src.Data
{
    public class DatabaseContext : DbContext
    {
        public DbSet<Address> Address { get; set; }

        public DbSet<User> User { get; set; }

        public DbSet<Car> Car { get; set; }

        public DbSet<CarImage> CarImage { get; set; }

        public DbSet<FeatureCategory> FeatureCategory { get; set; }

        public DbSet<Feature> Feature { get; set; }

        public DbSet<CarFeature> CarFeature { get; set; }

        public DatabaseContext(DbContextOptions<DatabaseContext> options) : base(options)
        {
            
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.ApplyConfigurationsFromAssembly(GetType().Assembly);

            var address = modelBuilder.Entity<Address>();
            address.ToTable("address");
            address.Property(x => x.Id).HasColumnName("_id").ValueGeneratedOnAdd();
            address.Property(x => x.State).HasColumnName("state").HasColumnType("VARCHAR(100)").IsRequired();
            address.Property(x => x.City).HasColumnName("city").HasColumnType("VARCHAR(100)").IsRequired();
            address.Property(x => x.Street).HasColumnName("street").HasColumnType("VARCHAR(100)").IsRequired();
            address.Property(x => x.ZipCode).HasColumnName("zip_code").HasColumnType("VARCHAR(20)").IsRequired();
            address.Property(x => x.DateCreated).HasColumnName("date_created").HasColumnType("TIMESTAMPTZ").HasDefaultValueSql("CURRENT_TIMESTAMP");
            address.Property(x => x.DateUpdated).HasColumnName("date_updated").HasColumnType("TIMESTAMPTZ").IsRequired(false);
            address.Property(x => x.DateDeleted).HasColumnName("date_deleted").HasColumnType("TIMESTAMPTZ").IsRequired(false);
            
            var user = modelBuilder.Entity<User>();
            user.ToTable("users");
            user.Property(x => x.Id).HasColumnName("_id").ValueGeneratedOnAdd();
            user.Property(x => x.FirstName).HasColumnName("first_name").HasColumnType("VARCHAR(100)").IsRequired(false);
            user.Property(x => x.LastName).HasColumnName("last_name").HasColumnType("VARCHAR(100)").IsRequired(false);
            user.Property(x => x.DealearshipName).HasColumnName("dealership_name").HasColumnType("VARCHAR(100)").IsRequired(false);
            user.Property(x => x.Active).HasColumnName("active").IsRequired();
            user.Property(x => x.Email).HasColumnName("email").HasColumnType("VARCHAR(100)").IsRequired(false);
            user.Property(x => x.PhoneNumber).HasColumnName("phone_number").HasColumnType("VARCHAR(30)").IsRequired(false);
            user.Property(x => x.UserType).HasColumnName("user_type").HasColumnType("VARCHAR(20)").IsRequired();
            user.Property(x => x.UserCode).HasColumnName("user_code").HasColumnType("VARCHAR(20)").IsRequired();
            user.Property(x => x.UserId).HasColumnName("user_id").HasColumnType("VARCHAR(100)").IsRequired();
            user.Property(x => x.DateCreated).HasColumnName("date_created").HasColumnType("TIMESTAMPTZ").HasDefaultValueSql("CURRENT_TIMESTAMP");
            user.Property(x => x.DateUpdated).HasColumnName("date_updated").HasColumnType("TIMESTAMPTZ").IsRequired(false);
            user.Property(x => x.DateDeleted).HasColumnName("date_deleted").HasColumnType("TIMESTAMPTZ").IsRequired(false);


            var car = modelBuilder.Entity<Car>();
            car.ToTable("cars");
            car.Property(x => x.Id).HasColumnName("_id").ValueGeneratedOnAdd();
            car.Property(x => x.MakeName).HasColumnName("make_name").HasColumnType("VARCHAR(100)").IsRequired();
            car.Property(x => x.ModelName).HasColumnName("model_name").HasColumnType("VARCHAR(100)").IsRequired();
            car.Property(x => x.BodyType).HasColumnName("body_type").HasColumnType("VARCHAR(100)").IsRequired();
            car.Property(x => x.Version).HasColumnName("version").IsRequired(false);
            car.Property(x => x.Price).HasColumnName("price").IsRequired();
            car.Property(x => x.Mileage).HasColumnName("mileage").IsRequired();
            car.Property(x => x.Year).HasColumnName("year").IsRequired();
            car.Property(x => x.UserId).HasColumnName("user_id").IsRequired();
            car.Property(x => x.CarCode).HasColumnName("car_code").IsRequired();
            car.Property(x => x.AddressId).HasColumnName("address_id").IsRequired();
            car.Property(x => x.VehicleIdentidficationNumber).HasColumnName("vehicle_identification_number").HasColumnType("VARCHAR(100)").IsRequired();
            car.Property(x =>x.ExteriorColor).HasColumnName("exterior_color").HasColumnType("VARCHAR(50)").IsRequired();
            car.Property(x => x.InteriorColor).HasColumnName("interior_color").HasColumnType("VARCHAR(50)").IsRequired();
            car.Property(x => x.ExteriorColorCode).HasColumnName("exterior_color_code").HasColumnType("VARCHAR(50)").IsRequired();
            car.Property(x => x.InteriorColorCode).HasColumnName("interior_color_code").HasColumnType("VARCHAR(50)").IsRequired();
            car.Property(x => x.Condition).HasColumnName("condition").HasColumnType("VARCHAR(50)").IsRequired();
            car.Property(x => x.NumberOwners).HasColumnName("number_owners").IsRequired();
            car.Property(x => x.Accident).HasColumnName("accident").IsRequired();
            car.Property(x => x.Drivetrain).HasColumnName("drivetrain").HasColumnType("VARCHAR(100)").IsRequired();
            car.Property(x => x.Engine).HasColumnName("engine").HasColumnType("VARCHAR(100)").IsRequired();
            car.Property(x => x.SellerNotes).HasColumnName("seller_notes").HasColumnType("TEXT").IsRequired();
            car.Property(x => x.Active).HasColumnName("active").IsRequired();
            car.Property(x => x.CleanHistoryReport).HasColumnName("clean_history_report").IsRequired();
            car.Property(x => x.HasIssue).HasColumnName("has_issue").IsRequired();
            car.Property(x => x.NumberKeys).HasColumnName("number_keys").IsRequired();
            car.Property(x => x.HasPayments).HasColumnName("has_payments").IsRequired();
            car.Property(x => x.Status).HasColumnName("status").HasColumnType("VARCHAR(50)").IsRequired();
            car.Property(x => x.DateCreated).HasColumnName("date_created").HasColumnType("TIMESTAMPTZ").HasDefaultValueSql("CURRENT_TIMESTAMP");
            car.Property(x => x.DateUpdated).HasColumnName("date_updated").HasColumnType("TIMESTAMPTZ").IsRequired(false);
            car.Property(x => x.DateDeleted).HasColumnName("date_deleted").HasColumnType("TIMESTAMPTZ").IsRequired(false);
            car.HasOne(x => x.User).WithMany(x => x.Car).HasForeignKey(x=>x.UserId);
            car.HasOne(x => x.Address).WithOne(x => x.Car).HasForeignKey<Car>(x => x.AddressId);

            var carImage = modelBuilder.Entity<CarImage>();
            carImage.ToTable("car_images");
            carImage.Property(x => x.Id).HasColumnName("_id").ValueGeneratedOnAdd();
            carImage.Property(x => x.Filename).HasColumnName("filename").HasColumnType("TEXT").IsRequired();
            carImage.Property(x => x.FileExtension).HasColumnName("file_extension").HasColumnType("VARCHAR(10)").IsRequired();
            carImage.Property(x => x.FileSize).HasColumnName("file_size").IsRequired();
            carImage.Property(x => x.CarId).HasColumnName("car_id").IsRequired();
            carImage.Property(x => x.Position).HasColumnName("position").IsRequired();
            carImage.Property(x => x.Active).HasColumnName("active").IsRequired();
            carImage.Property(x => x.DefaultImage).HasColumnName("default_image").IsRequired();
            carImage.Property(x => x.DateCreated).HasColumnName("date_created").HasColumnType("TIMESTAMPTZ").HasDefaultValueSql("CURRENT_TIMESTAMP");
            carImage.Property(x => x.DateUpdated).HasColumnName("date_updated").HasColumnType("TIMESTAMPTZ").IsRequired(false);
            carImage.Property(x => x.DateDeleted).HasColumnName("date_deleted").HasColumnType("TIMESTAMPTZ").IsRequired(false);
            carImage.HasOne(x => x.Car).WithMany(x => x.Images).HasForeignKey(x=>x.CarId);

            var featureCategory = modelBuilder.Entity<FeatureCategory>();
            featureCategory.ToTable("feature_categories");
            featureCategory.Property(x => x.Id).HasColumnName("_id").ValueGeneratedOnAdd();
            featureCategory.Property(x => x.CategoryName).HasColumnName("category_name").HasColumnType("VARCHAR(100)").IsRequired();
            featureCategory.Property(x => x.Active).HasColumnName("active").IsRequired();
            featureCategory.Property(x => x.Position).HasColumnName("position").IsRequired();
            featureCategory.Property(x => x.DateCreated).HasColumnName("date_created").HasColumnType("TIMESTAMPTZ").HasDefaultValueSql("CURRENT_TIMESTAMP");
            featureCategory.Property(x => x.DateUpdated).HasColumnName("date_updated").HasColumnType("TIMESTAMPTZ").IsRequired(false);
            featureCategory.Property(x => x.DateDeleted).HasColumnName("date_deleted").HasColumnType("TIMESTAMPTZ").IsRequired(false);
            featureCategory.HasMany(x => x.Feature).WithOne(x => x.FeatureCategory).HasForeignKey(x => x.FeatureCategoryId);


            var feature = modelBuilder.Entity<Feature>();
            feature.ToTable("features");
            feature.Property(x => x.Id).HasColumnName("_id").ValueGeneratedOnAdd();
            feature.Property(x => x.FeatureName).HasColumnName("feature_name").HasColumnType("VARCHAR(100)").IsRequired();
            feature.Property(x => x.FeatureCode).HasColumnName("feature_code").HasColumnType("VARCHAR(50)").IsRequired();
            feature.Property(x => x.FeatureCategoryId).HasColumnName("feature_category_id").IsRequired();
            feature.Property(x => x.Active).HasColumnName("active").IsRequired();
            feature.Property(x => x.DateCreated).HasColumnName("date_created").HasColumnType("TIMESTAMPTZ").HasDefaultValueSql("CURRENT_TIMESTAMP");
            feature.Property(x => x.DateUpdated).HasColumnName("date_updated").HasColumnType("TIMESTAMPTZ").IsRequired(false);
            feature.Property(x => x.DateDeleted).HasColumnName("date_deleted").HasColumnType("TIMESTAMPTZ").IsRequired(false);


            var carFeature = modelBuilder.Entity<CarFeature>();
            carFeature.ToTable("cars_features");
            carFeature.Property(x => x.Id).HasColumnName("_id").ValueGeneratedOnAdd();
            carFeature.Property(x => x.CarId).HasColumnName("car_id").IsRequired();
            carFeature.Property(x => x.FeatureId).HasColumnName("feature_id").IsRequired();
            carFeature.Property(x => x.Active).HasColumnName("active").IsRequired();
            carFeature.Property(x => x.DateCreated).HasColumnName("date_created").HasColumnType("TIMESTAMPTZ").HasDefaultValueSql("CURRENT_TIMESTAMP");
            carFeature.Property(x => x.DateUpdated).HasColumnName("date_updated").HasColumnType("TIMESTAMPTZ").IsRequired(false);
            carFeature.Property(x => x.DateDeleted).HasColumnName("date_deleted").HasColumnType("TIMESTAMPTZ").IsRequired(false);
            carFeature.HasOne(x => x.Car).WithMany(x=>x.CarFeature).HasForeignKey(x => x.CarId);
            carFeature.HasOne(x => x.Feature).WithMany(x => x.CarFeature).HasForeignKey(x => x.FeatureId);
        }
    }
}
