using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data.OleDb;

namespace Locadora
{
    public partial class Relatorio : System.Web.UI.Page
    {
        string stringconexao = @"Provider=Microsoft.Jet.OleDb.4.0;Data Source=" + Conexao.caminhoBanco;

        protected void Page_Load(object sender, EventArgs e)
        {
            carregaGrid();
        }

        protected void carregaGrid()
        {
            OleDbConnection conexao = new OleDbConnection(stringconexao);
            try
            {
                conexao.Open();
                string sql = "SELECT * FROM Dados";
                OleDbCommand comando;
                comando = new OleDbCommand(sql, conexao);
                OleDbDataReader dr = comando.ExecuteReader();


                DataGrid1.DataSource = dr;
                DataGrid1.DataBind();

                conexao.Close();
            }
            catch (Exception erro)
            {

            }
        }
    }
}