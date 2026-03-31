using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Web;

namespace master_km.Models
{
    public class LigneCommande
    {
        [Key, Column(Order = 0)]
        public int IdCommande { get; set; }
        [Key, Column(Order = 1)]
        public int IdProduit { get; set; }
        public float qte { get; set; }
        public int pu { get; set; }

    }
}