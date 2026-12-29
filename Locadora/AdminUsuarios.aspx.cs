using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data.OleDb;

namespace Locadora
{
    public partial class AdminUsuarios : System.Web.UI.Page
    {
        string stringconexao = @"Provider=Microsoft.Jet.OleDb.4.0;Data Source=" + Conexao.caminhoBanco;    

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                CarregarGrid();
            }
        }

        protected void CarregarGrid()
        {
            OleDbConnection conexao = new OleDbConnection(stringconexao);
            try
            {
                conexao.Open();
                string sql = "SELECT login, senha FROM Usuarios";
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

        protected void DataGrid1_DeleteCommand(object source, DataGridCommandEventArgs e)
        {
            txtUsuario.Text = e.Item.Cells[1].Text.ToString();
            txtSenha.Text = e.Item.Cells[2].Text.ToString();
        }

        protected void btSalvar_Click(object sender, EventArgs e)
        {
            string usuario = txtUsuario.Text.Trim();
            string senha = txtSenha.Text.Trim();

            if (String.IsNullOrEmpty(senha) || String.IsNullOrEmpty(senha))
            {
                Response.Write("<script>alert('Dados não informados');</script>");
                return;
            }

            OleDbConnection conexao = new OleDbConnection(stringconexao);
            try
            {
                conexao.Open();

                string sql = "SELECT usuarioId FROM Usuarios WHERE login = '" + usuario + "'"; // VERIFICA SE O USUÁRIO JÁ ESTÁ CADASTRADO
                OleDbCommand cmdPesquisa = new OleDbCommand(sql, conexao);

                int usuarioId = Convert.ToInt32(cmdPesquisa.ExecuteScalar());

                sql = "SELECT MAX(usuarioId) FROM Usuarios"; // VERIFICA O ULTIMO USUARIOID
                OleDbCommand cmdPesquisaId = new OleDbCommand(sql, conexao);

                int ultimoId = Convert.ToInt32(cmdPesquisaId.ExecuteScalar());


                if (usuarioId == 0) // SE O USUARIO NÃO ESTIVER CADASTRADO CRIA UM INSERT, SENÃO CRIA UM UPDATE
                    sql = "INSERT INTO Usuarios (usuarioId, login, senha) VALUES (" + (ultimoId + 1) + ", '" + usuario + "', '" + senha + "')";
                else
                    sql = "UPDATE Usuarios SET senha = '" + senha + "' WHERE usuarioId = " + usuarioId;

                OleDbCommand comando = new OleDbCommand(sql, conexao);

                comando.ExecuteNonQuery();
                conexao.Close();

                txtUsuario.Text = "";
                txtSenha.Text = "";

                Response.Write("<script>alert('Usuário salvo com sucesso');</script>");
            }
            catch (Exception erro)
            {
                conexao.Close();
                Response.Write("<script>alert('Erro ao salvar o usuário: " + erro.Message + "');</script>");
            }

            CarregarGrid();
        }

        protected void btApagar_Click(object sender, EventArgs e)
        {
            string usuario = txtUsuario.Text.Trim();

            if (String.IsNullOrEmpty(usuario))
            {
                Response.Write("<script>alert('Usuário não informado');</script>");
                return;
            }

            OleDbConnection conexao = new OleDbConnection(stringconexao);
            try
            {
                string sql = "DELETE FROM usuario WHERE login = " + usuario;
                OleDbCommand comando = new OleDbCommand(sql, conexao);
                comando.ExecuteNonQuery();

                conexao.Close();

                Response.Write("<script>alert('Usuario apagado com sucesso');</script>");
            }
            catch (Exception erro)
            {
                conexao.Close();
                Response.Write("<script>alert('Erro ao apagar o usuario: " + erro.Message + "');</script>");
            }

            CarregarGrid();
        }
    }
}