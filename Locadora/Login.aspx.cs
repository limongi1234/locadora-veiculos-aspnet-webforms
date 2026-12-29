using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data.OleDb;

namespace Locadora
{
    public partial class Login : System.Web.UI.Page
    {
        string stringconexao = @"Provider=Microsoft.Jet.OleDb.4.0;Data Source=" + Conexao.caminhoBanco;   

        protected void Page_Load(object sender, EventArgs e)
        {
           
        }

        protected void btnentrar_Click(object sender, EventArgs e)
        {
            OleDbConnection conexao = new OleDbConnection(stringconexao);

            try
            {
                conexao.Open();

                string sql = "SELECT senha, login FROM usuarios WHERE login = '" + txtlogin.Text.ToUpper().Trim() + "'";

                OleDbCommand comando;

                string senhabanco = "";
                string usuariosbanco = "";

                comando = new OleDbCommand(sql, conexao);
                OleDbDataReader dr;
                dr = comando.ExecuteReader();

                if (!dr.HasRows)
                {
                    Response.Write("<script>alert('Usuário não cadastrado');</script>");
                    return;
                }

                dr.Read();

                senhabanco = dr["senha"].ToString().Trim();
                usuariosbanco = dr["login"].ToString().Trim();

                conexao.Close();

                if (txtsenha.Text.Equals(senhabanco))
                {
                    Response.Redirect("Menu.aspx?userName=" + usuariosbanco);
                }
                else
                {
                    Response.Write("<script>alert('Senha inválida');</script>");
                }
            }
            catch (Exception erro)
            {
                conexao.Close();
                Response.Write("<script>alert('Erro ao pesquisar o usuário: " + erro.Message +"');</script>");
            
            }
        }

        protected void lbcadastreseaqui_Click(object sender, EventArgs e)
        {
            Response.Redirect("Cliente.aspx");
        }
    }
}