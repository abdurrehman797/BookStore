<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Signup.aspx.cs" Inherits="BookStore.Signup" %>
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
<h2>Sign Up</h2>
<asp:Label runat="server" AssociatedControlID="txtFullName" Text="Full Name" />
<asp:TextBox ID="txtFullName" runat="server" />
<asp:RequiredFieldValidator runat="server" ControlToValidate="txtFullName" ErrorMessage="Full Name is required" CssClass="err" Display="Dynamic" />
<asp:Label runat="server" AssociatedControlID="txtEmail" Text="Email" />
<asp:TextBox ID="txtEmail" runat="server" />
<asp:RequiredFieldValidator runat="server" ControlToValidate="txtEmail" ErrorMessage="Email is required" CssClass="err" Display="Dynamic" />
<asp:RegularExpressionValidator runat="server" ControlToValidate="txtEmail" ValidationExpression="\w+([-+.']\w+)*@\w+([-.]\w+)*\.\w+([-.]\w+)*" ErrorMessage="Enter a valid email address" CssClass="err" Display="Dynamic" />
<asp:Label runat="server" AssociatedControlID="txtUsername" Text="Username" />
<asp:TextBox ID="txtUsername" runat="server" />
<asp:RequiredFieldValidator runat="server" ControlToValidate="txtUsername" ErrorMessage="Username is required" CssClass="err" Display="Dynamic" />
<asp:RegularExpressionValidator runat="server" ControlToValidate="txtUsername" ValidationExpression="^[A-Za-z0-9]{4,20}$" ErrorMessage="Username must be 4 to 20 letters or digits" CssClass="err" Display="Dynamic" />
<asp:Label runat="server" AssociatedControlID="txtPassword" Text="Password" />
<asp:TextBox ID="txtPassword" runat="server" TextMode="Password" />
<asp:RequiredFieldValidator runat="server" ControlToValidate="txtPassword" ErrorMessage="Password is required" CssClass="err" Display="Dynamic" />
<asp:RegularExpressionValidator runat="server" ControlToValidate="txtPassword" ValidationExpression="^.{8,}$" ErrorMessage="Password must be at least 8 characters" CssClass="err" Display="Dynamic" />
<asp:Label runat="server" AssociatedControlID="txtConfirm" Text="Confirm Password" />
<asp:TextBox ID="txtConfirm" runat="server" TextMode="Password" />
<asp:RequiredFieldValidator runat="server" ControlToValidate="txtConfirm" ErrorMessage="Please confirm the password" CssClass="err" Display="Dynamic" />
<asp:CompareValidator runat="server" ControlToValidate="txtConfirm" ControlToCompare="txtPassword" ErrorMessage="Passwords do not match" CssClass="err" Display="Dynamic" />
<br />
<asp:Button ID="btnRegister" runat="server" Text="Register" CssClass="btn" OnClick="btnRegister_Click" />
<br /><asp:Label ID="lblMessage" runat="server" ForeColor="Green" />
</div>
</asp:Content>