<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="frmClient.aspx.cs" Inherits="master_km.Parametrage.frmCategorie" %>
<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <asp:GridView ID="dgClient" runat="server" CellPadding="4" ForeColor="#333333" GridLines="None" Height="143px" OnSelectedIndexChanged="GridView1_SelectedIndexChanged" Width="710px">
    <AlternatingRowStyle BackColor="White" ForeColor="#284775" />
    <Columns>
        <asp:CommandField ShowSelectButton="True" />
    </Columns>
    <EditRowStyle BackColor="#999999" />
    <FooterStyle BackColor="#5D7B9D" Font-Bold="True" ForeColor="White" />
    <HeaderStyle BackColor="#5D7B9D" Font-Bold="True" ForeColor="White" />
    <PagerStyle BackColor="#284775" ForeColor="White" HorizontalAlign="Center" />
    <RowStyle BackColor="#F7F6F3" ForeColor="#333333" />
    <SelectedRowStyle BackColor="#E2DED6" Font-Bold="True" ForeColor="#333333" />
    <SortedAscendingCellStyle BackColor="#E9E7E2" />
    <SortedAscendingHeaderStyle BackColor="#506C8C" />
    <SortedDescendingCellStyle BackColor="#FFFDF8" />
    <SortedDescendingHeaderStyle BackColor="#6F8DAE" />
</asp:GridView>
<asp:Label ID="Label1" runat="server" Text="NomPrenomClient"></asp:Label>
<asp:TextBox ID="txtNom" runat="server"></asp:TextBox>
<span class="ͼe">EmailClient</span><span>
<asp:TextBox ID="txtEmail" runat="server"></asp:TextBox>
<asp:Label ID="Label2" runat="server" Text="TelephoneClient "></asp:Label>
<asp:TextBox ID="txtTelephone" runat="server"></asp:TextBox>
<br />
<br />
<asp:Label ID="Label3" runat="server" Text="AdresseClient "></asp:Label>
<asp:TextBox ID="txtAdresse" runat="server"></asp:TextBox>
<br />
<asp:Button ID="btnAdd" runat="server" OnClick="btnAdd_Click" Text="Ajouter" Width="124px" />
&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
<asp:Button ID="btnEdit" runat="server" OnClick="btnEdit_Click" Text="Modifier" />
&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
<asp:Button ID="btnDelete" runat="server" OnClick="btnDelete_Click" Text="Supprimer" />
&nbsp;<br />
</span>
</asp:Content>
