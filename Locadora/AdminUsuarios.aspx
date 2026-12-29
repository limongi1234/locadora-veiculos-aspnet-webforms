<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="AdminUsuarios.aspx.cs" Inherits="Locadora.AdminUsuarios" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
    <div>
    
        <asp:Label ID="Label1" runat="server" Text="Usuario"></asp:Label>
&nbsp;&nbsp;
        <asp:TextBox ID="txtUsuario" runat="server" style="margin-bottom: 0px"></asp:TextBox>
&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
        <asp:Label ID="Label2" runat="server" Text="Senha"></asp:Label>
&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
        <asp:TextBox ID="txtSenha" runat="server"></asp:TextBox>
&nbsp;&nbsp;
        <asp:Button ID="btSalvar" runat="server" onclick="btSalvar_Click" Text="Salvar" 
            Width="73px" />
&nbsp;
        <asp:Button ID="btApagar" runat="server" onclick="btApagar_Click" Text="Apagar" 
            Width="73px" />
        <br />
        <br />
    <asp:DataGrid ID="DataGrid1" runat="server" AutoGenerateColumns="False" 
        BackColor="White" BorderColor="#999999" BorderStyle="Solid" BorderWidth="1px" 
        CellPadding="3" ForeColor="Black" GridLines="Vertical" Width="687px" 
        ondeletecommand="DataGrid1_DeleteCommand">
        <AlternatingItemStyle BackColor="#CCCCCC" />
        <Columns>
            <asp:ButtonColumn CommandName="Delete" Text="..."></asp:ButtonColumn>
            <asp:BoundColumn DataField="login" HeaderText="Usuario"></asp:BoundColumn>
            <asp:BoundColumn DataField="senha" HeaderText="Senha"></asp:BoundColumn>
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
