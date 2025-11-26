using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace UniversityManagement.Models
{
    public class UniversityCampus
    {
        public int ID { get; set; }

        [Required]
        [StringLength(100)]
        public string Name { get; set; }

        // Navigation property
        public ICollection<Student> Students { get; set; }
    }
}