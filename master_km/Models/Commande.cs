using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Web;

namespace master_km.Models
{
    public class Commande
    {
        [Key]
        public int IdCommande { get; set; }
       
        public DateTime? DateCommande { get; set; }
       
        public int IdClient { get; set; }
        [ForeignKey("IdClient")]
        public virtual Client Client { get; set; }
       
    }
}