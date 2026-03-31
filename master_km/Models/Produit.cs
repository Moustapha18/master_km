using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Web;

namespace master_km.Models
{
    public class Produit
    {
        [Key]
        public int Id { get; set; }
        [Required, MaxLength(10)]
        public string CodeProduit { get; set; }
        [Required, MaxLength(1000)]
        public string DescriptionProduit { get; set; }
        [Required, MaxLength(100)]
        public string TypeProduit { get; set; }
        [Required]
        public float PrixProduit { get; set; }
        public int? IdCategorie { get; set; }
        [ForeignKey("IdCategorie")]
        public virtual Categorie Categorie { get; set; }

    }

}