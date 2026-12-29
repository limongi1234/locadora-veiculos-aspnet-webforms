using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Locadora
{
    public partial class Menu : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                lblnome.Text = Request.QueryString["userName"];
            }
        }

        protected void btHome_Click(object sender, EventArgs e)
        {
            Response.Redirect("Home.aspx?userName=" + lblnome.Text);
        }

        protected void btCliente_Click(object sender, EventArgs e)
        {
            Response.Redirect("Cliente.aspx");
        }

        protected void btLocacao_Click(object sender, EventArgs e)
        {
            Response.Redirect("Locacao.aspx");
        }

        protected void btLogin_Click(object sender, EventArgs e)
        {
            Response.Redirect("Login.aspx");
        }

        protected void btRelatorio_Click(object sender, EventArgs e)
        {
            Response.Redirect("Relatorio.aspx");
        }

        protected void btAdminUsuarios_Click(object sender, EventArgs e)
        {
            Response.Redirect("AdminUsuarios.aspx");
        }
    }
}