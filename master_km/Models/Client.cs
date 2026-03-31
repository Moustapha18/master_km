using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace master_km.Models
{
    public class Client
    {
        [Key]
        public int IdClient { get; set; }
        [Required,MaxLength(160)]
        public string NomPrenomClient { get; set; }
        [Required,MaxLength(80)]
        public string EmailClient {  get; set; }
        [Required,MaxLength(20)]
        public string TelephoneClient { get; set; }
        [MaxLength(300)]
        public string AdresseClient {  get; set; }

        public virtual ICollection<Commande> Commande {  get; set; }

    }
}