using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data.OleDb;
using System.Drawing;

namespace Locadora
{
    public partial class Locacao : System.Web.UI.Page
    {
        
        string stringconexao = @"Provider=Microsoft.Jet.OleDb.4.0;Data Source=" + Conexao.caminhoBanco;        
        List<string> marcas, modelos, fabricacoes, placas;

         protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                lblCliente.ForeColor = Color.Red;
                lblCliente.Text = "Nenhum cliente selecionado";
                CarregarNumeroLocacoes();
                CarregarMarcas();                
                ddPesquisa.DataSource = marcas;
                ddPesquisa.DataBind();
                txtdatalocacao.Text = DateTime.Today.Day.ToString().PadLeft(2, '0') + "/" + DateTime.Today.Month.ToString().PadLeft(2, '0') + "/" + DateTime.Today.Year;
            }
        }

        protected void CarregarNumeroLocacoes()
         {
             OleDbConnection conexao = new OleDbConnection(stringconexao);
             try
             {

                 string sql = "SELECT l.numero, placa FROM locacao l INNER JOIN item_locacao il on l.numero = il.numero ";
                 conexao.Open();

                 OleDbCommand comando;
                 comando = new OleDbCommand(sql, conexao);

                 OleDbDataReader dr;
                 dr = comando.ExecuteReader();
                 ddLocacao.Items.Clear();
                 while (dr.Read())
                     ddLocacao.Items.Add(dr["numero"].ToString().PadLeft(4, '0') + " - " + dr["placa"].ToString());
                 
                 conexao.Close();

             }
             catch
             {
             }
         }

        protected void CarregarDadosVeiculos()
         {
             OleDbConnection conexao = new OleDbConnection(stringconexao);
             try
             {
                 string sql = "SELECT modelo, placa, ano FROM Veiculos";
                 conexao.Open();

                 OleDbCommand comando;
                 comando = new OleDbCommand(sql, conexao);

                 OleDbDataReader dr;
                 dr = comando.ExecuteReader();
                 modelos = new List<string>(); fabricacoes = new List<string>(); placas = new List<string>();
                 while (dr.Read())
                 {
                     modelos.Add(dr[0].ToString());
                     placas.Add(dr[1].ToString());
                     fabricacoes.Add(dr[2].ToString());
                 }

                 conexao.Close();

             }
             catch
             {
             }
         }

        protected void CarregarMarcas()
         {
             OleDbConnection conexao = new OleDbConnection(stringconexao);
             try
             {

                 string sql = "SELECT descricao FROM marca";
                 conexao.Open();

                 OleDbCommand comando;
                 comando = new OleDbCommand(sql, conexao);

                 marcas = new List<string>();
                 OleDbDataReader dr = comando.ExecuteReader();
                 while (dr.Read())
                     marcas.Add(dr[0].ToString());
                     //ddMarca.Items.Add(dr[0].ToString());
                 
                 conexao.Close();

             }
             catch
             {
             }
         }

        protected void CarregarGrid()
         {
             OleDbConnection conexao = new OleDbConnection(stringconexao);
             try
             {
                 conexao.Open();
                 string sql = "SELECT * FROM Veiculos v INNER JOIN Marca m ON v.id_marca = m.id "
                 + "WHERE placa NOT IN (SELECT placa FROM item_locacao)";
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

        protected void CarregarGridPorFiltro(string condicao)
         {
             OleDbConnection conexao = new OleDbConnection(stringconexao);
             try
             {
                 conexao.Open();
                 string sql = "SELECT * FROM Veiculos v INNER JOIN Marca m ON v.id_marca = m.id "
                 + "WHERE placa NOT IN (SELECT placa FROM item_locacao) and " + condicao;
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

        protected void HabilitarCampos()
        {
            txtdatadevolucao.Enabled = true; txtdatadevolucao.BackColor = Color.White;
            txtdatalocacao.BackColor = Color.White;
            txtnumero.Enabled = true; txtnumero.BackColor = Color.White;
            lblCliente.ForeColor = Color.Green;
        }

        protected void DesabilitarCampos()
        {
            txtdatadevolucao.Enabled = false; txtdatadevolucao.BackColor = Color.Silver;
            txtdatalocacao.BackColor = Color.Silver;
            txtnumero.Enabled = false; txtnumero.BackColor = Color.Silver;
            lblCliente.ForeColor = Color.Red;
            lblCliente.Text = "Nenhum cliente selecionado";
        }

        protected void btnpesquisa_Click(object sender, EventArgs e)
        {
            String condicao = "", valor = ddPesquisa.SelectedItem.ToString();
            if (rbMarca.Checked)
                condicao = "m.descricao = '" + valor + "'";
            else if (rbModelo .Checked)
                condicao = "modelo = '" + valor + "'";
            else if (rbPlaca.Checked)
                condicao = "placa = '" + valor + "'";
            else if (rbFabricacao.Checked)
                condicao = "ano = '" + valor + "'";
            
            CarregarGridPorFiltro(condicao);
        }

        protected void btnlistar_Click(object sender, EventArgs e)
        {
            CarregarGrid();
        }

        protected void btnGravar_Click(object sender, EventArgs e)
        {
            string placa = lblPlaca.Text;
            string numero = txtnumero.Text.Trim();
            string dataDevolucao = txtdatadevolucao.Text.Trim();
            string dataLocacao = txtdatalocacao.Text.Trim();
            string clienteId = txtid_cliente.Text.Trim();

            if (String.IsNullOrEmpty(placa) || String.IsNullOrEmpty(numero) ||
                String.IsNullOrEmpty(dataDevolucao) || String.IsNullOrEmpty(dataLocacao) ||
                String.IsNullOrEmpty(clienteId))
            {
                Response.Write("<script>alert('Dados não preenchidos');</script>");
                return;
            }

            try
            {
                DateTime dataDev = new DateTime(Convert.ToInt32(dataDevolucao.Substring(6, 4)), Convert.ToInt32(dataDevolucao.Substring(3, 2)), Convert.ToInt32(dataDevolucao.Substring(0, 2)));

                if (dataDev <= DateTime.Today)
                {
                    Response.Write("<script>alert('Data de devolução deve ser superior ao dia de hoje');</script>");
                    return;
                }
            }
            catch (Exception erro)
            {
                Response.Write("<script>alert('Data de devolução inválida');</script>");
                return;
            }

            OleDbConnection conexao = new OleDbConnection(stringconexao);
            try
            {
                string sql = "INSERT INTO locacao(numero, data, dataDevolucao, id_cliente) VALUES ("
                    + numero + ", '" + dataLocacao + "', '" + dataDevolucao + "', '" + clienteId + "')";
                OleDbCommand comando = new OleDbCommand(sql, conexao);
                conexao.Open();
                comando.ExecuteNonQuery();

                sql = "INSERT INTO item_locacao(numero, placa) VALUES ("
                    + numero + ", '" + placa + "')";
                comando = new OleDbCommand(sql, conexao);
                comando.ExecuteNonQuery();

                conexao.Close();

                txtnumero.Text = "";
                txtdatadevolucao.Text = "";
                txtdatalocacao.Text = "";
                txtid_cliente.Text = "";

                DesabilitarCampos();

                Response.Write("<script>alert('Locação gravada com sucesso');</script>");
            }
            catch (Exception erro)
            {
                conexao.Close();
                Response.Write("<script>alert('Erro ao gravar a locação: " + erro.Message + "');</script>");
            }

            CarregarGrid();
            CarregarNumeroLocacoes();
        }

        protected void DataGrid1_DeleteCommand(object source, DataGridCommandEventArgs e)
        {
            btnGravar.Enabled = true;
            lblPlaca.Text = e.Item.Cells[1].Text;
        }

        protected void btnDevolver_Click(object sender, EventArgs e)
        {
            string numero = ddLocacao.SelectedValue;

            if (String.IsNullOrEmpty(numero))
            {
                Response.Write("<script>alert('Selecione um numero');</script>");
                return;
            }

            string[] numAux = numero.Split('-');
            numero = numAux[0].Trim();

            OleDbConnection conexao = new OleDbConnection(stringconexao);
            try
            {
                string sql = "DELETE FROM locacao WHERE numero = " + numero ;
                OleDbCommand comando = new OleDbCommand(sql, conexao);
                conexao.Open();
                comando.ExecuteNonQuery();

                sql = "DELETE FROM item_locacao WHERE numero = " + numero;
                comando = new OleDbCommand(sql, conexao);
                comando.ExecuteNonQuery();

                conexao.Close();

                Response.Write("<script>alert('Locação devolvida com sucesso');</script>");
            }
            catch (Exception erro)
            {
                conexao.Close();
                Response.Write("<script>alert('Erro ao devolver a locação: " + erro.Message + "');</script>");
            }

            CarregarGrid();
            CarregarNumeroLocacoes();
        }

        protected void rbMarca_CheckedChanged(object sender, EventArgs e)
        {
            CarregarMarcas();
            ddPesquisa.DataSource = marcas;
            ddPesquisa.DataBind();
        }

        protected void rbPlaca_CheckedChanged(object sender, EventArgs e)
        {
            CarregarDadosVeiculos();
            ddPesquisa.DataSource = placas;
            ddPesquisa.DataBind();
        }

        protected void rbModelo_CheckedChanged(object sender, EventArgs e)
        {
            CarregarDadosVeiculos();
            ddPesquisa.DataSource = modelos;
            ddPesquisa.DataBind();
        }

        protected void rbFabricacao_CheckedChanged(object sender, EventArgs e)
        {
            CarregarDadosVeiculos();
            ddPesquisa.DataSource = fabricacoes;
            ddPesquisa.DataBind();
        }

        protected void btSelecionar_Click(object sender, EventArgs e)
        {
            string cpf = txtid_cliente.Text.Trim();
            OleDbConnection conexao = new OleDbConnection(stringconexao);
            try
            {
                conexao.Open();
                string sql = "SELECT Nome, cpf FROM dados WHERE cpf = " + cpf;
                OleDbCommand comando;
                comando = new OleDbCommand(sql, conexao);
                OleDbDataReader dr = comando.ExecuteReader();

                if (dr.HasRows)
                {
                    dr.Read();
                    HabilitarCampos();
                    lblCliente.Text = "Cliente selecionado: " + dr[0].ToString() + " [" + dr[1].ToString() + "]";
                }
                else
                {
                    DesabilitarCampos();
                    Response.Write("<script>alert('Cliente não encontrado');</script>");
                }

                conexao.Close();
            }
            catch (Exception erro)
            {

            }

        }
   }

      
 }
