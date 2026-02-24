using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace cbe_backend_2.Models;

public partial class CbeDbContext : DbContext
{
    public CbeDbContext()
    {
    }

    public CbeDbContext(DbContextOptions<CbeDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<CbesTopic> CbesTopics { get; set; }

    public virtual DbSet<CbesWeight> CbesWeights { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Data Source=(localdb)\\MSSQLLocalDB;Initial Catalog=CBE_DB;TrustServerCertificate=True;Integrated Security=True");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<CbesWeight>(entity =>
        {
            entity.HasOne(d => d.CbesTopic).WithMany(p => p.CbesWeights).HasConstraintName("FK_CBEsWeight_CBEsTopic");

            entity.HasOne(d => d.HeaderCbesWeight).WithMany(p => p.InverseHeaderCbesWeight).HasConstraintName("FK_CBEsWeight_CBEsWeight");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
