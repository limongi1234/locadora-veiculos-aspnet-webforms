<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Cliente.aspx.cs" Inherits="Locadora.Cliente" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
    <style type="text/css">
        .style1
        {
            width: 100%;
        }
        .style4
        {
            width: 379px;
        }
        .style7
        {
            width: 77px;
        }
        .style9
        {
            width: 20px;
        }
        .style10
        {
            width: 2px;
        }
        .style11
        {
            width: 14px;
        }
    </style>
</head>
<body bgcolor="#000000">
    <form id="form1" runat="server">
    <div>
    
        <asp:DropDownList ID="ddPesquisa" runat="server" Width="92px">
            <asp:ListItem Value="Todos"></asp:ListItem>
            <asp:ListItem Value="Nome"></asp:ListItem>
            <asp:ListItem Value="Cpf"></asp:ListItem>
            <asp:ListItem Value="Rg"></asp:ListItem>
            <asp:ListItem Value="Telefone"></asp:ListItem>
        </asp:DropDownList>
        <asp:TextBox ID="txtPesquisa" runat="server" Width="265px"></asp:TextBox>
                    <asp:Button ID="btnpesquisar" runat="server" onclick="btnpesquisar_Click" 
                        Text="Pesquisar" />
        <table class="style1">
            <tr>
                <td class="style9">
                    &nbsp;</td>
                <td class="style10">
                    
                    &nbsp;</td>
                <td class="style11">
                    &nbsp;</td>
                <td class="style7">
                    &nbsp;</td>
                <td class="style4">
                    &nbsp;</td>
            </tr>
            <tr>
                <td class="style9" style="color: #FFFFFF">
                    Nome:</td>
                <td class="style10">
                    <asp:TextBox ID="txtnome" runat="server" Width="309px"></asp:TextBox>
                </td>
                <td class="style11">
                    &nbsp;</td>
                <td class="style7">
                    &nbsp;</td>
                <td class="style4">
                    &nbsp;</td>
            </tr>
            <tr>
                <td class="style9" style="color: #FFFFFF">
                    Endereço:</td>
                <td class="style10">
                    <asp:TextBox ID="txtendereco" runat="server" Width="310px"></asp:TextBox>
                </td>
                <td class="style11">
                    &nbsp;</td>
                <td class="style7">
                    &nbsp;</td>
                <td class="style4">
                    &nbsp;</td>
            </tr>
            <tr>
                <td class="style9" style="color: #FFFFFF">
                    Telefone:</td>
                <td class="style10">
                    <asp:TextBox ID="txttelefone" runat="server"></asp:TextBox>
                </td>
                <td class="style11">
                    &nbsp;</td>
                <td class="style7">
                    &nbsp;</td>
                <td class="style4">
                    &nbsp;</td>
            </tr>
            <tr>
                <td class="style9" style="color: #FFFFFF">
                    CPF:</td>
                <td class="style10">
                    <asp:TextBox ID="txtcpf" runat="server"></asp:TextBox>
                </td>
                <td class="style11">
                    &nbsp;</td>
                <td class="style7">
                    &nbsp;</td>
                <td class="style4">
                    &nbsp;</td>
            </tr>
            <tr>
                <td class="style9" style="color: #FFFFFF">
                    RG:</td>
                <td class="style10">
                    <asp:TextBox ID="txtrg" runat="server"></asp:TextBox>
                </td>
                <td class="style11">
                    &nbsp;</td>
                <td class="style7">
                    &nbsp;</td>
                <td class="style4">
                    &nbsp;</td>
            </tr>
            <tr>
                <td class="style9" style="color: #FFFFFF">
                    email:</td>
                <td class="style10">
                    <asp:TextBox ID="txtemail" runat="server" Width="315px"></asp:TextBox>
                </td>
                <td class="style11">
                    <asp:Button ID="btnsalvar" runat="server" onclick="btnsalvar_Click" 
                        Text="Salvar" Width="57px" />
                </td>
                <td class="style7">
                    <asp:Button ID="btnApagar" runat="server" onclick="btnApagar_Click" 
                        Text="Apagar" />
                </td>
                <td class="style4">
                    &nbsp;</td>
            </tr>
            <tr>
                <td class="style9">
                    &nbsp;</td>
                <td class="style10">
                    &nbsp;</td>
                <td class="style11">
                    &nbsp;</td>
                <td class="style7">
                    &nbsp;</td>
                <td class="style4">
                    &nbsp;</td>
            </tr>
        </table>
    
    </div>
    <asp:DataGrid ID="DataGrid1" runat="server" AutoGenerateColumns="False" 
        BackColor="White" BorderColor="#999999" BorderStyle="Solid" BorderWidth="1px" 
        CellPadding="3" ForeColor="Black" GridLines="Vertical" Width="687px" 
        ondeletecommand="PreencherDados" style="margin-right: 8px">
        <AlternatingItemStyle BackColor="#CCCCCC" />
        <Columns>
            <asp:ButtonColumn CommandName="Delete" Text="..."></asp:ButtonColumn>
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
    </form>
</body>
</html>
