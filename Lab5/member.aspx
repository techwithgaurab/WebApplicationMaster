<%@ Page Title="" Language="C#" MasterPageFile="~/Lab5/lab5.Master" AutoEventWireup="true" CodeBehind="member.aspx.cs" Inherits="WebApplicationMaster.Lab5.member" %>
<asp:Content ID="Content1" ContentPlaceHolderID="TitleContent" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="HeadContent" runat="server">
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="MainContent" runat="server">
    <asp:Label ID="Label1" runat="server" Font-Size="16pt" ForeColor="Black" Text="Members Only"></asp:Label>
    <br />
    <br />
    <asp:Label ID="Label2" runat="server"></asp:Label>
    <br />
    <br />
    <asp:GridView ID="GridView1" runat="server" CellPadding="6" ForeColor="Black"></asp:GridView>
    <br />
    <asp:Button ID="Button1" runat="server" BackColor="#CCFFFF" ForeColor="Black" OnClick="Button1_Click" Text="Logout" />
</asp:Content>