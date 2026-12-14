<%@ Page Title="" Language="C#" MasterPageFile="~/Lab5/lab5.Master" AutoEventWireup="true" CodeBehind="admin.aspx.cs" Inherits="WebApplicationMaster.Lab5.admin" %>
<asp:Content ID="Content1" ContentPlaceHolderID="TitleContent" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="HeadContent" runat="server">
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="MainContent" runat="server">
    <asp:Label ID="Label1" runat="server" Font-Size="16pt" ForeColor="Black" Text="Admin Panel"></asp:Label>
    <br />
    <br />
    <asp:GridView ID="GridView1" runat="server" AutoGenerateColumns="False" DataKeyNames="ID" OnRowDeleting="GridView1_RowDeleting" CellPadding="6" ForeColor="Black">
        <Columns>
            <asp:BoundField DataField="ID" HeaderText="ID" />
            <asp:BoundField DataField="username" HeaderText="Username" />
            <asp:BoundField DataField="email" HeaderText="Email" />
            <asp:BoundField DataField="type" HeaderText="Type" />
            <asp:CommandField ShowDeleteButton="True" />
        </Columns>
    </asp:GridView>
    <br />
    <asp:Button ID="Button1" runat="server" BackColor="#CCFFFF" ForeColor="Black" OnClick="Button1_Click" Text="Logout" />
</asp:Content>