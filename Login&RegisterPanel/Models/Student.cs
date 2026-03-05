using System.ComponentModel.DataAnnotations;

namespace Login_RegisterPanel.Models
{
    public class Student
    {
        [Key]
        public int Id { get; set; }
        public string Name { get; set; }
        public int Age { get; set; }
        public string Class { get; set; }
        public string Subject { get; set; }
        public string Mark { get; set; }
        public string School { get; set; }
    }
}
