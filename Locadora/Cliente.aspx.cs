using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data.OleDb;

namespace Locadora
{
    public partial class Cliente : System.Web.UI.Page
    {
        string stringconexao = @"Provider=Microsoft.Jet.OleDb.4.0;Data Source=" + Conexao.caminhoBanco;


        protected void Page_Load(object sender, EventArgs e)
        {
            carregaGrid("");
        }

        protected void carregaGrid(string condicao)
        {
            OleDbConnection conexao = new OleDbConnection(stringconexao);
            try
            {
                conexao.Open();
                string sql = "SELECT * FROM Dados " + condicao;
                OleDbCommand comando;
                comando = new OleDbCommand(sql, conexao);
                OleDbDataReader dr = comando.ExecuteReader();

                DataGrid1.DataSource = dr;
                DataGrid1.DataBind();

                if (dr.HasRows == false)
                    Response.Write("<script>alert('Cliente não encontrado');</script>");

                conexao.Close();
            }
            catch (Exception erro)
            {

            }
        }

        protected void btnsalvar_Click(object sender, EventArgs e)
        {
            string cpf = txtcpf.Text.Trim();

            if(String.IsNullOrEmpty(cpf))
            {
                Response.Write("<script>alert('Cpf não informado');</script>");
                return;
            }

            OleDbConnection conexao = new OleDbConnection(stringconexao);
            try
            {
                conexao.Open();

                string sql = "SELECT COUNT(*) FROM Dados WHERE cpf = " + cpf; // VERIFICA SE O CLIENTE JÁ ESTÁ CADASTRADO
                OleDbCommand cmdPesquisa = new OleDbCommand(sql, conexao);

                int qtd = Convert.ToInt32(cmdPesquisa.ExecuteScalar());

                if (qtd == 0) // SE O CLIENTE NÃO ESTIVER CADASTRADO CRIA UM INSERT, SENÃO CRIA UM UPDATE
                    sql = "INSERT INTO Dados(Nome, Endereço, Telefone, CPF, Rg, Email) VALUES ('"
                        + txtnome.Text.Trim() + "','" + txtendereco.Text.Trim() + "','" + txttelefone.Text.Trim() + "',"
                        + txtcpf.Text.Trim() + ",'" + txtrg.Text.Trim() + "','" + txtemail.Text.Trim() + "')";
                else
                    sql = "UPDATE DADOS SET nome = '" + txtnome.Text.Trim() + "', Endereço = '" + txtendereco.Text.Trim() + "', Telefone = '"
                        + txttelefone.Text.Trim() + "' , Rg = '" + txtrg.Text.Trim() + "', Email = '" + txtemail.Text.Trim() + "' WHERE cpf = " + txtcpf.Text.Trim();

                OleDbCommand comando = new OleDbCommand(sql, conexao);
                    
                comando.ExecuteNonQuery();
                conexao.Close();

                txtnome.Text = "";
                txtendereco.Text = "";
                txttelefone.Text = "";
                txtcpf.Text = "";
                txtrg.Text = "";
                txtemail.Text = "";
                   
                Response.Write("<script>alert('Cliente salvo com sucesso');</script>");
            }
            catch (Exception erro)
            {
                conexao.Close();
                Response.Write("<script>alert('Erro ao salvar o Cliente: " + erro.Message + "');</script>");
            }

            carregaGrid("");
        }
        
        
        protected void btnpesquisar_Click(object sender, EventArgs e)
        {
            string textoPesquisa = "";
            if (ddPesquisa.SelectedItem.Value == "Todos")
                textoPesquisa = "";
            else if (ddPesquisa.SelectedItem.Value == "Cpf")
                textoPesquisa = "WHERE cfp = ";
            else if (ddPesquisa.SelectedItem.Value == "Nome")
                textoPesquisa = "WHERE nome = ";
            else if (ddPesquisa.SelectedItem.Value == "Rg")
                textoPesquisa = "WHERE rg = ";
            else if (ddPesquisa.SelectedItem.Value == "Telefone")
                textoPesquisa = "WHERE telefone = ";

            textoPesquisa += "'" + txtPesquisa.Text.Trim() + "'";
            carregaGrid(textoPesquisa);
        }

        protected void btnrelatorio_Click(object sender, EventArgs e)
        {
            Response.Redirect("Relatorio.aspx");
        }

        protected void PreencherDados(object source, DataGridCommandEventArgs e)
        {
            txtcpf.Text = e.Item.Cells[1].Text;
            txtnome.Text = e.Item.Cells[2].Text;
            txtendereco.Text = e.Item.Cells[3].Text;
            txttelefone.Text = e.Item.Cells[4].Text;
            txtrg.Text = e.Item.Cells[5].Text;
            txtemail.Text = e.Item.Cells[6].Text;
        }

        protected void btnApagar_Click(object sender, EventArgs e)
        {
            string cpf = txtcpf.Text.Trim();

            if(String.IsNullOrEmpty(cpf))
            {
                Response.Write("<script>alert('Cpf não informado');</script>");
                return;
            }

            OleDbConnection conexao = new OleDbConnection(stringconexao);
            try
            {
                conexao.Open();

                string sql = "SELECT COUNT(*) FROM Dados WHERE cpf = " + cpf; // VERIFICA SE O CLIENTE JÁ ESTÁ CADASTRADO
                OleDbCommand cmdPesquisa = new OleDbCommand(sql, conexao);

                int qtd = Convert.ToInt32(cmdPesquisa.ExecuteScalar());

                if (qtd == 0)
                {
                    Response.Write("<script>alert('Cliente não encontrado');</script>");
                    conexao.Close();
                    return;
                }

                sql = "DELETE FROM Dados WHERE cpf = " + cpf;
                
                OleDbCommand comando = new OleDbCommand(sql, conexao);

                comando.ExecuteNonQuery();
                conexao.Close();

                txtnome.Text = "";
                txtendereco.Text = "";
                txttelefone.Text = "";
                txtcpf.Text = "";
                txtrg.Text = "";
                txtemail.Text = "";

                Response.Write("<script>alert('Cliente apagado com sucesso');</script>");
            }
            catch (Exception erro)
            {
                conexao.Close();
                Response.Write("<script>alert('Erro ao apagar o Cliente: " + erro.Message + "');</script>");
            }
            carregaGrid("");
        }
    }
}