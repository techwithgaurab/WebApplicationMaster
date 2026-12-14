<%@ Page Title="" Language="C#" MasterPageFile="~/Lab5/lab5.Master" AutoEventWireup="true" CodeBehind="userhome.aspx.cs" Inherits="WebApplicationMaster.Lab5.userhome" %>
<asp:Content ID="Content1" ContentPlaceHolderID="TitleContent" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="HeadContent" runat="server">
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="MainContent" runat="server">
    <style>
        .card { max-width: 460px; margin: 25px auto; background: white; color: #222; border: 1px solid #ccd6e0; border-radius: 10px; overflow: hidden; }
        .card-top { background: #2b4969; color: white; padding: 22px; text-align: center; }
        .card-body { padding: 10px 25px 22px; }
        .row { display: flex; justify-content: space-between; padding: 12px 0; border-bottom: 1px solid #e3e8ee; }
        .row b { color: #36689c; }
        .card-body .logout { display: block; width: 100%; margin-top: 20px; padding: 10px; background: #36689c; color: white; border: 0; border-radius: 6px; cursor: pointer; }
    </style>
    <div class="card">
        <div class="card-top">
            <asp:Label ID="Label1" runat="server" Font-Size="18pt"></asp:Label>
            <br />
            Your account profile
        </div>
        <div class="card-body">
            <div class="row"><b>Full Name</b> <asp:Label ID="Label2" runat="server"></asp:Label></div>
            <div class="row"><b>Email</b> <asp:Label ID="Label3" runat="server"></asp:Label></div>
            <div class="row"><b>Phone</b> <asp:Label ID="Label4" runat="server"></asp:Label></div>
            <div class="row"><b>Gender</b> <asp:Label ID="Label5" runat="server"></asp:Label></div>
            <asp:Button ID="Button1" runat="server" CssClass="logout" Text="Logout" OnClick="Button1_Click" />
        </div>
    </div>
</asp:Content>