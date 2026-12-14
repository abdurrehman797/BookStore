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
<div class="bar">
<div>
<asp:TextBox ID="txtSearch" runat="server" placeholder="Search books..." />
<asp:Button ID="btnSearch" runat="server" Text="Search" OnClick="btnSearch_Click" />
</div>
<asp:Button ID="btnAdd" runat="server" Text="Add Book" OnClick="btnAdd_Click" />
</div>
<asp:GridView ID="gvBooks" runat="server" AutoGenerateColumns="false" CssClass="grid" DataKeyNames="BookId" OnRowCommand="gvBooks_RowCommand">
<Columns>
<asp:BoundField DataField="BookId" HeaderText="ID" />
<asp:BoundField DataField="Title" HeaderText="Title" />
<asp:BoundField DataField="Author" HeaderText="Author" />
<asp:BoundField DataField="Price" HeaderText="Price" DataFormatString="${0:0.00}" HtmlEncode="false" />
<asp:TemplateField HeaderText="Actions">
<ItemTemplate>
<asp:Button runat="server" Text="Edit" CommandName="EditBook" CommandArgument='<%# Eval("BookId") %>' />
<asp:Button runat="server" Text="Delete" CommandName="DeleteBook" CommandArgument='<%# Eval("BookId") %>' OnClientClick="return confirm('Delete this book?');" />
</ItemTemplate>
</asp:TemplateField>
</Columns>
</asp:GridView>
<asp:Label ID="lblMessage" runat="server" ForeColor="Green" />
</asp:Content>