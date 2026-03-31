using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace master_km.Models
{
    public class Categorie
    {
        [Key]
        public int IdCategorie { get; set; }
        [Required, MaxLength(10)]
        public string CodeCategorie { get; set; }
        [Required, MaxLength(200)]
        public string DesignationCategorie { get; set; }

        public virtual ICollection<Produit> Produit { get; set; }   
        
    }
}