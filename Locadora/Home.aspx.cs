using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data.OleDb;

namespace Locadora
{
    public partial class Home : System.Web.UI.Page
    {
        string stringconexao = @"Provider=Microsoft.Jet.OleDb.4.0;Data Source=" + Conexao.caminhoBanco;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                lblnome.Text = Request.QueryString["userName"];
                carregaMarca(); 
            }

            carregaGrid("");
        }

        protected void carregaGrid(string condicao)
        {
            OleDbConnection conexao = new OleDbConnection(stringconexao);
            try
            {
                conexao.Open();
                string sql = "SELECT a.*, b.descricao as nome_marca FROM Veiculos a INNER JOIN marca b on a.id_marca = b.id WHERE Placa LIKE '%" + condicao + "%'";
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

        protected void carregaGridPorMarca(string condicao)
        {
            OleDbConnection conexao = new OleDbConnection(stringconexao);
            try
            {
                conexao.Open();
                string sql = "SELECT a.*, b.descricao as nome_marca FROM Veiculos a INNER JOIN marca b on a.id_marca = b.id WHERE m.descricao LIKE '%" + condicao + "%'";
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

        protected void carregaGridPorNome(string condicao)
        {
            OleDbConnection conexao = new OleDbConnection(stringconexao);
            try
            {
                conexao.Open();
                string sql = "SELECT * FROM Veiculos WHERE Modelo LIKE '%" + condicao + "%'";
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

        protected void carregaGridDisponiveis()
        {
            OleDbConnection conexao = new OleDbConnection(stringconexao);
            try
            {
                conexao.Open();
                string sql = "SELECT a.*, b.descricao as nome_marca FROM Veiculos a INNER JOIN marca b ON a.id_marca = b.id WHERE a.placa NOT IN (SELECT placa FROM item_locacao)";
                OleDbCommand comando = new OleDbCommand(sql, conexao);
                OleDbDataReader dr = comando.ExecuteReader();

                DataGrid1.DataSource = dr;
                DataGrid1.DataBind();

                conexao.Close();
            }
            catch (Exception erro)
            {

            }
        }

        protected void carregaGridAlugados()
        {
            OleDbConnection conexao = new OleDbConnection(stringconexao);
            try
            {
                conexao.Open();
                string sql = "SELECT a.*, b.descricao as nome_marca FROM Veiculos a INNER JOIN marca b ON a.id_marca = b.id WHERE a.placa IN (SELECT placa FROM item_locacao)";
                OleDbCommand comando = new OleDbCommand(sql, conexao);
                OleDbDataReader dr = comando.ExecuteReader();

                DataGrid1.DataSource = dr;
                DataGrid1.DataBind();

                conexao.Close();
            }
            catch (Exception erro)
            {

            }
        }

        protected void carregaGridVencidos()
        {
            string dataHoje = DateTime.Today.Day.ToString().PadLeft(2, '0') + "/" + DateTime.Today.Month.ToString().PadLeft(2, '0') + "/" + DateTime.Today.Year;

            OleDbConnection conexao = new OleDbConnection(stringconexao);
            try
            {
                conexao.Open();
                string sql = "SELECT a.*, b.descricao as nome_marca FROM Veiculos a INNER JOIN marca b ON a.id_marca = b.id "
                    +"WHERE a.placa IN (SELECT placa FROM item_locacao il INNER JOIN locacao l ON il.numero = l.numero WHERE dataDevolucao < '" + dataHoje + "')";
                OleDbCommand comando = new OleDbCommand(sql, conexao);
                OleDbDataReader dr = comando.ExecuteReader();

                DataGrid1.DataSource = dr;
                DataGrid1.DataBind();

                if(!dr.HasRows)
                    Response.Write("<script>alert('Nenhum veículo com devolução vencida');</script>");

                conexao.Close();
            }
            catch (Exception erro)
            {

            }
        }

        protected void LinkButton1_Click(object sender, EventArgs e)
        {
            Response.Redirect("Login.aspx");
        }

        protected void btninserir_Click(object sender, EventArgs e)
        {
            OleDbConnection conexao = new OleDbConnection(stringconexao);

            try
            {
                conexao.Open();
                string sql = "INSERT INTO Veiculos(Placa,Modelo,Ano,Fabricação,id_marca,Motor) VALUES ('"
                             + txtplaca.Text.Trim() + "','"
                             + txtmodelo.Text.Trim() + "',"
                             + txtano.Text+ ","
                             + txtfabricacao.Text.Trim() + "," 
                             + ddMarca.SelectedValue.Substring(0,2) + ",'" 
                             + ddMotor.SelectedValue +"')";
                OleDbCommand comando = new OleDbCommand(sql, conexao);
                
                comando.ExecuteNonQuery();
                conexao.Close();
                
                btnnovo_Click(sender, e);
                carregaGrid("");

                Response.Write("<script>alert('Veículo registrado com sucesso');</script>");
            }
            catch (Exception erro)
            {
                conexao.Close();
                Response.Write("<script>alert('Erro ao cadastrar o veículo: " + erro.Message + "');</script>");
            }
        }

        protected void btnalterar_Click(object sender, EventArgs e)
        {
            OleDbConnection conexao = new OleDbConnection(stringconexao);
            try
            {
                conexao.Open();
                string sql = "UPDATE Veiculos SET Placa='" + txtplaca.Text.Trim() + 
                                             "', Modelo='" + txtmodelo.Text.Trim() +
                                             "', Ano='" + Convert.ToInt32(txtano.Text) +
                                             "', Fabricação='" + txtfabricacao.Text.Trim() +
                                             "', id_marca='" + ddMarca.SelectedValue.Substring(0,2) + 
                                             "', Motor='" + ddMotor.SelectedValue +
                             "' WHERE Placa='" + txtplaca.Text.Trim() + "'";
                OleDbCommand comando = new OleDbCommand(sql, conexao);
                comando.ExecuteNonQuery();
                conexao.Close();
                carregaGrid("");
                
                btnnovo_Click(sender, e);

                Response.Write("<script>alert('Cadastro atualizado com sucesso');</script>");
                
            }
            catch (Exception erro)
            {
                conexao.Close();
                Response.Write("<script>alert('Erro ao atualizar o cadastro: " + erro.Message + "');</script>");
            }
        }

        protected void btnexcluir_Click(object sender, EventArgs e)
        {
            OleDbConnection conexao = new OleDbConnection(stringconexao);
            try
            {
                conexao.Open();
                string sql = "DELETE FROM Veiculos WHERE Placa='" + txtplaca.Text.Trim() + "'";
                OleDbCommand comando;
                comando = new OleDbCommand(sql, conexao);
                int qtdLinhasAtualizadas = comando.ExecuteNonQuery();

                btnnovo_Click(sender, e);
                carregaGrid("");

                if (qtdLinhasAtualizadas > 0)
                    Response.Write("<script>alert('Cadastro excluído com sucesso');</script>");
                else
                    Response.Write("<script>alert('Veículo não encontrado');</script>");
            }
            catch (Exception erro)
            {
                conexao.Close();
                Response.Write("<script>alert('Erro ao atualizar o cadastro: " + erro.Message + "');</script>");
            }
            
        }

        protected void DataGrid1_DeleteCommand(object source, DataGridCommandEventArgs e)
        {
            txtplaca.Text = e.Item.Cells[1].Text;
            txtmodelo.Text = e.Item.Cells[2].Text;
            txtfabricacao.Text = e.Item.Cells[3].Text;
            txtano.Text = e.Item.Cells[4].Text;
        }

        protected void btnnovo_Click(object sender, EventArgs e)
        {
            txtplaca.Text = "";
            txtmodelo.Text = "";
            txtfabricacao.Text = "";
            txtano.Text = "";
            ddMarca.SelectedIndex = 0;
            ddMotor.SelectedIndex = 0;
        }

        protected void btPesquisar_Click(object sender, EventArgs e)
        {
            string textoPesquisa = txtPesquisa.Text.Trim();
            if (rbNome.Checked)
                carregaGridPorNome(textoPesquisa);
            else if (rbMarca.Checked)
                carregaGridPorMarca(textoPesquisa);
            else if (rbPlaca.Checked)
                carregaGrid(textoPesquisa);
        }

        protected void carregaMarca()
        {
            OleDbConnection conexao = new OleDbConnection(stringconexao);
            try
            {

                string sql = "SELECT * FROM Marca";
                conexao.Open();

                OleDbCommand comando;
                comando = new OleDbCommand(sql, conexao);

                OleDbDataReader dr;
                dr = comando.ExecuteReader();
                ddMarca.Items.Add("00 - Selecione");
                while (dr.Read())
                {
                    ddMarca.Items.Add(String.Format("{0:00}",dr["id"]) + " - " + dr["Descricao"]);
                }
                conexao.Close();

            }
            catch
            {
            }
        }

        protected void ddMarca_SelectedIndexChanged(object sender, EventArgs e)
        {
            Response.Write("<script>alert('Marca Selecioanda: " + ddMarca.Text.Substring(5, ddMarca.Text.Length - 5) + " ');</script>");
        }

        protected void btListarDev_Click(object sender, EventArgs e)
        {
            if (rbAlugados.Checked)
                carregaGridAlugados();
            else if (rbDisponiveis.Checked)
                carregaGridDisponiveis();
            else if (rbVencidos.Checked)
                carregaGridVencidos();
        }

        protected void lbAdmin_Click(object sender, EventArgs e)
        {
            Response.Redirect("AdminUsuarios.aspx");
        }

    } 
}