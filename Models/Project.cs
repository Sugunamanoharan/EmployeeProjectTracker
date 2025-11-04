using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace EmployeeProjectManagement.Models
{
    public class Project
    {
        public int ProjectId { get; set; }

        [Required]
        public string Name { get; set; } = string.Empty;

        public string Description { get; set; } = string.Empty;

        public DateTime StartDate { get; set; }

        public DateTime? EndDate { get; set; }

        public List<Assignment>? Assignments { get; set; }
    }
}
