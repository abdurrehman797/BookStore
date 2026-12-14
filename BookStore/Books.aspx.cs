using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace BookStore
{
    public partial class Books : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            bool loggedIn = Session["Username"] != null;
            btnLogout.Visible = loggedIn;
            lblUser.Text = loggedIn ? "Logged in as " + Session["Username"] + " (" + Session["Role"] + ")" : "";
            btnAdd.Visible = IsAdmin();
            if (!IsPostBack) BindBooks();
        }

        private bool IsAdmin()
        {
            return Session["Role"] != null && Session["Role"].ToString() == "Admin";
        }

        private bool RequireAdmin()
        {
            if (IsAdmin()) return true;
            Response.Redirect("Login.aspx", false);
            return false;
        }

        private void Msg(string text, bool ok)
        {
            lblMessage.ForeColor = ok ? Color.Green : Color.Red;
            lblMessage.Text = text;
        }

        private void BindBooks()
        {
            try
            {
                using (SqlConnection con = Helper.GetConnection())
                using (SqlDataAdapter da = new SqlDataAdapter("SELECT BookId, Title, Author, Price FROM Books WHERE Title LIKE @k OR Author LIKE @k ORDER BY BookId", con))
                {
                    da.SelectCommand.Parameters.AddWithValue("@k", "%" + txtSearch.Text.Trim() + "%");
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    gvBooks.Columns[4].Visible = IsAdmin();
                    gvBooks.DataSource = dt;
                    gvBooks.DataBind();
                }
            }
            catch (Exception)
            {
                Msg("Could not load the books. Please try again.", false);
            }
        }

        private bool Exec(string sql, params SqlParameter[] ps)
        {
            try
            {
                using (SqlConnection con = Helper.GetConnection())
                using (SqlCommand cmd = new SqlCommand(sql, con))
                {
                    cmd.Parameters.AddRange(ps);
                    con.Open();
                    cmd.ExecuteNonQuery();
                }
                return true;
            }
            catch (Exception)
            {
                Msg("The operation failed. No changes were saved.", false);
                return false;
            }
        }

        protected void btnSearch_Click(object sender, EventArgs e)
        {
            gvBooks.EditIndex = -1;
            BindBooks();
        }

        protected void btnLogout_Click(object sender, EventArgs e)
        {
            Session.Clear();
            Session.Abandon();
            Response.Redirect("Login.aspx", false);
        }

        protected void btnAdd_Click(object sender, EventArgs e)
        {
            if (!RequireAdmin()) return;
            pnlAdd.Visible = true;
        }

        protected void btnCancelAdd_Click(object sender, EventArgs e)
        {
            pnlAdd.Visible = false;
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            if (!RequireAdmin()) return;
            string title = txtTitle.Text.Trim();
            string author = txtAuthor.Text.Trim();
            decimal price;
            if (title == "" || author == "" || !decimal.TryParse(txtPrice.Text.Trim(), out price) || price <= 0)
            {
                Msg("Enter a title, an author and a price greater than 0.", false);
                return;
            }
            if (Exec("INSERT INTO Books (Title, Author, Price) VALUES (@t,@a,@p)",
                new SqlParameter("@t", title), new SqlParameter("@a", author), new SqlParameter("@p", price)))
            {
                txtTitle.Text = ""; txtAuthor.Text = ""; txtPrice.Text = "";
                pnlAdd.Visible = false;
                Msg("Book added successfully.", true);
                BindBooks();
            }
        }

        protected void gvBooks_RowEditing(object sender, GridViewEditEventArgs e)
        {
            if (!RequireAdmin()) return;
            gvBooks.EditIndex = e.NewEditIndex;
            BindBooks();
        }

        protected void gvBooks_RowCancelingEdit(object sender, GridViewCancelEditEventArgs e)
        {
            gvBooks.EditIndex = -1;
            BindBooks();
        }

        protected void gvBooks_RowUpdating(object sender, GridViewUpdateEventArgs e)
        {
            if (!RequireAdmin()) return;
            int id = (int)gvBooks.DataKeys[e.RowIndex].Value;
            string title = Convert.ToString(e.NewValues["Title"]).Trim();
            string author = Convert.ToString(e.NewValues["Author"]).Trim();
            decimal price;
            if (title == "" || author == "" || !decimal.TryParse(Convert.ToString(e.NewValues["Price"]).Trim(), out price) || price <= 0)
            {
                Msg("Enter a title, an author and a price greater than 0.", false);
                return;
            }
            if (Exec("UPDATE Books SET Title=@t, Author=@a, Price=@p WHERE BookId=@id",
                new SqlParameter("@t", title), new SqlParameter("@a", author), new SqlParameter("@p", price), new SqlParameter("@id", id)))
            {
                gvBooks.EditIndex = -1;
                Msg("Book updated successfully.", true);
                BindBooks();
            }
        }

        protected void gvBooks_RowDeleting(object sender, GridViewDeleteEventArgs e)
        {
            if (!RequireAdmin()) return;
            int id = (int)gvBooks.DataKeys[e.RowIndex].Value;
            if (Exec("DELETE FROM Books WHERE BookId=@id", new SqlParameter("@id", id)))
            {
                Msg("Book deleted.", true);
                BindBooks();
            }
        }

        protected void gvBooks_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow && e.Row.Cells.Count > 4)
            {
                foreach (Control c in e.Row.Cells[4].Controls)
                {
                    Button b = c as Button;
                    if (b != null && b.Text == "Delete")
                        b.OnClientClick = "if(!confirm('Delete this book?')) return false;";
                }
            }
        }
    }
}