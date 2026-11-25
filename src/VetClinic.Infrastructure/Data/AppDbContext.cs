using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using VetClinic.Infrastructure.Models;

namespace VetClinic.Infrastructure.Data;

public partial class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Appointment> Appointments { get; set; }

    public virtual DbSet<AppointmentService> AppointmentServices { get; set; }

    public virtual DbSet<Breed> Breeds { get; set; }

    public virtual DbSet<Owner> Owners { get; set; }

    public virtual DbSet<Pet> Pets { get; set; }

    public virtual DbSet<PetVaccination> PetVaccinations { get; set; }

    public virtual DbSet<Service> Services { get; set; }

    public virtual DbSet<ServiceCategory> ServiceCategories { get; set; }

    public virtual DbSet<Specialization> Specializations { get; set; }

    public virtual DbSet<Species> Species { get; set; }

    public virtual DbSet<Vaccination> Vaccinations { get; set; }

    public virtual DbSet<Vet> Vets { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Appointment>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("appointments_pkey");

            entity.ToTable("appointments");

            entity.HasIndex(e => e.PetId, "idx_appointments_pet");

            entity.HasIndex(e => e.ScheduledAt, "idx_appointments_scheduled_at");

            entity.HasIndex(e => e.Status, "idx_appointments_status");

            entity.HasIndex(e => e.VetId, "idx_appointments_vet");

            entity.Property(e => e.Id)
                .UseIdentityAlwaysColumn()
                .HasColumnName("id");
            entity.Property(e => e.Notes).HasColumnName("notes");
            entity.Property(e => e.PetId).HasColumnName("pet_id");
            entity.Property(e => e.ScheduledAt)
                .HasColumnType("timestamp without time zone")
                .HasColumnName("scheduled_at");
            entity.Property(e => e.Status)
                .HasMaxLength(20)
                .HasDefaultValueSql("'Scheduled'::character varying")
                .HasColumnName("status");
            entity.Property(e => e.VetId).HasColumnName("vet_id");

            entity.HasOne(d => d.Pet).WithMany(p => p.Appointments)
                .HasForeignKey(d => d.PetId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_appointments_pet");

            entity.HasOne(d => d.Vet).WithMany(p => p.Appointments)
                .HasForeignKey(d => d.VetId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_appointments_vet");
        });

        modelBuilder.Entity<AppointmentService>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("appointment_services_pkey");

            entity.ToTable("appointment_services");

            entity.HasIndex(e => e.AppointmentId, "idx_appointment_services_appointment");

            entity.HasIndex(e => e.ServiceId, "idx_appointment_services_service");

            entity.Property(e => e.Id)
                .UseIdentityAlwaysColumn()
                .HasColumnName("id");
            entity.Property(e => e.AppointmentId).HasColumnName("appointment_id");
            entity.Property(e => e.Quantity)
                .HasDefaultValue(1)
                .HasColumnName("quantity");
            entity.Property(e => e.ServiceId).HasColumnName("service_id");
            entity.Property(e => e.UnitPrice)
                .HasPrecision(10, 2)
                .HasColumnName("unit_price");

            entity.HasOne(d => d.Appointment).WithMany(p => p.AppointmentServices)
                .HasForeignKey(d => d.AppointmentId)
                .HasConstraintName("fk_appointment_services_appointment");

            entity.HasOne(d => d.Service).WithMany(p => p.AppointmentServices)
                .HasForeignKey(d => d.ServiceId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_appointment_services_service");
        });

        modelBuilder.Entity<Breed>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("breeds_pkey");

            entity.ToTable("breeds");

            entity.HasIndex(e => e.SpeciesId, "idx_breeds_species");

            entity.HasIndex(e => new { e.SpeciesId, e.Name }, "uq_breeds_species_name").IsUnique();

            entity.Property(e => e.Id)
                .UseIdentityAlwaysColumn()
                .HasColumnName("id");
            entity.Property(e => e.AvgLifespanYears)
                .HasPrecision(4, 1)
                .HasColumnName("avg_lifespan_years");
            entity.Property(e => e.AvgWeight)
                .HasPrecision(5, 2)
                .HasColumnName("avg_weight");
            entity.Property(e => e.AvgWeightMax)
                .HasPrecision(5, 2)
                .HasColumnName("avg_weight_max");
            entity.Property(e => e.AvgWeightMin)
                .HasPrecision(5, 2)
                .HasColumnName("avg_weight_min");
            entity.Property(e => e.Description).HasColumnName("description");
            entity.Property(e => e.Name)
                .HasMaxLength(100)
                .HasColumnName("name");
            entity.Property(e => e.SizeCategory)
                .HasMaxLength(20)
                .HasColumnName("size_category");
            entity.Property(e => e.SpeciesId).HasColumnName("species_id");

            entity.HasOne(d => d.Species).WithMany(p => p.Breeds)
                .HasForeignKey(d => d.SpeciesId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_breeds_species");
        });

        modelBuilder.Entity<Owner>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("owners_pkey");

            entity.ToTable("owners");

            entity.Property(e => e.Id)
                .UseIdentityAlwaysColumn()
                .HasColumnName("id");
            entity.Property(e => e.Address)
                .HasMaxLength(300)
                .HasColumnName("address");
            entity.Property(e => e.Email)
                .HasMaxLength(100)
                .HasColumnName("email");
            entity.Property(e => e.FullName)
                .HasMaxLength(200)
                .HasColumnName("full_name");
            entity.Property(e => e.Phone)
                .HasMaxLength(30)
                .HasColumnName("phone");
        });

        modelBuilder.Entity<Pet>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("pets_pkey");

            entity.ToTable("pets");

            entity.HasIndex(e => e.BreedId, "idx_pets_breed");

            entity.HasIndex(e => e.OwnerId, "idx_pets_owner");

            entity.Property(e => e.Id)
                .UseIdentityAlwaysColumn()
                .HasColumnName("id");
            entity.Property(e => e.BirthDate).HasColumnName("birth_date");
            entity.Property(e => e.BreedId).HasColumnName("breed_id");
            entity.Property(e => e.Name)
                .HasMaxLength(100)
                .HasColumnName("name");
            entity.Property(e => e.Notes).HasColumnName("notes");
            entity.Property(e => e.OwnerId).HasColumnName("owner_id");
            entity.Property(e => e.Weight)
                .HasPrecision(5, 2)
                .HasColumnName("weight");

            entity.HasOne(d => d.Breed).WithMany(p => p.Pets)
                .HasForeignKey(d => d.BreedId)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("fk_pets_breed");

            entity.HasOne(d => d.Owner).WithMany(p => p.Pets)
                .HasForeignKey(d => d.OwnerId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_pets_owner");
        });

        modelBuilder.Entity<PetVaccination>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("pet_vaccinations_pkey");

            entity.ToTable("pet_vaccinations");

            entity.HasIndex(e => e.PetId, "idx_pet_vaccinations_pet");

            entity.HasIndex(e => e.VaccinationId, "idx_pet_vaccinations_vaccination");

            entity.HasIndex(e => new { e.PetId, e.VaccinationId, e.AdministeredAt }, "uq_pet_vaccinations_pet_vaccination_date").IsUnique();

            entity.Property(e => e.Id)
                .UseIdentityAlwaysColumn()
                .HasColumnName("id");
            entity.Property(e => e.AdministeredAt).HasColumnName("administered_at");
            entity.Property(e => e.ExpiresAt).HasColumnName("expires_at");
            entity.Property(e => e.PetId).HasColumnName("pet_id");
            entity.Property(e => e.VaccinationId).HasColumnName("vaccination_id");

            entity.HasOne(d => d.Pet).WithMany(p => p.PetVaccinations)
                .HasForeignKey(d => d.PetId)
                .HasConstraintName("fk_pet_vaccinations_pet");

            entity.HasOne(d => d.Vaccination).WithMany(p => p.PetVaccinations)
                .HasForeignKey(d => d.VaccinationId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_pet_vaccinations_vaccination");
        });

        modelBuilder.Entity<Service>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("services_pkey");

            entity.ToTable("services");

            entity.HasIndex(e => e.CategoryId, "idx_services_category");

            entity.Property(e => e.Id)
                .UseIdentityAlwaysColumn()
                .HasColumnName("id");
            entity.Property(e => e.CategoryId).HasColumnName("category_id");
            entity.Property(e => e.Description).HasColumnName("description");
            entity.Property(e => e.DurationMinutes).HasColumnName("duration_minutes");
            entity.Property(e => e.Name)
                .HasMaxLength(200)
                .HasColumnName("name");
            entity.Property(e => e.Price)
                .HasPrecision(10, 2)
                .HasColumnName("price");

            entity.HasOne(d => d.Category).WithMany(p => p.Services)
                .HasForeignKey(d => d.CategoryId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("fk_services_category");
        });

        modelBuilder.Entity<ServiceCategory>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("service_categories_pkey");

            entity.ToTable("service_categories");

            entity.HasIndex(e => e.Name, "service_categories_name_key").IsUnique();

            entity.Property(e => e.Id)
                .UseIdentityAlwaysColumn()
                .HasColumnName("id");
            entity.Property(e => e.Name)
                .HasMaxLength(100)
                .HasColumnName("name");
        });

        modelBuilder.Entity<Specialization>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("specializations_pkey");

            entity.ToTable("specializations");

            entity.HasIndex(e => e.Name, "specializations_name_key").IsUnique();

            entity.Property(e => e.Id)
                .UseIdentityAlwaysColumn()
                .HasColumnName("id");
            entity.Property(e => e.Description).HasColumnName("description");
            entity.Property(e => e.Name)
                .HasMaxLength(100)
                .HasColumnName("name");
        });

        modelBuilder.Entity<Species>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("species_pkey");

            entity.ToTable("species");

            entity.HasIndex(e => e.Name, "species_name_key").IsUnique();

            entity.Property(e => e.Id)
                .UseIdentityAlwaysColumn()
                .HasColumnName("id");
            entity.Property(e => e.Name)
                .HasMaxLength(100)
                .HasColumnName("name");
        });

        modelBuilder.Entity<Vaccination>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("vaccinations_pkey");

            entity.ToTable("vaccinations");

            entity.HasIndex(e => e.Description, "uq_vaccinations_description").IsUnique();

            entity.Property(e => e.Id)
                .UseIdentityAlwaysColumn()
                .HasColumnName("id");
            entity.Property(e => e.Description)
                .HasMaxLength(300)
                .HasColumnName("description");
            entity.Property(e => e.ValidityPeriodDays).HasColumnName("validity_period_days");
        });

        modelBuilder.Entity<Vet>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("vets_pkey");

            entity.ToTable("vets");

            entity.HasIndex(e => e.SpecializationId, "idx_vets_specialization");

            entity.Property(e => e.Id)
                .UseIdentityAlwaysColumn()
                .HasColumnName("id");
            entity.Property(e => e.Email)
                .HasMaxLength(100)
                .HasColumnName("email");
            entity.Property(e => e.FullName)
                .HasMaxLength(200)
                .HasColumnName("full_name");
            entity.Property(e => e.Phone)
                .HasMaxLength(30)
                .HasColumnName("phone");
            entity.Property(e => e.SpecializationId).HasColumnName("specialization_id");

            entity.HasOne(d => d.Specialization).WithMany(p => p.Vets)
                .HasForeignKey(d => d.SpecializationId)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("fk_vets_specialization");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
