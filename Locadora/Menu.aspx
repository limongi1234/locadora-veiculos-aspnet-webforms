<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Menu.aspx.cs" Inherits="Locadora.Menu" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Locadora - Menu Principal</title>
</head>
<body>
    <form id="form1" runat="server">
    <p style="background-color: #008080">
        Bem vindo <asp:Label ID="lblnome" runat="server"></asp:Label>
        !&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
        <asp:Label ID="Label1" runat="server" Font-Bold="True" Font-Italic="True" 
            ForeColor="White" Text="Menu Principal"></asp:Label>
    </p>
    <div>
    
        <asp:Button ID="btCliente" runat="server" onclick="btCliente_Click" 
            Text="Cliente" />
        <asp:Button ID="btLocacao" runat="server" onclick="btLocacao_Click" 
            Text="Locação" />
        <asp:Button ID="btHome" runat="server" onclick="btHome_Click" Text="Home" />
    
        <asp:Button ID="btLogin" runat="server" onclick="btLogin_Click" Text="Login" />
        <asp:Button ID="btRelatorio" runat="server" onclick="btRelatorio_Click" 
            Text="Relatorio" />
        <asp:Button ID="btAdminUsuarios" runat="server" onclick="btAdminUsuarios_Click" 
            Text="AdminUsuarios" />
    
    </div>
    <div style="text-align: center; margin-top: 40px;">
        <img src="fundo-locadora.png" alt="Locadora" style="max-width: 90%; height: auto;" />
    </div>
    </form>
    <p>
        &nbsp;</p>
</body>
</html>
