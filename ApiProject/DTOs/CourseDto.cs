using ApiProject.Models;
using System.ComponentModel.DataAnnotations;

namespace ApiProject.DTOs
{
    public class CourseDto
    {
        [Required]
        public int CrsId { get; set; }
        [Required]
        public string CrsName { get; set; }
        [Required]
        public int? CrsDuration { get; set; }

    }
}
