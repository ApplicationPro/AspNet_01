using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data.SqlClient;

namespace AspNet_01.Account
{
    public partial class SignUp : System.Web.UI.Page
    {
        SqlConnection MyConnection = new SqlConnection(@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=|DataDirectory|\Users.mdf;Integrated Security=True");
        protected void Page_Load(object sender, EventArgs e)
        {
            if (MyConnection.State == ConnectionState.Open)
            {
                MyConnection.Close();
            }
            MyConnection.Close();
        }

        protected void btnSignUp_Click(object sender, EventArgs e)
        {
            MyConnection.Open();
            string SignUp_query = "INSERT INTO tblUsers VALUES('" + txtUserName.Text + "','" + txtPassword.Text + "','" + txtEMail.Text + "')";
            SqlCommand Mycmd = new SqlCommand(SignUp_query, MyConnection);
            Mycmd.ExecuteNonQuery();
            MyConnection.Close();

            Response.Write("<script>alert('Hello ' + '" + txtUserName.Text + "');</script>");
            ResetData();
        }
        protected void ResetData()
        {
            txtUserName.Text = string.Empty;
            txtPassword.Text = string.Empty;
            txtEMail.Text = string.Empty;
            txtEMail.Text = string.Empty;
        }
    }
}