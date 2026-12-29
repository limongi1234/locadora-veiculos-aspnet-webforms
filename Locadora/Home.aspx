<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Home.aspx.cs" Inherits="Locadora.Home" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
    <title></title>
    <style type="text/css">
        .style1
        {
            width: 100%;
        }
        .style2
        {
            width: 53px;
        }
        .style3
        {
            width: 52px;
        }
        .style4
        {
            width: 58px;
        }
        .style5
        {
            width: 66px;
        }
        .style6
        {
            width: 53px;
            height: 17px;
        }
        .style7
        {
            width: 52px;
            height: 17px;
        }
        .style8
        {
            width: 66px;
            height: 17px;
        }
        .style9
        {
            height: 17px;
        }
        .style10
        {
            width: 57px;
            height: 17px;
        }
        .style11
        {
            width: 57px;
        }
        .style12
        {
            height: 17px;
            width: 224px;
        }
        .style13
        {
            width: 224px;
        }
        .style14
        {
            width: 397px;
        }
        .style15
        {
            width: 58px;
            height: 25px;
        }
        .style16
        {
            width: 397px;
            height: 25px;
        }
        .style17
        {
            height: 25px;
        }
    </style>
</head>
<body bgcolor="#000000">
    <form id="grid" runat="server">
    <div style="color: #FFFFFF">
    
        BemVindo&nbsp; <asp:Label ID="lblnome" runat="server"></asp:Label>
        !<br />
        <asp:LinkButton ID="LinkButton1" runat="server" onclick="LinkButton1_Click">Logoff</asp:LinkButton>
        &nbsp;&nbsp;
        <asp:LinkButton ID="lbAdmin" runat="server" onclick="lbAdmin_Click">Admin</asp:LinkButton>
        <br />
        <br />
        <table class="style1">
            <tr>
                <td class="style6">
                    <asp:Button ID="btninserir" runat="server" Text="Inserir" 
                        onclick="btninserir_Click" />
                </td>
                <td class="style7">
                    <asp:Button ID="btnalterar" runat="server" Text="Alterar" 
                        onclick="btnalterar_Click" />
                </td>
                <td class="style8">
                    <asp:Button ID="btnexcluir" runat="server" Text="Excluir" 
                        onclick="btnexcluir_Click" Width="62px" />
                </td>
                <td class="style10">
                    <asp:Button ID="btnnovo" runat="server" onclick="btnnovo_Click" 
                        style="margin-left: 0px" Text="Limpar" />
                </td>
                <td class="style12">
&nbsp;<br />
                </td>
                <td class="style9">
                    <asp:RadioButton ID="rbPlaca" runat="server" Checked="True" Text="Placa" 
                        GroupName="grupoPesquisa" />
