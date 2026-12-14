<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Books.aspx.cs" Inherits="BookStore.Books" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
<style>
.bar{display:flex;justify-content:space-between;margin-bottom:15px}
.grid{width:100%;border-collapse:collapse}
.grid th,.grid td{border:1px solid #ccc;padding:8px;text-align:left}
.grid th{background:#ecf0f1}
</style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
<h2>Books</h2>
<p><asp:Label ID="lblUser" runat="server" /> <asp:Button ID="btnLogout" runat="server" Text="Logout" OnClick="btnLogout_Click" CausesValidation="false" Visible="false" /></p>
<div class="bar">
<div>
<asp:TextBox ID="txtSearch" runat="server" placeholder="Search books..." />
<asp:Button ID="btnSearch" runat="server" Text="Search" OnClick="btnSearch_Click" />
</div>
<asp:Button ID="btnAdd" runat="server" Text="Add Book" OnClick="btnAdd_Click" Visible="false" />
</div>
<asp:Panel ID="pnlAdd" runat="server" Visible="false">
<asp:TextBox ID="txtTitle" runat="server" placeholder="Title" />
<asp:TextBox ID="txtAuthor" runat="server" placeholder="Author" />
<asp:TextBox ID="txtPrice" runat="server" placeholder="Price" />
<asp:Button ID="btnSave" runat="server" Text="Save" OnClick="btnSave_Click" />
<asp:Button ID="btnCancelAdd" runat="server" Text="Cancel" OnClick="btnCancelAdd_Click" />
<br /><br />
</asp:Panel>
<asp:GridView ID="gvBooks" runat="server" AutoGenerateColumns="false" CssClass="grid" DataKeyNames="BookId"
 OnRowEditing="gvBooks_RowEditing" OnRowCancelingEdit="gvBooks_RowCancelingEdit" OnRowUpdating="gvBooks_RowUpdating" OnRowDeleting="gvBooks_RowDeleting" OnRowDataBound="gvBooks_RowDataBound">
<Columns>
<asp:BoundField DataField="BookId" HeaderText="ID" ReadOnly="true" />
<asp:BoundField DataField="Title" HeaderText="Title" />
<asp:BoundField DataField="Author" HeaderText="Author" />
<asp:BoundField DataField="Price" HeaderText="Price" DataFormatString="${0:0.00}" HtmlEncode="false" />
<asp:CommandField ButtonType="Button" ShowEditButton="true" ShowDeleteButton="true" HeaderText="Actions" />
</Columns>
</asp:GridView>
<asp:Label ID="lblMessage" runat="server" />
</asp:Content>