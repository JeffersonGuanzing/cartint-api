using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace cartint_api.Models.Entities;

public partial class CarTintContext : DbContext
{
    public CarTintContext()
    {
    }

    public CarTintContext(DbContextOptions<CarTintContext> options)
        : base(options)
    {
    }

    public virtual DbSet<booking_services> booking_services { get; set; }

    public virtual DbSet<bookings> bookings { get; set; }

    public virtual DbSet<customers> customers { get; set; }

    public virtual DbSet<employee_schedules> employee_schedules { get; set; }

    public virtual DbSet<employees> employees { get; set; }

    public virtual DbSet<inventory> inventory { get; set; }

    public virtual DbSet<inventory_usage> inventory_usage { get; set; }

    public virtual DbSet<item_type> item_type { get; set; }

    public virtual DbSet<payment_method> payment_method { get; set; }

    public virtual DbSet<payment_status> payment_status { get; set; }

    public virtual DbSet<payment_type> payment_type { get; set; }

    public virtual DbSet<payments> payments { get; set; }

    public virtual DbSet<reviews> reviews { get; set; }

    public virtual DbSet<role> role { get; set; }

    public virtual DbSet<service_categories> service_categories { get; set; }

    public virtual DbSet<service_type> service_type { get; set; }

    public virtual DbSet<services> services { get; set; }

    public virtual DbSet<status> status { get; set; }

    public virtual DbSet<vehicle_types> vehicle_types { get; set; }

    public virtual DbSet<vehicles> vehicles { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<booking_services>(entity =>
        {
            entity.HasKey(e => e.guid).HasName("PK__booking___497F6CB4DD799EEB");

            entity.ToTable("booking_services", "tintpro");

            entity.Property(e => e.guid).HasDefaultValueSql("(newsequentialid())");
            entity.Property(e => e.created_at).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.quantity).HasDefaultValue(1);
            entity.Property(e => e.subtotal).HasColumnType("decimal(10, 2)");
            entity.Property(e => e.unit_price).HasColumnType("decimal(10, 2)");

            entity.HasOne(d => d.booking).WithMany(p => p.booking_services)
                .HasForeignKey(d => d.booking_id)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("FK__booking_s__booki__3B40CD36");

            entity.HasOne(d => d.service).WithMany(p => p.booking_services)
                .HasForeignKey(d => d.service_id)
                .HasConstraintName("FK__booking_s__servi__3C34F16F");

            entity.HasOne(d => d.vehicle_type).WithMany(p => p.booking_services)
                .HasForeignKey(d => d.vehicle_type_id)
                .HasConstraintName("FK__booking_s__vehic__3D2915A8");
        });

