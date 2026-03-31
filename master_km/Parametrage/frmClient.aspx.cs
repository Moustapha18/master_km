using master_km.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Sockets;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace master_km.Parametrage
{
    public partial class frmCategorie : System.Web.UI.Page
    {
        BdMasterKMContext db = new BdMasterKMContext();
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                ChargerClients();
            }

        }
        void ChargerClients()
        {
            dgClient.DataSource = db.Client.ToList();
            dgClient.DataBind();
        }

        protected void GridView1_SelectedIndexChanged(object sender, EventArgs e)
        {
            GridViewRow row = dgClient.SelectedRow;

            txtNom.Text = row.Cells[2].Text;
            txtEmail.Text = row.Cells[3].Text;
            txtTelephone.Text = row.Cells[4].Text;
            txtAdresse.Text = row.Cells[5].Text;
        }

        protected void btnAdd_Click(object sender, EventArgs e)
        {
            Client c = new Client();

            c.NomPrenomClient = txtNom.Text;
            c.EmailClient = txtEmail.Text;
            c.TelephoneClient = txtTelephone.Text;
            c.AdresseClient = txtAdresse.Text;

            db.Client.Add(c);
            db.SaveChanges();

            ChargerClients();
        }

        protected void btnEdit_Click(object sender, EventArgs e)
        {
            int id = int.Parse(dgClient.SelectedRow.Cells[1].Text);

            Client c = db.Client.Find(id);

            if (c != null)
            {
                c.NomPrenomClient = txtNom.Text;
                c.EmailClient = txtEmail.Text;
                c.TelephoneClient = txtTelephone.Text;
                c.AdresseClient = txtAdresse.Text;

                db.SaveChanges();
            }

            ChargerClients();
        }

        protected void btnDelete_Click(object sender, EventArgs e)
        {
            int id = int.Parse(dgClient.SelectedRow.Cells[1].Text);

            Client c = db.Client.Find(id);

            if (c != null)
            {
                db.Client.Remove(c);
                db.SaveChanges();
            }

            ChargerClients();
        }
    }
}