using System.ComponentModel.DataAnnotations;

namespace vuejs.DbEmploies
{
    public class Cinema
    {
        [Key]
        public int Id { get; set; }
        [Required, MaxLength(2000)]
        public string Name { get; set; }
        [Required, MaxLength(2000)]
        public string Role { get; set; }
        public string Photo { get; set; }
    }
}
