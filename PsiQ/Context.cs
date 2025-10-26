using System;
using PsiQ.Models;
using Microsoft.EntityFrameworkCore;

namespace PsiQ.Data
{

	public class Context : DbContext
	{

		public DbSet<Agendamento>Agendamentos { get; set; }
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Server=(localdb)\\MSSQLLocalDB;Database=PsiQDB;Trusted_Connection=True;");
        }

	}
}