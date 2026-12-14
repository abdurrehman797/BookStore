<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Login.aspx.cs" Inherits="BookStore.Login" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
<style>
.box{max-width:350px;margin:0 auto;text-align:center}
.box label{display:block;text-align:left;font-weight:bold;margin-top:12px}
.box input[type=text],.box input[type=password]{width:100%;padding:6px;box-sizing:border-box}
.err{color:red;font-size:13px}
.btn{margin-top:15px;padding:6px 20px}
</style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
<div class="box">
<h2>Login</h2>
<asp:Label runat="server" AssociatedControlID="txtUsername" Text="Username" />
<asp:TextBox ID="txtUsername" runat="server" />
<asp:RequiredFieldValidator runat="server" ControlToValidate="txtUsername" ErrorMessage="Username is required" CssClass="err" Display="Dynamic" />
<asp:Label runat="server" AssociatedControlID="txtPassword" Text="Password" />
<asp:TextBox ID="txtPassword" runat="server" TextMode="Password" />
<asp:RequiredFieldValidator runat="server" ControlToValidate="txtPassword" ErrorMessage="Password is required" CssClass="err" Display="Dynamic" />
<br />
<asp:Button ID="btnLogin" runat="server" Text="Login" CssClass="btn" OnClick="btnLogin_Click" />
<br /><asp:Label ID="lblMessage" runat="server" ForeColor="Green" />
<p>New user? <asp:HyperLink runat="server" NavigateUrl="~/Signup.aspx" Text="Sign up" /></p>
</div>
</asp:Content>