&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp; <asp:RadioButton ID="rbNome" runat="server" 
                        GroupName="grupoPesquisa" Text="Modelo" />
                    &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp; <asp:RadioButton ID="rbMarca" 
                        runat="server" GroupName="grupoPesquisa" Text="Marca" />
                    </td>
            </tr>
            <tr>
                <td class="style2">
                    &nbsp;</td>
                <td class="style3">
                    &nbsp;</td>
                <td class="style5">
                    &nbsp;</td>
                <td class="style11">
                    &nbsp;</td>
                <td class="style13">
                    &nbsp;</td>
                <td>
                    <asp:TextBox ID="txtPesquisa" runat="server"></asp:TextBox>
                    <asp:Button ID="btPesquisar" runat="server" onclick="btPesquisar_Click" 
                        style="margin-left: 0px" Text="Pesquisar" Width="92px" />
                </td>
            </tr>
        </table>
    
    </div>
    <table class="style1">
        <tr>
            <td class="style4" style="color: #FFFFFF">
                Placa:</td>
            <td class="style14">
                <asp:TextBox ID="txtplaca" runat="server" Width="84px" MaxLength="8"></asp:TextBox>
            </td>
            <td>
                &nbsp;</td>
            <td>
                &nbsp;</td>
        </tr>
        <tr>
            <td class="style15" style="color: #FFFFFF">
                Modelo:</td>
            <td class="style16">
                <asp:TextBox ID="txtmodelo" runat="server"></asp:TextBox>
            </td>
            <td class="style17">
                </td>
            <td class="style17">
                </td>
        </tr>
        <tr>
            <td class="style4" style="color: #FFFFFF">
                Ano:</td>
            <td class="style14">
                <asp:TextBox ID="txtano" runat="server" Width="57px" MaxLength="4"></asp:TextBox>
            </td>
            <td>
                &nbsp;</td>
            <td>
                &nbsp;</td>
        </tr>
        <tr>
            <td class="style4" style="color: #FFFFFF">
                Ano
                Fabricação:</td>
            <td class="style14">
                <asp:TextBox ID="txtfabricacao" runat="server" Width="56px" MaxLength="4"></asp:TextBox>
            </td>
            <td>
                &nbsp;</td>
            <td>
                &nbsp;</td>
        </tr>
        <tr>
            <td class="style4" style="color: #FFFFFF">
                Marca:</td>
            <td class="style14">
                <asp:DropDownList ID="ddMarca" runat="server" Width="127px" AutoPostBack="True" onselectedindexchanged="ddMarca_SelectedIndexChanged" 
                   >
                </asp:DropDownList>
            </td>
            <td>
                <asp:Label ID="Label1" runat="server" ForeColor="White" 
                    Text="Controle de locações"></asp:Label>
            </td>
            <td>
                &nbsp;</td>
        </tr>
        <tr>
            <td class="style4" style="color: #FFFFFF">
                Motor:</td>
            <td class="style14">
                <asp:DropDownList ID="ddMotor" runat="server" Width="126px">
                    <asp:ListItem>1.0</asp:ListItem>
                    <asp:ListItem>1.6</asp:ListItem>
                    <asp:ListItem>1.8</asp:ListItem>
                    <asp:ListItem>2.0</asp:ListItem>
                    <asp:ListItem>2.6</asp:ListItem>
                    <asp:ListItem>2.8</asp:ListItem>
                    <asp:ListItem>3.0</asp:ListItem>
                    <asp:ListItem>4.0</asp:ListItem>
                    <asp:ListItem>Acima de 4.0</asp:ListItem>
                </asp:DropDownList>
            </td>
            <td>
                <asp:RadioButton ID="rbDisponiveis" runat="server" Checked="True" 
                    ForeColor="White" GroupName="GrupoDev" Text="Veículos disponíveis" />
&nbsp;&nbsp;&nbsp;
                <asp:RadioButton ID="rbAlugados" runat="server" ForeColor="White" 
                    GroupName="GrupoDev" Text="Veículos alugados" />
&nbsp;&nbsp;&nbsp;<br />
                <asp:RadioButton ID="rbVencidos" runat="server" ForeColor="White" 
                    GroupName="GrupoDev" Text="Veículos com devolução vencida" />
&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                <asp:Button ID="btListarDev" runat="server" Height="25px" 
                    onclick="btListarDev_Click" Text="Listar" />
            </td>
            <td>
                &nbsp;</td>
        </tr>
    </table>
    <asp:DataGrid ID="DataGrid1" runat="server" AutoGenerateColumns="False" 
        BackColor="White" BorderColor="#999999" BorderStyle="Solid" BorderWidth="1px" 
        CellPadding="3" ForeColor="Black" GridLines="Vertical" 
        ondeletecommand="DataGrid1_DeleteCommand" Width="687px">
        <AlternatingItemStyle BackColor="#CCCCCC" />
        <Columns>
            <asp:ButtonColumn CommandName="Delete" Text="..."></asp:ButtonColumn>
            <asp:BoundColumn DataField="placa" HeaderText="Placa"></asp:BoundColumn>
            <asp:BoundColumn DataField="modelo" HeaderText="Modelo"></asp:BoundColumn>
            <asp:BoundColumn DataField="Ano" HeaderText="Ano"></asp:BoundColumn>
            <asp:BoundColumn DataField="Fabricação" HeaderText="Fabricação"></asp:BoundColumn>
            <asp:BoundColumn DataField="nome_marca" HeaderText="Marca"></asp:BoundColumn>
            <asp:BoundColumn DataField="Motor" HeaderText="Motor"></asp:BoundColumn>
            <asp:BoundColumn DataField="Renavam" HeaderText="Renavam"></asp:BoundColumn>
        </Columns>
        <FooterStyle BackColor="#CCCCCC" />
        <HeaderStyle BackColor="Black" Font-Bold="True" ForeColor="White" />
        <PagerStyle BackColor="#999999" ForeColor="Black" HorizontalAlign="Center" />
        <SelectedItemStyle BackColor="#000099" Font-Bold="True" ForeColor="White" />
    </asp:DataGrid>
    </form>
</body>
</html>
