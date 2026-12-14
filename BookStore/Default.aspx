<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Default.aspx.cs" Inherits="BookStore.WebForm1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
<h2>Welcome to BookStore</h2>
<p>Browse our collection of books.</p>
<asp:Button ID="btnBrowse" runat="server" Text="Browse Books" OnClick="btnBrowse_Click" />
</asp:Content>
