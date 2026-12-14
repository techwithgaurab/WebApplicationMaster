<%@ Page Title="" Language="C#" MasterPageFile="~/Lab5/lab5.Master" AutoEventWireup="true" CodeBehind="SignUp.aspx.cs" Inherits="WebApplicationMaster.Lab5.sign_up" %>
<asp:Content ID="Content1" ContentPlaceHolderID="TitleContent" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="HeadContent" runat="server">
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="MainContent" runat="server">
    <asp:Label ID="Label1" runat="server" Font-Size="16pt" ForeColor="Black" Text="Sign Up"></asp:Label>
    <br />
    <br />
    <asp:Label ID="Label7" runat="server" Text="Full Name: "></asp:Label>
    <asp:TextBox ID="TextBox5" runat="server"></asp:TextBox>
    <br />
    <br />
    <asp:Label ID="Label8" runat="server" Text="Phone: "></asp:Label>
    <asp:TextBox ID="TextBox6" runat="server" MaxLength="10"></asp:TextBox>
    <br />
    <br />
    <asp:Label ID="Label10" runat="server" Text="City: "></asp:Label>
    <asp:TextBox ID="TextBox7" runat="server"></asp:TextBox>
    <br />
    <br />
    <asp:Label ID="Label9" runat="server" Text="Gender: "></asp:Label>
    <asp:RadioButton ID="RadioButton1" runat="server" GroupName="Gender" Text="Male" />
    <asp:RadioButton ID="RadioButton2" runat="server" GroupName="Gender" Text="Female" />
    <asp:RadioButton ID="RadioButton3" runat="server" GroupName="Gender" Text="Other" />
    <br />
    <br />
    <asp:Label ID="Label2" runat="server" Text="Username: "></asp:Label>
    <asp:TextBox ID="TextBox1" runat="server"></asp:TextBox>
    <br />
    <br />
    <asp:Label ID="Label3" runat="server" Text="Email: "></asp:Label>
    <asp:TextBox ID="TextBox2" runat="server"></asp:TextBox>
    <br />
    <br />
    <asp:Label ID="Label4" runat="server" Text="Password: "></asp:Label>
    <asp:TextBox ID="TextBox3" runat="server" TextMode="Password"></asp:TextBox>
    <br />
    <br />
    <asp:Label ID="Label5" runat="server" Text="Confirm Password: "></asp:Label>
    <asp:TextBox ID="TextBox4" runat="server" TextMode="Password"></asp:TextBox>
    <br />
    <br />
    <asp:Button ID="Button1" runat="server" BackColor="#CCFFFF" ForeColor="Black" OnClick="Button1_Click" Text="Sign Up" />
    <asp:Button ID="Button2" runat="server" BackColor="#CCFFFF" ForeColor="Black" OnClick="Button2_Click" Text="Back to Login" />
    <br />
    <br />
    <asp:Label ID="Label6" runat="server"></asp:Label>
</asp:Content>