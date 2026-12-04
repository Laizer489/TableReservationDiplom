using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using Pomelo.EntityFrameworkCore.MySql.Scaffolding.Internal;

namespace TableReservationAPI.NewModels;

public partial class Tablereservation2Context : DbContext
{
    public Tablereservation2Context()
    {
    }

    public Tablereservation2Context(DbContextOptions<Tablereservation2Context> options)
        : base(options)
    {
    }

    public virtual DbSet<Dish> Dishes { get; set; }

    public virtual DbSet<Dishtype> Dishtypes { get; set; }

    public virtual DbSet<Order> Orders { get; set; }

    public virtual DbSet<Ordercontent> Ordercontents { get; set; }

    public virtual DbSet<Reservation> Reservations { get; set; }

    public virtual DbSet<Role> Roles { get; set; }

    public virtual DbSet<Table> Tables { get; set; }

    public virtual DbSet<Tabletype> Tabletypes { get; set; }

    public virtual DbSet<User> Users { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseMySql("server=localhost;user=root;password=Deth666;database=tablereservation2", Microsoft.EntityFrameworkCore.ServerVersion.Parse("8.0.41-mysql"));

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder
            .UseCollation("utf8mb3_general_ci")
            .HasCharSet("utf8mb3");

        modelBuilder.Entity<Dish>(entity =>
        {
            entity.HasKey(e => e.DishId).HasName("PRIMARY");

            entity.ToTable("dishes");

            entity.HasIndex(e => e.DishTypeId, "typeId_idx");

            entity.Property(e => e.DishId)
                .ValueGeneratedNever()
                .HasColumnName("Dish_Id");
            entity.Property(e => e.DishContent)
                .HasMaxLength(90)
                .HasColumnName("Dish_Content");
            entity.Property(e => e.DishDescription)
                .HasMaxLength(90)
                .HasColumnName("Dish_Description");
            entity.Property(e => e.DishName)
                .HasMaxLength(45)
                .HasColumnName("Dish_Name");
            entity.Property(e => e.DishPhoto)
                .HasMaxLength(40)
                .HasColumnName("Dish_Photo");
            entity.Property(e => e.DishPrice).HasColumnName("Dish_Price");
            entity.Property(e => e.DishStatus)
                .HasColumnType("enum('В меню','Не в меню')")
                .HasColumnName("Dish_Status");
            entity.Property(e => e.DishTypeId).HasColumnName("Dish_TypeId");

            entity.HasOne(d => d.DishType).WithMany(p => p.Dishes)
                .HasForeignKey(d => d.DishTypeId)
                .HasConstraintName("tpeId");
        });

        modelBuilder.Entity<Dishtype>(entity =>
        {
            entity.HasKey(e => e.TypeId).HasName("PRIMARY");

            entity.ToTable("dishtypes");

            entity.Property(e => e.TypeId)
                .ValueGeneratedNever()
                .HasColumnName("Type_Id");
            entity.Property(e => e.TypeName)
                .HasMaxLength(45)
                .HasColumnName("Type_Name");
        });

        modelBuilder.Entity<Order>(entity =>
        {
            entity.HasKey(e => e.OrderId).HasName("PRIMARY");

            entity.ToTable("orders");

            entity.HasIndex(e => e.OrderReservationId, "ReservationId_idx");

            entity.Property(e => e.OrderId)
                .ValueGeneratedNever()
                .HasColumnName("Order_Id");
            entity.Property(e => e.OrderReservationId).HasColumnName("Order_ReservationId");

            entity.HasOne(d => d.OrderReservation).WithMany(p => p.Orders)
                .HasForeignKey(d => d.OrderReservationId)
                .HasConstraintName("ReservationId");
        });

        modelBuilder.Entity<Ordercontent>(entity =>
        {
            entity.HasKey(e => e.ContentId).HasName("PRIMARY");

            entity.ToTable("ordercontents");

            entity.HasIndex(e => e.ContentDishId, "dishId_idx");

            entity.HasIndex(e => e.ContentOrderId, "orderId_idx");

            entity.Property(e => e.ContentId)
                .ValueGeneratedNever()
                .HasColumnName("Content_Id");
            entity.Property(e => e.ContentDishId).HasColumnName("Content_DishId");
            entity.Property(e => e.ContentOrderId).HasColumnName("Content_OrderId");

            entity.HasOne(d => d.ContentDish).WithMany(p => p.Ordercontents)
                .HasForeignKey(d => d.ContentDishId)
                .HasConstraintName("dishId");

            entity.HasOne(d => d.ContentOrder).WithMany(p => p.Ordercontents)
                .HasForeignKey(d => d.ContentOrderId)
                .HasConstraintName("orderId");
        });

        modelBuilder.Entity<Reservation>(entity =>
        {
            entity.HasKey(e => e.ReservationId).HasName("PRIMARY");

            entity.ToTable("reservations");

            entity.HasIndex(e => e.ReservationTableId, "Table_idx");

            entity.HasIndex(e => e.ReservationUserId, "User_idx");

            entity.Property(e => e.ReservationId).HasColumnName("Reservation_Id");
            entity.Property(e => e.ReservationDate).HasColumnName("Reservation_Date");
            entity.Property(e => e.ReservationPersons).HasColumnName("Reservation_Persons");
            entity.Property(e => e.ReservationStartTime)
                .HasColumnType("time")
                .HasColumnName("Reservation_StartTime");
            entity.Property(e => e.ReservationStatus)
                .HasColumnType("enum('Не оплачен','Оплачен','Подтверждён','Отменён')")
                .HasColumnName("Reservation_Status");
            entity.Property(e => e.ReservationTableId).HasColumnName("Reservation_TableId");
            entity.Property(e => e.ReservationUserId).HasColumnName("Reservation_UserId");
            entity.Property(e => e.ReservationUserPhone)
                .HasMaxLength(30)
                .HasColumnName("Reservation_UserPhone");
            entity.Property(e => e.ReservatoinEndTime)
                .HasColumnType("time")
                .HasColumnName("Reservatoin_EndTime");

            entity.HasOne(d => d.ReservationTable).WithMany(p => p.Reservations)
                .HasForeignKey(d => d.ReservationTableId)
                .HasConstraintName("Table");

            entity.HasOne(d => d.ReservationUser).WithMany(p => p.Reservations)
                .HasForeignKey(d => d.ReservationUserId)
                .HasConstraintName("User");
        });

        modelBuilder.Entity<Role>(entity =>
        {
            entity.HasKey(e => e.RoleId).HasName("PRIMARY");

            entity.ToTable("roles");

            entity.Property(e => e.RoleId).HasColumnName("Role_Id");
            entity.Property(e => e.RoleName)
                .HasMaxLength(45)
                .HasColumnName("Role_Name");
        });

        modelBuilder.Entity<Table>(entity =>
        {
            entity.HasKey(e => e.TableId).HasName("PRIMARY");

            entity.ToTable("tables");

            entity.HasIndex(e => e.TableTypeId, "TypeId_idx");

            entity.Property(e => e.TableId).HasColumnName("Table_Id");
            entity.Property(e => e.TableCapacity).HasColumnName("Table_Capacity");
            entity.Property(e => e.TablePlace)
                .HasMaxLength(60)
                .HasColumnName("Table_Place");
            entity.Property(e => e.TableStatus)
                .HasColumnType("enum('В зале','В запасе')")
                .HasColumnName("Table_Status");
            entity.Property(e => e.TableTypeId).HasColumnName("Table_TypeId");

            entity.HasOne(d => d.TableType).WithMany(p => p.Tables)
                .HasForeignKey(d => d.TableTypeId)
                .HasConstraintName("TypeId");
        });

        modelBuilder.Entity<Tabletype>(entity =>
        {
            entity.HasKey(e => e.TypeId).HasName("PRIMARY");

            entity.ToTable("tabletypes");

            entity.Property(e => e.TypeId).HasColumnName("Type_Id");
            entity.Property(e => e.TypeName)
                .HasMaxLength(30)
                .HasColumnName("Type_Name");
        });

        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(e => e.UserId).HasName("PRIMARY");

            entity.ToTable("users");

            entity.HasIndex(e => e.UserRoleId, "RoleId_idx");

            entity.Property(e => e.UserId).HasColumnName("User_Id");
            entity.Property(e => e.UserMail)
                .HasMaxLength(120)
                .HasColumnName("User_Mail");
            entity.Property(e => e.UserName)
                .HasMaxLength(90)
                .HasColumnName("User_Name");
            entity.Property(e => e.UserPassword)
                .HasMaxLength(45)
                .HasColumnName("User_Password");
            entity.Property(e => e.UserPatronomic)
                .HasMaxLength(90)
                .HasColumnName("User_Patronomic");
            entity.Property(e => e.UserPhone)
                .HasMaxLength(30)
                .HasColumnName("User_Phone");
            entity.Property(e => e.UserRoleId).HasColumnName("User_RoleId");
            entity.Property(e => e.UserStatus)
                .HasColumnType("enum('Активен','Не активен')")
                .HasColumnName("User_Status");
            entity.Property(e => e.UserSurname)
                .HasMaxLength(90)
                .HasColumnName("User_Surname");

            entity.HasOne(d => d.UserRole).WithMany(p => p.Users)
                .HasForeignKey(d => d.UserRoleId)
                .HasConstraintName("RoleId");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
