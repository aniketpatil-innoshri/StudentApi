using System.ComponentModel.DataAnnotations;

namespace StudentApi.Models
{
    // This class represents the structure of the Student entity in the database
    public class Student
    {
        [Key] // Marks Id as the primary key
        public int Id { get; set; }


        [Required] // Makes Name a required field
        public string Name { get; set; }


        [Required] // Makes Course a required field
        public string Course { get; set; }

        [Required]
        public int Fees { get; set; }
    }
}
