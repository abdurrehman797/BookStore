using System;
using System.Data.SqlClient;
using System.Drawing;

namespace BookStore
{
    public partial class Signup : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e) { }

        protected void btnRegister_Click(object sender, EventArgs e)
        {
            if (!Page.IsValid) return;
            try
            {
                using (SqlConnection con = Helper.GetConnection())
                {
                    con.Open();
                    SqlCommand chk = new SqlCommand("SELECT COUNT(*) FROM Users WHERE Username=@u", con);
                    chk.Parameters.AddWithValue("@u", txtUsername.Text.Trim());
                    if ((int)chk.ExecuteScalar() > 0)
                    {
                        lblMessage.ForeColor = Color.Red;
                        lblMessage.Text = "Username already exists.";
                        return;
                    }
                    SqlCommand cmd = new SqlCommand("INSERT INTO Users (FullName, Email, Username, PasswordHash) VALUES (@f,@e,@u,@p)", con);
                    cmd.Parameters.AddWithValue("@f", txtFullName.Text.Trim());
                    cmd.Parameters.AddWithValue("@e", txtEmail.Text.Trim());
                    cmd.Parameters.AddWithValue("@u", txtUsername.Text.Trim());
                    cmd.Parameters.AddWithValue("@p", Helper.HashPassword(txtPassword.Text));
                    cmd.ExecuteNonQuery();
                }
                lblMessage.ForeColor = Color.Green;
                lblMessage.Text = "Registration successful. You can now log in.";
            }
            catch (Exception)
            {
                lblMessage.ForeColor = Color.Red;
                lblMessage.Text = "Something went wrong. Please try again.";
            }
        }
    }
}