        modelBuilder.Entity<bookings>(entity =>
        {
            entity.HasKey(e => e.guid).HasName("PK__bookings__497F6CB447076DE4");

            entity.ToTable("bookings", "tintpro");

            entity.Property(e => e.guid).HasDefaultValueSql("(newsequentialid())");
            entity.Property(e => e.created_at).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.deposit_amount).HasColumnType("decimal(10, 2)");
            entity.Property(e => e.latitude).HasColumnType("decimal(10, 8)");
            entity.Property(e => e.longitude).HasColumnType("decimal(11, 8)");
            entity.Property(e => e.total_amount).HasColumnType("decimal(10, 2)");
            entity.Property(e => e.updated_at).HasDefaultValueSql("(getdate())");

            entity.HasOne(d => d.customer).WithMany(p => p.bookings)
                .HasForeignKey(d => d.customer_id)
                .HasConstraintName("FK__bookings__custom__32AB8735");

            entity.HasOne(d => d.employee).WithMany(p => p.bookings)
                .HasForeignKey(d => d.employee_id)
                .HasConstraintName("FK__bookings__employ__339FAB6E");

            entity.HasOne(d => d.payment_status).WithMany(p => p.bookings)
                .HasForeignKey(d => d.payment_status_id)
                .HasConstraintName("FK__bookings__paymen__3587F3E0");

            entity.HasOne(d => d.status).WithMany(p => p.bookings)
                .HasForeignKey(d => d.status_id)
                .HasConstraintName("FK__bookings__status__3493CFA7");

            entity.HasOne(d => d.vehicle).WithMany(p => p.bookings)
                .HasForeignKey(d => d.vehicle_id)
                .HasConstraintName("FK__bookings__vehicl__1A9EF37A");
        });

        modelBuilder.Entity<customers>(entity =>
        {
            entity.HasKey(e => e.guid).HasName("PK__customer__497F6CB49FBD86B8");

            entity.ToTable("customers", "tintpro");

            entity.HasIndex(e => e.email, "UQ__customer__AB6E61644AD892EC").IsUnique();

            entity.Property(e => e.guid).HasDefaultValueSql("(newsequentialid())");
            entity.Property(e => e.city).HasMaxLength(100);
            entity.Property(e => e.created_at).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.email).HasMaxLength(255);
            entity.Property(e => e.first_name).HasMaxLength(100);
            entity.Property(e => e.last_name).HasMaxLength(100);
            entity.Property(e => e.phone).HasMaxLength(20);
            entity.Property(e => e.postal_code).HasMaxLength(20);
            entity.Property(e => e.updated_at).HasDefaultValueSql("(getdate())");
        });

        modelBuilder.Entity<employee_schedules>(entity =>
        {
            entity.HasKey(e => e.guid).HasName("PK__employee__497F6CB4DC2D8BCB");

            entity.ToTable("employee_schedules", "tintpro");

            entity.HasIndex(e => new { e.employee_id, e.work_date }, "unique_employee_date").IsUnique();

            entity.Property(e => e.guid).HasDefaultValueSql("(newsequentialid())");
            entity.Property(e => e.created_at).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.is_available).HasDefaultValue(true);

            entity.HasOne(d => d.employee).WithMany(p => p.employee_schedules)
                .HasForeignKey(d => d.employee_id)
                .HasConstraintName("FK__employee___emplo__4A8310C6");
        });

        modelBuilder.Entity<employees>(entity =>
        {
            entity.HasKey(e => e.guid).HasName("PK__employee__497F6CB4DBA137EF");

            entity.ToTable("employees", "tintpro");

            entity.HasIndex(e => e.email, "UQ__employee__AB6E6164EDA514E0").IsUnique();

            entity.Property(e => e.guid).HasDefaultValueSql("(newsequentialid())");
            entity.Property(e => e.created_at).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.email).HasMaxLength(255);
            entity.Property(e => e.first_name).HasMaxLength(100);
            entity.Property(e => e.hourly_rate).HasColumnType("decimal(10, 2)");
            entity.Property(e => e.is_active).HasDefaultValue(true);
            entity.Property(e => e.last_name).HasMaxLength(100);
            entity.Property(e => e.phone).HasMaxLength(20);
            entity.Property(e => e.updated_at).HasDefaultValueSql("(getdate())");

            entity.HasOne(d => d.role).WithMany(p => p.employees)
                .HasForeignKey(d => d.role_id)
                .HasConstraintName("FK__employees__role___0B91BA14");
        });

        modelBuilder.Entity<inventory>(entity =>
        {
            entity.HasKey(e => e.guid).HasName("PK__inventor__497F6CB47AB608D3");

            entity.ToTable("inventory", "tintpro");

            entity.Property(e => e.guid).HasDefaultValueSql("(newsequentialid())");
            entity.Property(e => e.created_at).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.item_name).HasMaxLength(200);
            entity.Property(e => e.quantity_in_stock).HasColumnType("decimal(10, 2)");
            entity.Property(e => e.reorder_level).HasColumnType("decimal(10, 2)");
            entity.Property(e => e.supplier).HasMaxLength(200);
            entity.Property(e => e.unit_cost).HasColumnType("decimal(10, 2)");
            entity.Property(e => e.unit_of_measure).HasMaxLength(20);
            entity.Property(e => e.updated_at).HasDefaultValueSql("(getdate())");

            entity.HasOne(d => d.item_type).WithMany(p => p.inventory)
                .HasForeignKey(d => d.item_type_id)
                .HasConstraintName("FK__inventory__item___690797E6");
        });

        modelBuilder.Entity<inventory_usage>(entity =>
        {
            entity.HasKey(e => e.guid).HasName("PK__inventor__497F6CB4EF90243A");

            entity.ToTable("inventory_usage", "tintpro");

            entity.Property(e => e.guid).HasDefaultValueSql("(newsequentialid())");
            entity.Property(e => e.quantity_used).HasColumnType("decimal(10, 2)");
            entity.Property(e => e.usage_date).HasDefaultValueSql("(getdate())");

            entity.HasOne(d => d.booking).WithMany(p => p.inventory_usage)
                .HasForeignKey(d => d.booking_id)
                .HasConstraintName("FK__inventory__booki__6DCC4D03");

            entity.HasOne(d => d.inventory).WithMany(p => p.inventory_usage)
                .HasForeignKey(d => d.inventory_id)
                .HasConstraintName("FK__inventory__inven__6EC0713C");
        });

        modelBuilder.Entity<item_type>(entity =>
        {
            entity.HasKey(e => e.guid).HasName("PK__item_typ__497F6CB4FDFE0828");

            entity.ToTable("item_type", "tintpro");

            entity.Property(e => e.guid).HasDefaultValueSql("(newsequentialid())");
            entity.Property(e => e.created_at).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.type).HasMaxLength(50);
        });

        modelBuilder.Entity<payment_method>(entity =>
        {
            entity.HasKey(e => e.guid).HasName("PK__payment___497F6CB4454ECE09");

            entity.ToTable("payment_method", "tintpro");

            entity.Property(e => e.guid).HasDefaultValueSql("(newsequentialid())");
            entity.Property(e => e.created_at).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.method).HasMaxLength(50);
        });

        modelBuilder.Entity<payment_status>(entity =>
        {
            entity.HasKey(e => e.guid).HasName("PK__payment___497F6CB4B57D41A4");

            entity.ToTable("payment_status", "tintpro");

            entity.Property(e => e.guid).HasDefaultValueSql("(newsequentialid())");
            entity.Property(e => e.created_at).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.status).HasMaxLength(50);
        });

        modelBuilder.Entity<payment_type>(entity =>
        {
            entity.HasKey(e => e.guid).HasName("PK__payment___497F6CB4CCE24F55");

            entity.ToTable("payment_type", "tintpro");

            entity.Property(e => e.guid).HasDefaultValueSql("(newsequentialid())");
            entity.Property(e => e.created_at).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.type).HasMaxLength(50);
        });

        modelBuilder.Entity<payments>(entity =>
        {
            entity.HasKey(e => e.guid).HasName("PK__payments__497F6CB41D59325C");

            entity.ToTable("payments", "tintpro");

            entity.Property(e => e.guid).HasDefaultValueSql("(newsequentialid())");
            entity.Property(e => e.amount).HasColumnType("decimal(10, 2)");
            entity.Property(e => e.payment_date).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.transaction_reference).HasMaxLength(100);

            entity.HasOne(d => d.booking).WithMany(p => p.payments)
                .HasForeignKey(d => d.booking_id)
                .HasConstraintName("FK__payments__bookin__56E8E7AB");

            entity.HasOne(d => d.payment_method).WithMany(p => p.payments)
                .HasForeignKey(d => d.payment_method_id)
                .HasConstraintName("FK__payments__paymen__57DD0BE4");

            entity.HasOne(d => d.payment_type).WithMany(p => p.payments)
                .HasForeignKey(d => d.payment_type_id)
                .HasConstraintName("FK__payments__paymen__58D1301D");
        });

        modelBuilder.Entity<reviews>(entity =>
        {
            entity.HasKey(e => e.guid).HasName("PK__reviews__497F6CB47AC4079B");

            entity.ToTable("reviews", "tintpro");

            entity.Property(e => e.guid).HasDefaultValueSql("(newsequentialid())");
            entity.Property(e => e.created_at).HasDefaultValueSql("(getdate())");

            entity.HasOne(d => d.booking).WithMany(p => p.reviews)
                .HasForeignKey(d => d.booking_id)
                .HasConstraintName("FK__reviews__booking__5E8A0973");

            entity.HasOne(d => d.customer).WithMany(p => p.reviews)
                .HasForeignKey(d => d.customer_id)
                .HasConstraintName("FK__reviews__custome__5F7E2DAC");
        });

        modelBuilder.Entity<role>(entity =>
        {
            entity.HasKey(e => e.guid).HasName("PK__role__497F6CB45D663A18");

            entity.ToTable("role", "tintpro");

            entity.Property(e => e.guid).HasDefaultValueSql("(newsequentialid())");
            entity.Property(e => e.created_at).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.description).HasMaxLength(255);
            entity.Property(e => e.name).HasMaxLength(100);
        });

        modelBuilder.Entity<service_categories>(entity =>
        {
            entity.HasKey(e => e.guid).HasName("PK__service___497F6CB4EAA63E7A");

            entity.ToTable("service_categories", "tintpro");

            entity.Property(e => e.guid).HasDefaultValueSql("(newsequentialid())");
            entity.Property(e => e._active).HasDefaultValue(true);
            entity.Property(e => e._deleted).HasDefaultValue(false);
            entity.Property(e => e.created_at).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.description).HasMaxLength(255);
            entity.Property(e => e.name).HasMaxLength(100);
        });

        modelBuilder.Entity<service_type>(entity =>
        {
            entity.HasKey(e => e.guid).HasName("PK__service___497F6CB44834D486");

            entity.ToTable("service_type", "tintpro");

            entity.Property(e => e.guid).HasDefaultValueSql("(newsequentialid())");
            entity.Property(e => e._active).HasDefaultValue(true);
            entity.Property(e => e._deleted).HasDefaultValue(false);
            entity.Property(e => e.created_at).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.description).HasMaxLength(255);
            entity.Property(e => e.name).HasMaxLength(100);
        });

        modelBuilder.Entity<services>(entity =>
        {
            entity.HasKey(e => e.guid).HasName("PK__services__497F6CB4C1B4D76F");

            entity.ToTable("services", "tintpro");

            entity.Property(e => e.guid).HasDefaultValueSql("(newsequentialid())");
            entity.Property(e => e._active).HasDefaultValue(true);
            entity.Property(e => e._deleted).HasDefaultValue(false);
            entity.Property(e => e.base_price).HasColumnType("decimal(10, 2)");
            entity.Property(e => e.created_at).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.name).HasMaxLength(200);
            entity.Property(e => e.updated_at).HasDefaultValueSql("(getdate())");

            entity.HasOne(d => d.category).WithMany(p => p.services)
                .HasForeignKey(d => d.category_id)
                .HasConstraintName("FK__services__catego__1F98B2C1");

            entity.HasOne(d => d.service_type).WithMany(p => p.services)
                .HasForeignKey(d => d.service_type_id)
                .HasConstraintName("FK__services__servic__208CD6FA");
        });

        modelBuilder.Entity<status>(entity =>
        {
            entity.HasKey(e => e.guid).HasName("PK__status__497F6CB44E2816A0");

            entity.ToTable("status", "tintpro");

            entity.Property(e => e.guid).HasDefaultValueSql("(newsequentialid())");
            entity.Property(e => e.created_at).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.status1)
                .HasMaxLength(50)
                .HasColumnName("status");
        });

        modelBuilder.Entity<vehicle_types>(entity =>
        {
            entity.HasKey(e => e.guid).HasName("PK__vehicle___497F6CB4E3641510");

            entity.ToTable("vehicle_types", "tintpro");

            entity.Property(e => e.guid).HasDefaultValueSql("(newsequentialid())");
            entity.Property(e => e.created_at).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.price_multiplier)
                .HasDefaultValue(1.00m)
                .HasColumnType("decimal(3, 2)");
            entity.Property(e => e.type_name).HasMaxLength(50);
        });

        modelBuilder.Entity<vehicles>(entity =>
        {
            entity.HasKey(e => e.guid).HasName("PK__vehicles__497F6CB41376FB5F");

            entity.ToTable("vehicles", "tintpro");

            entity.Property(e => e.guid).HasDefaultValueSql("(newsequentialid())");
            entity.Property(e => e.color).HasMaxLength(50);
            entity.Property(e => e.created_at).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.license_plate).HasMaxLength(20);
            entity.Property(e => e.make).HasMaxLength(100);
            entity.Property(e => e.model).HasMaxLength(100);
            entity.Property(e => e.updated_at).HasDefaultValueSql("(getdate())");

            entity.HasOne(d => d.customer).WithMany(p => p.vehicles)
                .HasForeignKey(d => d.customer_id)
                .HasConstraintName("FK__vehicles__custom__42E1EEFE");

            entity.HasOne(d => d.vehicle_type).WithMany(p => p.vehicles)
                .HasForeignKey(d => d.vehicle_type_id)
                .HasConstraintName("FK__vehicles__vehicl__43D61337");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
