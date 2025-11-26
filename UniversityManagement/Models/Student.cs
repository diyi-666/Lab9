using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace UniversityManagement.Models
{
    public class Student
    {
        public int ID { get; set; }

        [Required]
        [StringLength(50)]
        public string Name { get; set; }

        [StringLength(200)]
        public string Address { get; set; }

        // Foreign key
        public int CampusID { get; set; }

        // Navigation property
        [ForeignKey("CampusID")]
        public UniversityCampus Campus { get; set; }
    }
}