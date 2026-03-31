using master_km.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace master_km.Parametrage
{
    public partial class frmCategorie1 : System.Web.UI.Page
    {
        BdMasterKMContext db = new BdMasterKMContext();
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                ChargerCategories();
            }
        }
        void ChargerCategories()
        {
            dgCategorie.DataSource = db.Categorie.ToList();
            dgCategorie.DataBind();
        }

        protected void btnAdd_Click(object sender, EventArgs e)
        {
            Categorie c = new Categorie();

            c.CodeCategorie = txtCode.Text;
            c.DesignationCategorie = txtDesignation.Text;

            db.Categorie.Add(c);
            db.SaveChanges();

            ChargerCategories();
        }

        protected void btnEdit_Click(object sender, EventArgs e)
        {
            int id = int.Parse(dgCategorie.SelectedRow.Cells[1].Text);

            Categorie c = db.Categorie.Find(id);

            if (c != null)
            {
                c.CodeCategorie = txtCode.Text;
                c.DesignationCategorie = txtDesignation.Text;

                db.SaveChanges();
            }

            ChargerCategories();
        }

        protected void btnDelete_Click(object sender, EventArgs e)
        {
            int id = int.Parse(dgCategorie.SelectedRow.Cells[1].Text);

            Categorie c = db.Categorie.Find(id);

            if (c != null)
            {
                db.Categorie.Remove(c);
                db.SaveChanges();
            }

            ChargerCategories();
        }

        protected void dgCategorie_SelectedIndexChanged(object sender, EventArgs e)
        {
            GridViewRow row = dgCategorie.SelectedRow;

            txtCode.Text = row.Cells[2].Text;
            txtDesignation.Text = row.Cells[3].Text;
        }
    }
}