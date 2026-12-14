<%@ Page Title="" Language="C#" MasterPageFile="~/Lab5/lab5.Master" AutoEventWireup="true" CodeBehind="Update_Delete.aspx.cs" Inherits="WebApplicationMaster.Lab5.Update_Delete" %>
<asp:Content ID="Content1" ContentPlaceHolderID="TitleContent" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="HeadContent" runat="server">
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="MainContent" runat="server">
    <asp:Label ID="Label1" runat="server" Font-Size="16pt" ForeColor="Black" Text="Update and Delete Users"></asp:Label>
    <br /><br />

    <asp:GridView ID="GridView1" runat="server" AutoGenerateColumns="False" DataKeyNames="ID" CellPadding="6" ForeColor="Black" OnSelectedIndexChanged="GridView1_SelectedIndexChanged">
        <Columns>
            <asp:CommandField ShowSelectButton="True" />
            <asp:BoundField DataField="ID" HeaderText="ID" />
            <asp:BoundField DataField="username" HeaderText="Username" />
            <asp:BoundField DataField="fullname" HeaderText="Full Name" />
            <asp:BoundField DataField="email" HeaderText="Email" />
            <asp:BoundField DataField="type" HeaderText="Role" />
        </Columns>
        <SelectedRowStyle BackColor="#CCFFFF" />
    </asp:GridView>
    <br />

    Username:
    <asp:TextBox ID="txtUsername" runat="server" MaxLength="200"></asp:TextBox>
    <asp:RequiredFieldValidator runat="server" ControlToValidate="txtUsername" ValidationGroup="upd" ForeColor="Red" ErrorMessage="Username is required." />
    <br /><br />

    Full Name:
    <asp:TextBox ID="txtFullName" runat="server" MaxLength="200"></asp:TextBox>
    <br /><br />

    Email:
    <asp:TextBox ID="txtEmail" runat="server" MaxLength="200"></asp:TextBox>
    <asp:RequiredFieldValidator runat="server" ControlToValidate="txtEmail" ValidationGroup="upd" ForeColor="Red" Display="Dynamic" ErrorMessage="Email is required." />
    <asp:RegularExpressionValidator runat="server" ControlToValidate="txtEmail" ValidationGroup="upd" ForeColor="Red" Display="Dynamic" ValidationExpression="^[^@\s]+@[^@\s]+\.[^@\s]+$" ErrorMessage="Enter a valid email." />
    <br /><br />

    Role:
    <asp:DropDownList ID="ddlType" runat="server">
        <asp:ListItem>user</asp:ListItem>
        <asp:ListItem>member</asp:ListItem>
        <asp:ListItem>admin</asp:ListItem>
    </asp:DropDownList>
    <br /><br />

    <asp:Button ID="btnUpdate" runat="server" Text="Update" BackColor="#CCFFFF" ValidationGroup="upd" OnClick="btnUpdate_Click" />
    <asp:Button ID="btnDelete" runat="server" Text="Delete" BackColor="#CCFFFF" CausesValidation="False" OnClientClick="return confirm('Are you sure you want to delete this record?');" OnClick="btnDelete_Click" />
    <br /><br />

    <asp:Label ID="lblMessage" runat="server"></asp:Label>
</asp:Content>