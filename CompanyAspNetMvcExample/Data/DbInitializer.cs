using CompanyAspNetMvcExample.Models;
using Microsoft.EntityFrameworkCore;

namespace CompanyAspNetMvcExample.Data
{
	public class DbInitializer
	{
		private readonly ModelBuilder _modelBuilder;

		public DbInitializer(ModelBuilder modelBuilder)
		{
			_modelBuilder = modelBuilder;
		}

		public void Seed()
		{
			_modelBuilder.Entity<Note>(x =>
			{
				x.HasData(new Note
				{
					//Id = 1,
					//Name = "Mobile Phones 2",
					//Description = "SmartPhones 2"
				});
				x.HasData(new Note
				{
					
				});
			});
		}
	}
}
