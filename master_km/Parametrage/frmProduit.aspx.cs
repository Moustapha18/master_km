using master_km.Models;
using System;
using System.Collections.Generic;
using System.Data.Entity.Core.Common.CommandTrees.ExpressionBuilder;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace master_km.Parametrage
{
    public partial class frmProduit : System.Web.UI.Page
    {
        BdMasterKMContext db = new BdMasterKMContext();
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                ChargerProduits();
            }

        }

        void ChargerProduits()
        {
            dgProduit.DataSource = db.Produit.ToList();
            dgProduit.DataBind();
        }

        protected void Button1_Click(object sender, EventArgs e)
        {
            Produit p = new Produit();

            p.CodeProduit = txtCode.Text;
            p.DescriptionProduit = txtDescription.Text;
            p.TypeProduit = txtType.Text;
            p.PrixProduit = float.Parse(txtPrix.Text);

            db.Produit.Add(p);
            db.SaveChanges();

            ChargerProduits();
        }

        protected void btnEdit_Click(object sender, EventArgs e)
        {
            int id = int.Parse(dgProduit.SelectedRow.Cells[1].Text);

            Produit p = db.Produit.Find(id);

            if (p != null)
            {
                p.DescriptionProduit = txtDescription.Text;
                p.TypeProduit = txtType.Text;
                p.PrixProduit = float.Parse(txtPrix.Text);

                db.SaveChanges();
            }
            ChargerProduits();
        }

        protected void btnDelete_Click(object sender, EventArgs e)
        {
            int id = int.Parse(dgProduit.SelectedRow.Cells[1].Text);

            Produit p = db.Produit.Find(id);

            if (p != null)
            {
                db.Produit.Remove(p);
                db.SaveChanges();
            }

            ChargerProduits();
        
    }

        protected void dgProduit_SelectedIndexChanged(object sender, EventArgs e)
        {
            // Récupère la ligne sélectionnée
            GridViewRow row = dgProduit.SelectedRow;

            if (row != null)
            {
                // Assigne les valeurs des cellules aux TextBox
                // Attention : index des cellules selon l'ordre dans le GridView
                txtCode.Text = row.Cells[2].Text; // CodeProduit
                txtDescription.Text = row.Cells[3].Text; // DescriptionProduit
                txtType.Text = row.Cells[4].Text; // TypeProduit
                txtPrix.Text = row.Cells[5].Text; // PrixProduit
            }
        }
    }
    
}