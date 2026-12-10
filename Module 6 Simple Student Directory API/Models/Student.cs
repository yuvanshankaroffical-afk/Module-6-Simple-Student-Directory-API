using System.ComponentModel.DataAnnotations;


namespace Module_6_Simple_Student_Directory_API.Models
{
    public class Student
    {
        [Required]
        [Key]
        public int Id { get; set; }

        [Required]
        [MaxLength(50)]
        public required string Name { get; set; }

        [Required]
        [MaxLength(50)]
        public required string Department { get; set; }
    }
}
