<%@ Page Title="" Language="C#" MasterPageFile="~/Lab5/lab5.Master" AutoEventWireup="true" CodeBehind="About.aspx.cs" Inherits="WebApplicationMaster.Lab5.About" %>

<asp:Content ID="AboutTitle"
    ContentPlaceHolderID="TitleContent"
    runat="server">

    About Us
    
</asp:Content>

<asp:Content ID="AboutContent"
    ContentPlaceHolderID="MainContent"
    runat="server">

    <h1>About Us</h1>

    <p>
        Since 2000, we have provided
        high-quality web design services.
    </p>

    <h2>Our Mission</h2>

    <p>
        Our mission is to provide reliable,
        innovative and user-friendly
        web application solutions.
    </p>

    <h2>Our Vision</h2>

    <p>
        To become a trusted technology
        partner for businesses.
    </p>

</asp:Content>