using System;
using System.Data.SqlClient;
using System.Drawing;

namespace BookStore
{
    public partial class Login : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e) { }

        protected void btnLogin_Click(object sender, EventArgs e)
        {
            if (!Page.IsValid) return;
            bool ok = false;
            string role = "";
            try
            {
                using (SqlConnection con = Helper.GetConnection())
                {
                    con.Open();
                    SqlCommand cmd = new SqlCommand("SELECT PasswordHash, Role FROM Users WHERE Username=@u", con);
                    cmd.Parameters.AddWithValue("@u", txtUsername.Text.Trim());
                    using (SqlDataReader r = cmd.ExecuteReader())
                    {
                        if (r.Read() && Helper.VerifyPassword(txtPassword.Text, r.GetString(0)))
                        {
                            ok = true;
                            role = r.GetString(1);
                        }
                    }
                }
            }
            catch (Exception)
            {
                lblMessage.ForeColor = Color.Red;
                lblMessage.Text = "Something went wrong. Please try again.";
                return;
            }
            if (ok)
            {
                Session["Username"] = txtUsername.Text.Trim();
                Session["Role"] = role;
                Response.Redirect("Books.aspx", false);
            }
            else
            {
                lblMessage.ForeColor = Color.Red;
                lblMessage.Text = "Invalid username or password.";
            }
        }
    }
}