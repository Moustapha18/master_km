using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Web;

namespace master_km.Models
{
    public class BdMasterKMContext: DbContext
    {
        public BdMasterKMContext():base("PostgresConnection") { }
        public DbSet<Produit> Produit { get; set; }
        public DbSet<Categorie> Categorie { get; set; }
        public  DbSet<LigneCommande> LigneCommande { get; set; }
        public DbSet<Commande> Commande { get; set; }
        public DbSet<Client> Client { get; set; }       

    }
   
}