using System;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;
using AB.Permissions.Model.Entity.Models;

#nullable disable

namespace AB.Permissions.Model.Entity.Context
{
    public partial class permissionsContext : DbContext
    {
        public permissionsContext()
        {
        }

        public permissionsContext(DbContextOptions<permissionsContext> options)
            : base(options)
        {
        }

        public virtual DbSet<ugp_applications> ugp_applications { get; set; }
        public virtual DbSet<ugp_modules> ugp_modules { get; set; }
        public virtual DbSet<ugp_permissions> ugp_permissions { get; set; }
        public virtual DbSet<ugp_permissionsmembers> ugp_permissionsmembers { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                optionsBuilder.UseSqlServer(System.Configuration.ConfigurationManager.AppSettings["permissionsConnectionString"]);
            }
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<ugp_applications>(entity =>
            {
                entity.HasKey(e => e.applications_id);

                entity.Property(e => e.applications_name)
                    .IsRequired()
                    .HasMaxLength(128)
                    .IsUnicode(false);
            });

            modelBuilder.Entity<ugp_modules>(entity =>
            {
                entity.HasKey(e => e.modules_id);

                entity.Property(e => e.modules_name)
                    .IsRequired()
                    .HasMaxLength(128)
                    .IsUnicode(false);

                entity.HasOne(d => d.applications)
                    .WithMany(p => p.ugp_modules)
                    .HasForeignKey(d => d.applications_id)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_ugp_modules_ugp_applications");
            });

            modelBuilder.Entity<ugp_permissions>(entity =>
            {
                entity.HasKey(e => e.permissions_id);

                entity.Property(e => e.permissions_description).HasColumnType("text");

                entity.Property(e => e.permissions_name)
                    .IsRequired()
                    .HasMaxLength(128)
                    .IsUnicode(false);

                entity.HasOne(d => d.modules)
                    .WithMany(p => p.ugp_permissions)
                    .HasForeignKey(d => d.modules_id)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_ugp_permissions_ugp_modules");
            });

            modelBuilder.Entity<ugp_permissionsmembers>(entity =>
            {
                entity.HasKey(e => e.permissionsmembers_id);

                entity.Property(e => e.permissionsmembers_logusername)
                    .HasMaxLength(256)
                    .IsUnicode(false);

                entity.Property(e => e.permissionsmembers_notes).HasColumnType("text");

                entity.HasOne(d => d.permissions)
                    .WithMany(p => p.ugp_permissionsmembers)
                    .HasForeignKey(d => d.permissions_id)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_ugp_permissionsmembers_ugp_permissions");
            });

            OnModelCreatingPartial(modelBuilder);
        }

        partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
    }
}
