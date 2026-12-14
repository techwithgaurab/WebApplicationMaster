<%@ Page Title="" Language="C#" MasterPageFile="~/Lab5/lab5.Master" AutoEventWireup="true" CodeBehind="ViewDetails.aspx.cs" Inherits="WebApplicationMaster.Lab5.ViewDetails" %>
<asp:Content ID="Content1" ContentPlaceHolderID="TitleContent" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="HeadContent" runat="server">
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="MainContent" runat="server">
    <asp:Button ID="btnFetch" runat="server" Text="View / Fetch Records" BackColor="#CCFFFF" OnClick="btnFetch_Click" />
    <br /><br />

    <asp:GridView ID="GridView1" runat="server" AutoGenerateColumns="False" DataKeyNames="ID" CellPadding="6" ForeColor="Black" EmptyDataText="No records found." OnSelectedIndexChanged="GridView1_SelectedIndexChanged">
        <Columns>
            <asp:CommandField ShowSelectButton="True" />
            <asp:BoundField DataField="ID" HeaderText="ID" />
            <asp:BoundField DataField="fullname" HeaderText="Full Name" />
            <asp:BoundField DataField="email" HeaderText="Email" />
            <asp:BoundField DataField="role" HeaderText="Role" />
        </Columns>
        <SelectedRowStyle BackColor="#CCFFFF" />
    </asp:GridView>
    <br />

    <asp:DetailsView ID="DetailsView1" runat="server" AutoGenerateRows="True" CellPadding="6" ForeColor="Black" HeaderText="Record Details"></asp:DetailsView>
    <br />

    <asp:Panel ID="pnlEdit" runat="server" Visible="false">
        Full Name: <asp:TextBox ID="txtName" runat="server" MaxLength="200"></asp:TextBox>
        <br /><br />
        Email: <asp:TextBox ID="txtEmail" runat="server" MaxLength="200"></asp:TextBox>
        <br /><br />
        Phone: <asp:TextBox ID="txtPhone" runat="server" MaxLength="10"></asp:TextBox>
        <br /><br />
        City: <asp:TextBox ID="txtCity" runat="server" MaxLength="100"></asp:TextBox>
        <br /><br />
        Gender:
        <asp:DropDownList ID="ddlGender" runat="server">
            <asp:ListItem Value="">-- Select --</asp:ListItem>
            <asp:ListItem>Male</asp:ListItem>
            <asp:ListItem>Female</asp:ListItem>
            <asp:ListItem>Other</asp:ListItem>
        </asp:DropDownList>
        <br /><br />
        <asp:Button ID="btnSave" runat="server" Text="Save Changes" BackColor="#CCFFFF" OnClick="btnSave_Click" />
    </asp:Panel>
    <br />
    <asp:Label ID="lblMessage" runat="server"></asp:Label>
</asp:Content>