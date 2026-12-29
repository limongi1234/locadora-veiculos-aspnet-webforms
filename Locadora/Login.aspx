<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Login.aspx.cs" Inherits="Locadora.Login" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
    <style type="text/css">
        .style1
        {
            width: 100%;
        }
        .style3
        {
            width: 49px;
        }
        .style4
        {
        }
        .style5
        {
            width: 129px;
        }
    </style>
</head>
<body bgcolor="#000000">
    <form id="form1" runat="server">
    &nbsp;<table class="style1">
        <tr>
            <td align="right" class="style3" style="color: #FFFFFF">
                Login:</td>
            <td align="left" class="style5" bgcolor="Black" style="color: #FFFFFF">
                <asp:TextBox ID="txtlogin" runat="server" style="margin-left: 0px"></asp:TextBox>
            </td>
            <td align="left" class="style4" bgcolor="Black" style="color: #FFFFFF">
                &nbsp;</td>
            <td align="left" class="style4" bgcolor="Black" style="color: #FFFFFF">
                &nbsp;</td>
        </tr>
        <tr>
            <td align="right" class="style3" style="color: #FFFFFF">
                Senha:</td>
            <td align="left" class="style5">
                <asp:TextBox ID="txtsenha" runat="server" TextMode="Password"></asp:TextBox>
            </td>
            <td align="left" class="style4">
                <asp:Label ID="lblmensage" runat="server" ForeColor="White" 
                    Text="Não tem Cadastro Ainda Click no Botão Cadastre-se Aqui"></asp:Label>
            </td>
            <td align="left" class="style4">
                &nbsp;</td>
        </tr>
        <tr>
            <td class="style3">
                &nbsp;</td>
            <td align="left" class="style5">
                <asp:Button ID="btnentrar" runat="server" onclick="btnentrar_Click" 
                    Text="Entra" style="height: 26px" />
            </td>
            <td align="left" class="style4">
                <asp:LinkButton ID="lbcadastreseaqui" runat="server" 
                    onclick="lbcadastreseaqui_Click">Cadastre-se Aqui</asp:LinkButton>
            </td>
            <td align="left" class="style4">
                &nbsp;</td>
        </tr>
    </table>
    <div>
    
    </div>
    </form>
</body>
</html>
