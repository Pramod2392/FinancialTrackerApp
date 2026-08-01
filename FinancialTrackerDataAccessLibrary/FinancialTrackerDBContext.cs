using System;
using System.Collections.Generic;
using FinancialTrackerDataAccessLibrary.ModelConfigurations;
using FinancialTrackerDataAccessLibrary.Models;
using Microsoft.EntityFrameworkCore;

namespace FinancialTrackerDataAccessLibrary;

public partial class FinancialTrackerDBContext : DbContext
{
    public FinancialTrackerDBContext()
    {
    }

    public FinancialTrackerDBContext(DbContextOptions<FinancialTrackerDBContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Credit> Credits { get; set; }

    public virtual DbSet<Debit> Debits { get; set; }

    public virtual DbSet<Mexpense> Mexpenses { get; set; }

    public virtual DbSet<Mincome> Mincomes { get; set; }

    public virtual DbSet<Minvestment> Minvestments { get; set; }

    public virtual DbSet<MinvestmentType> MinvestmentTypes { get; set; }

    public virtual DbSet<MsubExpense> MsubExpenses { get; set; }

    public virtual DbSet<MsubIncome> MsubIncomes { get; set; }

    public virtual DbSet<Saving> Savings { get; set; }

    //protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        //=> optionsBuilder.UseSqlServer("Data Source=localhost,1433;User ID=sa;Password=sa123;Database=FinancialTrackerDB;Connect Timeout=30;Encrypt=True;Trust Server Certificate=True;Application Intent=ReadWrite;Multi Subnet Failover=False;Command Timeout=30;");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {        
        modelBuilder.ApplyConfiguration(new CreditConfiguration());        
        modelBuilder.ApplyConfiguration(new DebitConfiguration());
        modelBuilder.ApplyConfiguration(new MexpenseConfiguration());
        modelBuilder.ApplyConfiguration(new MincomeConfiguration());        
        modelBuilder.ApplyConfiguration(new MinvestmentConfiguration());
        modelBuilder.ApplyConfiguration(new MinvestmentTypeConfiguration());
        modelBuilder.ApplyConfiguration(new MsubExpenseConfiguration());
        modelBuilder.ApplyConfiguration(new MsubIncomeConfiguration());
        modelBuilder.ApplyConfiguration(new SavingConfiguration());

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
