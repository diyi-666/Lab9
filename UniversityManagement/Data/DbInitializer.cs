using Microsoft.EntityFrameworkCore;
using UniversityManagement.Models;

namespace UniversityManagement.Data
{
    public static class DbInitializer
    {
        public static void Initialize(ApplicationDbContext context)
        {
            // Ensure database is created
            context.Database.EnsureCreated();

            // Look for any students or campuses
            if (context.UniversityCampuses.Any() || context.Students.Any())
            {
                return;   // DB has been seeded
            }

            var campuses = new UniversityCampus[]
            {
                new UniversityCampus { Name = "Main Campus" },
                new UniversityCampus { Name = "North Campus" },
                new UniversityCampus { Name = "South Campus" },
                new UniversityCampus { Name = "Downtown Campus" }
            };

            foreach (var campus in campuses)
            {
                context.UniversityCampuses.Add(campus);
            }
            context.SaveChanges();

            var students = new Student[]
            {
                new Student { Name = "John Smith", Address = "123 Main St", CampusID = 1 },
                new Student { Name = "Jane Doe", Address = "456 Oak Ave", CampusID = 1 },
                new Student { Name = "Bob Johnson", Address = "789 Pine Rd", CampusID = 2 },
                new Student { Name = "Alice Brown", Address = "321 Elm St", CampusID = 2 },
                new Student { Name = "Charlie Wilson", Address = "654 Maple Dr", CampusID = 3 },
                new Student { Name = "Diana Lee", Address = "987 Cedar Ln", CampusID = 3 },
                new Student { Name = "Edward Davis", Address = "147 Birch Way", CampusID = 4 },
                new Student { Name = "Fiona Miller", Address = "258 Spruce Ct", CampusID = 4 },
                new Student { Name = "George Taylor", Address = "369 Willow Ave", CampusID = 1 },
                new Student { Name = "Helen White", Address = "741 Aspen St", CampusID = 2 }
            };

            foreach (var student in students)
            {
                context.Students.Add(student);
            }
            context.SaveChanges();
        }
    }
}