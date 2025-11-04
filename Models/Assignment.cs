using System.ComponentModel.DataAnnotations;

namespace EmployeeProjectManagement.Models
{
    public class Assignment
    {
        [Key]
        public int AssignmentId { get; set; }

        [Required]
        public int EmployeeId { get; set; }
        public Employee? Employee { get; set; }   

        [Required]
        public int ProjectId { get; set; }
        public Project? Project { get; set; }     

        [Required]
        public string Role { get; set; } = string.Empty; 

        [Required]
        public int Hours { get; set; }

        [Required]
        public DateTime AssignedDate { get; set; } = DateTime.Now;
    }
}
