using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace DBoperationProject
{
    public partial class DBwebpage : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if(!IsPostBack)
            {
                grid();

            }
        }
        public void grid()
        {
            string query = "select * from registrationtable";
            Dboperation db = new Dboperation();
            DataTable dt = db.exetable(query);
            GridView1.DataSource = dt;
            GridView1.DataBind();
        }

        protected void Button1_Click(object sender, EventArgs e)
        {
            if (Button1.Text == "SUBMIT")
            {


                string query = "insert into registrationtable values('" + TextBox1.Text + "','" + TextBox2.Text + "','" + TextBox3.Text + "','" + TextBox4.Text + "')";
                Dboperation db = new Dboperation();
                db.exenonquery(query);

            }
            else
            {
                int id = Convert.ToInt32(Session["reg_id"]);
                string query = "update registrationtable set NAME='" + TextBox1.Text + "', AGE=" + TextBox2.Text +", EMAIL='" + TextBox3.Text + "', PASSWORD='" + TextBox4.Text + "' where  reg_id=" + id;

                Dboperation db = new Dboperation();
                db.exenonquery(query);
            }
            TextBox1.Text = "";
            TextBox2.Text = "";
            TextBox3.Text = "";
            TextBox4.Text = "";

            grid();
        }
        
        protected void LinkButton2_Click(object sender, EventArgs e)
        {
            int reg_id = Convert.ToInt32((sender as LinkButton).CommandArgument);
            int id = Convert.ToInt32((sender as LinkButton).CommandArgument);
            Session["reg_id"] = id;
            string qry = "select * from registrationtable where reg_id='" + reg_id + "'";
            Dboperation db = new Dboperation();
            DataTable dt = db.exetable(qry);
            if (dt.Rows.Count > 0)
            {
                TextBox1.Text = dt.Rows[0][1].ToString();
                TextBox2.Text = dt.Rows[0][2].ToString();
                TextBox3.Text = dt.Rows[0][3].ToString();
                TextBox4.Text = dt.Rows[0][4].ToString();

            }
            Button1.Text = "update";

            grid();
        }
        protected void LinkButton3_Click(object sender, EventArgs e)
        {
            int id = Convert.ToInt32((sender as LinkButton).CommandArgument);
            string qry = "delete registrationtable where reg_id='" + id + "'";
            Dboperation db = new Dboperation();
            db.exenonquery(qry);

            grid();
        }

        protected void GridView1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        protected void Button2_Click(object sender, EventArgs e)
        {
            string qry= "select * from registrationtable where name='" + TextBox5.Text+"'";
            Dboperation db = new Dboperation();
            DataSet ds = db.exedataset(qry);
            GridView1.DataSource = ds.Tables[0];
            GridView1.DataBind();
        }

        protected void Button3_Click(object sender, EventArgs e)
        {
            string query = "select count(*) from registrationtable";
            Dboperation db = new Dboperation();
            object ob = db.exescalar(query);
            Button3.Text = ob.ToString();
        }
    }
}