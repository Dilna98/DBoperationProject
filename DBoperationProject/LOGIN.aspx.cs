using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace DBoperationProject
{
    public partial class LOGIN : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                Label3.Visible = false;
            }
        }

        protected void Button1_Click(object sender, EventArgs e)
        {
            string query = "select * from registrationtable where EMAIL='" + TextBox1.Text + "' and PASSWORD='" + TextBox2.Text + "'";
            Dboperation db = new Dboperation();
            SqlDataReader dr = db.exereader(query);

            if(dr.Read())
            {
                Session["reg_id"] = dr["reg_id"].ToString();
                Response.Redirect("HOME.aspx");

            }
            else
            {
                Label3.Visible = true;
                Label3.Text = "invalid username and password";

            }
            dr.Close();

        
    }
    }
}