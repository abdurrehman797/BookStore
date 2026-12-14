using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;

namespace BookStore
{
    public partial class Books : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack) BindBooks("");
        }

        private void BindBooks(string keyword)
        {
            DataTable dt = new DataTable();
            dt.Columns.Add("BookId", typeof(int));
            dt.Columns.Add("Title", typeof(string));
            dt.Columns.Add("Author", typeof(string));
            dt.Columns.Add("Price", typeof(decimal));
            dt.Rows.Add(1, "The Great Gatsby", "F. Scott Fitzgerald", 12.99m);
            dt.Rows.Add(2, "To Kill a Mockingbird", "Harper Lee", 14.50m);
            dt.Rows.Add(3, "1984", "George Orwell", 10.99m);
            DataView dv = dt.DefaultView;
            if (keyword != "")
            {
                string k = keyword.Replace("'", "''");
                dv.RowFilter = "Title LIKE '%" + k + "%' OR Author LIKE '%" + k + "%'";
            }
            gvBooks.DataSource = dv;
            gvBooks.DataBind();
        }

        protected void btnSearch_Click(object sender, EventArgs e)
        {
            BindBooks(txtSearch.Text.Trim());
        }

        protected void btnAdd_Click(object sender, EventArgs e)
        {
            lblMessage.Text = "Add Book form will be added in Sprint 2.";
        }

        protected void gvBooks_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "EditBook")
                lblMessage.Text = "Edit book " + e.CommandArgument + " will be connected in Sprint 2.";
            else if (e.CommandName == "DeleteBook")
                lblMessage.Text = "Delete book " + e.CommandArgument + " will be connected in Sprint 2.";
        }
    }
}