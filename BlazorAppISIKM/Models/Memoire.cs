using System.ComponentModel.DataAnnotations;

namespace BlazorAppISIKM.Models
{
    public class Memoire
    {
        [Key]
        public int IdM { get; set; }
        [Required, MaxLength(200)]
        public string LibelleM { get; set; }
        [Required, MaxLength(5000)]
        public string DescriptionM { get; set; }


    }
}
