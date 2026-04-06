using Microsoft.EntityFrameworkCore;
using PaymentManagment.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace PaymentManagment.Infrastucture.Data
{
    
        public class PaymentDbContext : DbContext
        {
            public PaymentDbContext(DbContextOptions<PaymentDbContext> options) : base(options) { }

            public DbSet<Payment> Payments { get; set; }
            public DbSet<Invoice> Invoices { get; set; }
            public DbSet<Refund> Refunds { get; set; }

            protected override void OnModelCreating(ModelBuilder modelBuilder)
            {
                modelBuilder.Entity<Payment>()
                    .HasOne(p => p.Invoice)
                    .WithOne(i => i.Payment)
                    .HasForeignKey<Invoice>(i => i.PaymentId);

                // Configure decimal precision/scale to avoid silent truncation warnings
                modelBuilder.Entity<Payment>()
                    .Property(p => p.Amount)
                    .HasPrecision(18, 2);

                modelBuilder.Entity<Refund>()
                    .HasOne(r => r.Payment)
                    .WithMany(p => p.Refunds)
                    .HasForeignKey(r => r.PaymentId);

                modelBuilder.Entity<Refund>()
                    .Property(r => r.Amount)
                    .HasPrecision(18, 2);
            }
        }
    }

