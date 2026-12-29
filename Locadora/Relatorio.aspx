<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Relatorio.aspx.cs" Inherits="Locadora.Relatorio" %>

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
            width: 142px;
        }
    </style>
</head>
<body bgcolor="#000000">
    <form id="form1" runat="server">
    <div>
    
        <table class="style1">
            <tr>
                <td class="style2" style="color: #FFFFFF">
    
        Relatório de clientes</td>
                <td>
                    &nbsp;</td>
                <td>
                    &nbsp;</td>
            </tr>
            <tr>
                <td class="style2">
                    &nbsp;</td>
                <td>
                    &nbsp;</td>
                <td>
                    &nbsp;</td>
            </tr>
            <tr>
                <td class="style2">
                    &nbsp;</td>
                <td>
                    &nbsp;</td>
                <td>
                    &nbsp;</td>
            </tr>
        </table>
        <br />
        <br />
        <asp:DataGrid ID="DataGrid1" runat="server" AutoGenerateColumns="False" 
            BackColor="White" BorderColor="#999999" BorderStyle="Solid" BorderWidth="1px" 
            CellPadding="3" ForeColor="Black" GridLines="Vertical" Width="687px">
            <AlternatingItemStyle BackColor="#CCCCCC" />
            <Columns>
                <asp:ButtonColumn CommandName="Delet Command" Text="..."></asp:ButtonColumn>
                <asp:BoundColumn DataField="cpf" HeaderText="CPF"></asp:BoundColumn>
                <asp:BoundColumn DataField="nome" HeaderText="Nome"></asp:BoundColumn>
                <asp:BoundColumn DataField="endereço" HeaderText="Endereço"></asp:BoundColumn>
                <asp:BoundColumn DataField="telefone" HeaderText="Telefone"></asp:BoundColumn>
                <asp:BoundColumn DataField="rg" HeaderText="Rg"></asp:BoundColumn>
                <asp:BoundColumn DataField="email" HeaderText="Email"></asp:BoundColumn>
            </Columns>
            <FooterStyle BackColor="#CCCCCC" />
            <HeaderStyle BackColor="Black" Font-Bold="True" ForeColor="White" />
            <PagerStyle BackColor="#999999" ForeColor="Black" HorizontalAlign="Center" />
            <SelectedItemStyle BackColor="#000099" Font-Bold="True" ForeColor="White" />
        </asp:DataGrid>
    
    </div>
    </form>
</body>
</html>
