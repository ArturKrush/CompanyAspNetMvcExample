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
            // Фіксуємо дату, щоб дані були однаковими при кожному перестворенні БД
            var initialDate = new DateTime(2026, 1, 31, 12, 0, 0, DateTimeKind.Utc);

            // Заповнення таблиці Employee
            _modelBuilder.Entity<Employee>(x =>
            {
                x.HasData(new Employee
                {
                    Id = 1,
                    Name = "Olexander Petrenko",
                    Address = "Kyiv, vul. Vokzalna, 5",
                    CreatedAt = initialDate,
                    UpdatedAt = initialDate
                });
                x.HasData(new Employee
                {
                    Id = 2,
                    Name = "Daryna Pavlenko",
                    Address = "Odesa, vul. Privozna 5",
                    CreatedAt = initialDate,
                    UpdatedAt = initialDate
                });
            });

            //Заповнення таблиці Note
            _modelBuilder.Entity<Note>(x =>
            {
                x.HasData(new Note
                {
                    Id = 1,
                    Title = "Welcome Note",
                    Text = "Hello world.",
                    AuthorId = 1,
                    CreatedAt = initialDate,
                    UpdatedAt = initialDate
                });
                x.HasData(new Note
                {
                    Id = 2,
                    Title = "Reminder for yesterday",
                    Text = "To call to friend.",
                    AuthorId = 2,
                    CreatedAt = initialDate,
                    UpdatedAt = initialDate
                });
                x.HasData(new Note
                {
                    Id = 3,
                    Title = "Meeting friend on the railway station.",
                    Text = "Train 5 at 14:20 on Monday.",
                    AuthorId = 2,
                    CreatedAt = initialDate,
                    UpdatedAt = initialDate
                });
            });

            // Заповнення таблиці Tag
            _modelBuilder.Entity<Tag>(x =>
            {
                x.HasData(new Tag
                {
                    Id = 1,
                    Name = "#GreatingService",
                    CreatedAt = initialDate,
                    UpdatedAt = initialDate
                });
                x.HasData(new Tag
                {
                    Id = 2,
                    Name = "#NewContacts",
                    CreatedAt = initialDate,
                    UpdatedAt = initialDate
                });
                x.HasData(new Tag
                {
                    Id = 3,
                    Name = "#Reminder",
                    CreatedAt = initialDate,
                    UpdatedAt = initialDate
                });
                x.HasData(new Tag
                {
                    Id = 4,
                    Name = "#Friends",
                    CreatedAt = initialDate,
                    UpdatedAt = initialDate
                });
            });

            // Заповнення таблиці NoteTags
            _modelBuilder.Entity<NoteTags>().HasData(
                new NoteTags { NoteId = 1, TagId = 1 },
                new NoteTags { NoteId = 1, TagId = 2 },
                new NoteTags { NoteId = 2, TagId = 3 },
                new NoteTags { NoteId = 2, TagId = 4 },
                new NoteTags { NoteId = 3, TagId = 3 },
                new NoteTags { NoteId = 3, TagId = 4 }
                );
        }
	}
}
