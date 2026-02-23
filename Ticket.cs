using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace ORMTask1.Models;

public partial class ReservationDbContext : DbContext
{
    public ReservationDbContext()
    {
    }

    public ReservationDbContext(DbContextOptions<ReservationDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Airplane> Airplanes { get; set; }

    public virtual DbSet<AirplaneConfiguration> AirplaneConfigurations { get; set; }

    public virtual DbSet<Airport> Airports { get; set; }

    public virtual DbSet<Cabin> Cabins { get; set; }

    public virtual DbSet<Company> Companies { get; set; }

    public virtual DbSet<Flight> Flights { get; set; }

    public virtual DbSet<FlightPilot> FlightPilots { get; set; }

    public virtual DbSet<Passanger> Passangers { get; set; }

    public virtual DbSet<Pilot> Pilots { get; set; }

    public virtual DbSet<Route> Routes { get; set; }

    public virtual DbSet<Seat> Seats { get; set; }

    public virtual DbSet<Ticket> Tickets { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Data Source=DESKTOP-0D7H581;Initial Catalog=ReservationDB;Integrated Security=True;TrustServerCertificate=True;Encrypt=True");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Airplane>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Airplane__3214EC07C1605583");

            entity.Property(e => e.Manufacturer)
                .HasMaxLength(50)
                .HasDefaultValue("No Manufacturer");
            entity.Property(e => e.Model)
                .HasMaxLength(100)
                .HasDefaultValue("No Model");
            entity.Property(e => e.Name)
                .HasMaxLength(50)
                .HasDefaultValue("No Name");
            entity.Property(e => e.TailNumber)
                .HasMaxLength(100)
                .HasDefaultValue("No Tail Number");

            entity.HasOne(d => d.Company).WithMany(p => p.Airplanes)
                .HasForeignKey(d => d.CompanyId)
                .HasConstraintName("FK_CompanyId");
        });

        modelBuilder.Entity<AirplaneConfiguration>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Airplane__3214EC077241CAEC");

            entity.HasOne(d => d.Airplane).WithMany(p => p.AirplaneConfigurations)
                .HasForeignKey(d => d.AirplaneId)
                .HasConstraintName("FK_AirplaneId");

            entity.HasOne(d => d.Cabin).WithMany(p => p.AirplaneConfigurations)
                .HasForeignKey(d => d.CabinId)
                .HasConstraintName("FK_CabinId2");
        });

        modelBuilder.Entity<Airport>(entity =>
        {
            entity.HasKey(e => e.IataCode).HasName("PK__Airports__2DF559710F6E2085");

            entity.Property(e => e.IataCode)
                .HasMaxLength(3)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("IATA_Code");
            entity.Property(e => e.City).HasMaxLength(50);
            entity.Property(e => e.Country).HasMaxLength(50);
            entity.Property(e => e.Name).HasMaxLength(100);
        });

        modelBuilder.Entity<Cabin>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Cabins__3214EC07F1123B40");

            entity.Property(e => e.BaggageLimit).HasDefaultValue(30);
            entity.Property(e => e.Name).HasMaxLength(50);
        });

        modelBuilder.Entity<Company>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Companie__3214EC07EFCAE90D");

            entity.Property(e => e.IataCode)
                .HasMaxLength(30)
                .HasDefaultValue("No IATA_Code")
                .HasColumnName("IATA_Code");
            entity.Property(e => e.Name)
                .HasMaxLength(50)
                .HasDefaultValue("No Name");
        });

        modelBuilder.Entity<Flight>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Flights__3214EC07C57D2B79");

            entity.Property(e => e.ArrivalTime).HasColumnType("datetime");
            entity.Property(e => e.DepartureTime).HasColumnType("datetime");

            entity.HasOne(d => d.Airplane).WithMany(p => p.Flights)
                .HasForeignKey(d => d.AirplaneId)
                .HasConstraintName("FK_AirplaneId2");

            entity.HasOne(d => d.Route).WithMany(p => p.Flights)
                .HasForeignKey(d => d.RouteId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_RouteId5");
        });

        modelBuilder.Entity<FlightPilot>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__FlightPi__3214EC079B4489E6");

            entity.Property(e => e.Role).HasMaxLength(30);

            entity.HasOne(d => d.Flight).WithMany(p => p.FlightPilots)
                .HasForeignKey(d => d.FlightId)
                .HasConstraintName("FK_FlightId3");

            entity.HasOne(d => d.Pilot).WithMany(p => p.FlightPilots)
                .HasForeignKey(d => d.PilotId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_PilotId");
        });

        modelBuilder.Entity<Passanger>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Passange__3214EC0734728B67");

            entity.HasIndex(e => e.Password, "UQ__Passange__87909B158AA3C7D9").IsUnique();

            entity.Property(e => e.FirstName)
                .HasMaxLength(50)
                .HasDefaultValue("No Firstname");
            entity.Property(e => e.Gender)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.LastName)
                .HasMaxLength(50)
                .HasDefaultValue("No Lastname");
            entity.Property(e => e.Password).HasMaxLength(50);
            entity.Property(e => e.Phone)
                .HasMaxLength(50)
                .HasDefaultValue("Can not find phone");
        });

        modelBuilder.Entity<Pilot>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Pilots__3214EC07C5BAB9AB");

            entity.Property(e => e.FirstName)
                .HasMaxLength(50)
                .HasDefaultValue("No Firstname");
            entity.Property(e => e.LastName)
                .HasMaxLength(50)
                .HasDefaultValue("No Lastname");
            entity.Property(e => e.Rank)
                .HasMaxLength(50)
                .HasDefaultValue("Junior");
            entity.Property(e => e.Salary)
                .HasDefaultValue(2500.50m)
                .HasColumnType("money");

            entity.HasOne(d => d.Company).WithMany(p => p.Pilots)
                .HasForeignKey(d => d.CompanyId)
                .HasConstraintName("FK_CompanyId4");

            entity.HasOne(d => d.Route).WithMany(p => p.Pilots)
                .HasForeignKey(d => d.RouteId)
                .HasConstraintName("FK_RouteId");
        });

        modelBuilder.Entity<Route>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Routes__3214EC07014E1F05");

            entity.Property(e => e.FromAirportIata)
                .HasMaxLength(3)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("FromAirportIATA");
            entity.Property(e => e.ToAirportIata)
                .HasMaxLength(3)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("ToAirportIATA");

            entity.HasOne(d => d.Company).WithMany(p => p.Routes)
                .HasForeignKey(d => d.CompanyId)
                .HasConstraintName("FK_CompanyId3");

            entity.HasOne(d => d.FromAirportIataNavigation).WithMany(p => p.RouteFromAirportIataNavigations)
                .HasForeignKey(d => d.FromAirportIata)
                .HasConstraintName("FK_FromAirport");

            entity.HasOne(d => d.ToAirportIataNavigation).WithMany(p => p.RouteToAirportIataNavigations)
                .HasForeignKey(d => d.ToAirportIata)
                .HasConstraintName("FK_ToAirport");
        });

        modelBuilder.Entity<Seat>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Seats__3214EC075EA52425");

            entity.Property(e => e.LocationType).HasMaxLength(15);
            entity.Property(e => e.SeatNumber).HasMaxLength(5);

            entity.HasOne(d => d.Airplane).WithMany(p => p.Seats)
                .HasForeignKey(d => d.AirplaneId)
                .HasConstraintName("FK_SeatAirplane");

            entity.HasOne(d => d.Cabin).WithMany(p => p.Seats)
                .HasForeignKey(d => d.CabinId)
                .HasConstraintName("FK_CabinId");
        });

        modelBuilder.Entity<Ticket>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Tickets__3214EC0773B65611");

            entity.Property(e => e.Price).HasColumnType("money");
            entity.Property(e => e.PurchaseDate).HasColumnType("datetime");

            entity.HasOne(d => d.Cabin).WithMany(p => p.Tickets)
                .HasForeignKey(d => d.CabinId)
                .HasConstraintName("FK_CabinId3");

            entity.HasOne(d => d.Flight).WithMany(p => p.Tickets)
                .HasForeignKey(d => d.FlightId)
                .HasConstraintName("FK_FlightId");

            entity.HasOne(d => d.Passanger).WithMany(p => p.Tickets)
                .HasForeignKey(d => d.PassangerId)
                .HasConstraintName("FK_PassangerId");

            entity.HasOne(d => d.SeatNumber).WithMany(p => p.Tickets)
                .HasForeignKey(d => d.SeatNumberId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_SeatId");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
