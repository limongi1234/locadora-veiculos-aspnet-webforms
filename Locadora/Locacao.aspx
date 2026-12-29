<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Locacao.aspx.cs" Inherits="Locadora.Locacao" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
    <style type="text/css">
        .style1
        {
            width: 100%;
        }
        .style2
        {
            width: 150px;
        }
        .style3
        {
            width: 350px;
        }
        .style4
        {
            width: 78px;
        }
        .style5
        {
            width: 150px;
            height: 29px;
        }
        .style6
        {
            width: 350px;
            height: 29px;
        }
        .style7
        {
            width: 78px;
            height: 29px;
        }
        .style8
        {
            height: 29px;
        }
        #form1
        {
            height: 346px;
        }
    </style>
</head>
<body bgcolor="#000000">
    <form id="form1" runat="server">
    <table class="style1">
        <tr>
            <td class="style2">
                &nbsp;</td>
            <td class="style3">
                <asp:Label ID="Label1" runat="server" ForeColor="White" 
                    Text="CONTROLE DE LOCAÇÃO"></asp:Label>
            </td>
            <td class="style4">
                &nbsp;</td>
            <td>
                <asp:Label ID="Label2" runat="server" ForeColor="White" Text="DEVOLUÇÃO"></asp:Label>
            </td>
        </tr>
        <tr>
            <td class="style2">
                &nbsp;</td>
            <td class="style3">
                &nbsp;</td>
            <td class="style4">
                &nbsp;</td>
            <td>
                &nbsp;</td>
        </tr>
        <tr>
            <td class="style2">
                &nbsp;</td>
            <td class="style3">
                <asp:Label ID="lblCliente" runat="server" ForeColor="White"></asp:Label>
            </td>
            <td class="style4">
                &nbsp;</td>
            <td>
                &nbsp;</td>
        </tr>
        <tr>
            <td class="style2" style="color: #FFFFFF">
                Número da Cliente:</td>
            <td class="style3">
                <asp:TextBox ID="txtid_cliente" runat="server" 
                    Width="121px"></asp:TextBox>
                <asp:Button ID="btSelecionar" runat="server" onclick="btSelecionar_Click" 
                    Text="Selecionar" Width="83px" />
            </td>
            <td class="style4">
                &nbsp;</td>
            <td>
                <asp:DropDownList ID="ddLocacao" runat="server" Width="72px">
                </asp:DropDownList>
                <asp:Button ID="btnDevolver" runat="server" onclick="btnDevolver_Click" 
                    Text="Devolver" Width="89px" />
            </td>
        </tr>
        <tr>
            <td class="style5" style="color: #FFFFFF">
                Data da Locação:</td>
            <td class="style6">
                <asp:TextBox ID="txtdatalocacao" runat="server" Width="120px" 
                    BackColor="Silver" Enabled="False"></asp:TextBox>
            </td>
            <td class="style7">
            </td>
            <td class="style8">
                &nbsp;</td>
        </tr>
        <tr>
            <td class="style2" style="color: #FFFFFF">
                Data de Devolução:</td>
            <td class="style3">
                <asp:TextBox ID="txtdatadevolucao" runat="server" Width="119px" 
                    BackColor="Silver" Enabled="False" Height="22px"></asp:TextBox>
            &nbsp;
                <asp:Label ID="lblCliente0" runat="server" ForeColor="White">dd/mm/aaaa</asp:Label>
            </td>
            <td class="style4">
                &nbsp;</td>
            <td>
                <asp:RadioButton ID="rbMarca" runat="server" Checked="True" ForeColor="White" 
                    Text="Marca         " GroupName="Grupo" 
                    oncheckedchanged="rbMarca_CheckedChanged" AutoPostBack="True" />
                <asp:RadioButton ID="rbPlaca" runat="server" ForeColor="White" Text="Placa" 
                    GroupName="Grupo" oncheckedchanged="rbPlaca_CheckedChanged" 
                    AutoPostBack="True" />
                <asp:RadioButton ID="rbModelo" runat="server" ForeColor="White" 
                    Text="Modelo  " GroupName="Grupo" 
                    oncheckedchanged="rbModelo_CheckedChanged" AutoPostBack="True" />
                <asp:RadioButton ID="rbFabricacao" runat="server" ForeColor="White" 
                    Text="Ano de fabricação" GroupName="Grupo" 
                    oncheckedchanged="rbFabricacao_CheckedChanged" AutoPostBack="True" />
            </td>
        </tr>
        <tr>
            <td class="style2" style="color: #FFFFFF">
                Número do Locação:</td>
            <td class="style3">
                <asp:TextBox ID="txtnumero" runat="server" Width="120px" BackColor="Silver" 
                    Enabled="False"></asp:TextBox>
                <asp:Button ID="btnGravar" runat="server" onclick="btnGravar_Click" 
                    Text="Gravar" Width="86px" />
            </td>
            <td class="style4">
                &nbsp;</td>
            <td>
                <asp:DropDownList ID="ddPesquisa" runat="server" Width="107px">
                </asp:DropDownList>
                <asp:Button ID="btnpesquisa" runat="server" Text="Pesquisar" 
                    onclick="btnpesquisa_Click" Height="26px" Width="89px" />
            </td>
        </tr>
    </table>
    <div>
    
        <asp:Label ID="lblTexto" runat="server" ForeColor="White" 
            Text="Placa Selecionada: "></asp:Label>
        <asp:Label ID="lblPlaca" runat="server" ForeColor="White"></asp:Label>
    
    </div>
    <asp:DataGrid ID="DataGrid1" runat="server" AutoGenerateColumns="False" 
        BackColor="White" BorderColor="#999999" BorderStyle="Solid" BorderWidth="1px" 
        CellPadding="3" ForeColor="Black" GridLines="Vertical" Width="687px" 
        ondeletecommand="DataGrid1_DeleteCommand">
        <AlternatingItemStyle BackColor="#CCCCCC" />
        <Columns>
            <asp:ButtonColumn CommandName="Delete" Text="..."></asp:ButtonColumn>
            <asp:BoundColumn DataField="placa" HeaderText="Placa"></asp:BoundColumn>
            <asp:BoundColumn DataField="modelo" HeaderText="Modelo"></asp:BoundColumn>
            <asp:BoundColumn DataField="Fabricação" HeaderText="Descrição"></asp:BoundColumn>
            <asp:BoundColumn DataField="Ano" HeaderText="Ano"></asp:BoundColumn>
            <asp:BoundColumn DataField="Descricao" HeaderText="Marca"></asp:BoundColumn>
        </Columns>
        <FooterStyle BackColor="#CCCCCC" />
        <HeaderStyle BackColor="Black" Font-Bold="True" ForeColor="White" />
        <PagerStyle BackColor="#999999" ForeColor="Black" HorizontalAlign="Center" />
        <SelectedItemStyle BackColor="#000099" Font-Bold="True" ForeColor="White" />
    </asp:DataGrid>
                <asp:Button ID="btnlistar" runat="server" Text="Listar Todos" 
                    onclick="btnlistar_Click" Width="98px" />
    </form>
</body>
</html>
