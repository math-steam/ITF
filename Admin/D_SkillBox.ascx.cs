using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;

public partial class Admin_D_SkillBox : System.Web.UI.UserControl
{
    protected void Page_Load(object sender, EventArgs e)
    {
        string indexTxt = "";
        if (IsPostBack != true)
        {

            ViewState["DegreeNoTxt2"] = Convert.ToString(Session["DegreeNoTxt2"]);
            indexTxt = Convert.ToString(ViewState["DegreeNoTxt2"]);

            string AccountTxt = "";
            AccountTxt = Request.QueryString["ID"];

            Security mySecurity = new Security();

            string AccountTxt_D = "";

            AccountTxt_D = mySecurity.Encrypt(Convert.ToString(Session["AccountID"]));
            ViewState["AccountID"] = Convert.ToString(Session["AccountID"]);
            ViewState["AccountNoTxt1"] = Convert.ToString(Session["AccountNoTxt1"]);

            string SQLtxt1 = string.Format(@"Select Skill_Set2.SkillCode 'SkillCode',Skill_Set2.SkillName 'SkillName' from Skill_Set Skill_Set2 
where Skill_Set2.SkillCode not in(
select Degree_SkillRelated.SkillCode from Degree_SkillRelated Degree_SkillRelated 
join Skill_Set Skill_Set on Skill_Set.SkillCode=Degree_SkillRelated.SkillCode
where Degree_SkillRelated.DegreeCode='{0}' and Skill_Set.Status=1
) order by Skill_Set2.Nu desc ", indexTxt);
                        SearchTableClass SearchTable = new SearchTableClass();
            DataTable MyDataTable = SearchTable.SearchTable(SQLtxt1);
            ListBox2.Items.Clear();
            if (MyDataTable.Rows.Count < 1)
            { 
            
            }
            else
            {
                // ListBox2.Items.Add(new ListItem("==請選擇功能選項==", "0"));
                int i = 0;
                while (i < MyDataTable.Rows.Count)
                {
                    ListBox2.Items.Add(new ListItem(MyDataTable.Rows[i]["SkillName"].ToString(), MyDataTable.Rows[i]["SkillCode"].ToString()));
                    i++;
                }

            }

            SQLtxt1 = "";
            SQLtxt1 = string.Format(@"Select Skill_Set.SkillCode 'SkillCode',Skill_Set.SkillName 'SkillName' from Skill_Set Skill_Set
join Degree_SkillRelated Degree_SkillRelated on Degree_SkillRelated.SkillCode=Skill_Set.SkillCode 
where Degree_SkillRelated.DegreeCode='{0}' and Skill_Set.Status=1
order by Skill_Set.Nu desc  ", indexTxt);
            SearchTableClass SearchTable3 = new SearchTableClass();
            DataTable MyDataTable3 = SearchTable3.SearchTable(SQLtxt1);
            ListBox1.Items.Clear();
            if (MyDataTable3.Rows.Count < 1)
            {

                // ListBox2.Items.Add(new ListItem("==請增加功能選項==", "0"));

            }
            else
            {
                // ListBox2.Items.Add(new ListItem("==請選擇功能選項==", "0"));
                int i = 0;
                while (i < MyDataTable3.Rows.Count)
                {
                    ListBox1.Items.Add(new ListItem(MyDataTable3.Rows[i]["SkillName"].ToString(), MyDataTable3.Rows[i]["SkillCode"].ToString()));
                    i++;
                }

            }


        }
        else { 
        
        }


    }




    protected void ListBoxChang()
    {
        ViewState["DegreeNoTxt2"] = Convert.ToString(Session["DegreeNoTxt2"]);
        string indexTxt = Convert.ToString(ViewState["DegreeNoTxt2"]);

        string SQLtxt1 = string.Format(@"Select Skill_Set2.SkillCode 'SkillCode',Skill_Set2.SkillName 'SkillName' from Skill_Set Skill_Set2 
where Skill_Set2.SkillCode not in(
select Degree_SkillRelated.SkillCode from Degree_SkillRelated Degree_SkillRelated 
join Skill_Set Skill_Set on Skill_Set.SkillCode=Degree_SkillRelated.SkillCode
where Degree_SkillRelated.DegreeCode='{0}' and Skill_Set.Status=1
) order by Skill_Set2.Nu desc ", indexTxt);
        SearchTableClass SearchTable = new SearchTableClass();
        DataTable MyDataTable = SearchTable.SearchTable(SQLtxt1);
        ListBox2.Items.Clear();
        if (MyDataTable.Rows.Count < 1)
        {

        }
        else
        {
            // ListBox2.Items.Add(new ListItem("==請選擇功能選項==", "0"));
            int i = 0;
            while (i < MyDataTable.Rows.Count)
            {
                ListBox2.Items.Add(new ListItem(MyDataTable.Rows[i]["SkillName"].ToString(), MyDataTable.Rows[i]["SkillCode"].ToString()));
                i++;
            }

        }

        SQLtxt1 = "";
        SQLtxt1 = string.Format(@"Select Skill_Set.SkillCode 'SkillCode',Skill_Set.SkillName 'SkillName' from Skill_Set Skill_Set
join Degree_SkillRelated Degree_SkillRelated on Degree_SkillRelated.SkillCode=Skill_Set.SkillCode 
where Degree_SkillRelated.DegreeCode='{0}' and Skill_Set.Status=1
order by Skill_Set.Nu desc  ", indexTxt);
        SearchTableClass SearchTable3 = new SearchTableClass();
        DataTable MyDataTable3 = SearchTable3.SearchTable(SQLtxt1);
        ListBox1.Items.Clear();
        if (MyDataTable3.Rows.Count < 1)
        {

            // ListBox2.Items.Add(new ListItem("==請增加功能選項==", "0"));

        }
        else
        {
            // ListBox2.Items.Add(new ListItem("==請選擇功能選項==", "0"));
            int i = 0;
            while (i < MyDataTable3.Rows.Count)
            {
                ListBox1.Items.Add(new ListItem(MyDataTable3.Rows[i]["SkillName"].ToString(), MyDataTable3.Rows[i]["SkillCode"].ToString()));
                i++;
            }

        }
    
    }
    protected void Button3_Click(object sender, EventArgs e)
    {
       // ViewState["DegreeNoTxt2"] = Convert.ToString(Session["DegreeNoTxt2"]);
        string indexTxt = Convert.ToString(ViewState["DegreeNoTxt2"]);
        //加入技能
        String rootWebConfigTxt = System.Configuration.ConfigurationManager.ConnectionStrings["MyDBConnectionString"].ToString();
        SqlConnection conn = new SqlConnection(rootWebConfigTxt);
        conn.Open();
        SqlCommand Command1 = new SqlCommand("INSERT Degree_SkillRelated (DegreeCode,SkillCode,Nu,Status) VALUES (@DegreeCode,@SkillCode,1,1)", conn);

        Command1.Parameters.Add("@DegreeCode", SqlDbType.NVarChar, 100, "DegreeCode").Value = indexTxt;
        Command1.Parameters.Add("@SkillCode", SqlDbType.NVarChar, 100, "SkillCode").Value = ListBox2.SelectedValue;
        Command1.ExecuteNonQuery();
        conn.Close();
        ListBoxChang();
    }

    protected void Button4_Click(object sender, EventArgs e)
    {
        //刪除技能
        string indexTxt = Convert.ToString(ViewState["DegreeNoTxt2"]);
        String rootWebConfigTxt = System.Configuration.ConfigurationManager.ConnectionStrings["MyDBConnectionString"].ToString();
        SqlConnection conn = new SqlConnection(rootWebConfigTxt);
        conn.Open();

        SqlCommand Command1 = new SqlCommand("delete Degree_SkillRelated where DegreeCode=@DegreeCode and SkillCode=@SkillCode ", conn);

        Command1.Parameters.Add("@DegreeCode", SqlDbType.NVarChar, 100, "DegreeCode").Value = indexTxt;
        Command1.Parameters.Add("@SkillCode", SqlDbType.NVarChar, 100, "SkillCode").Value = ListBox1.SelectedValue;
        Command1.ExecuteNonQuery();
        conn.Close();
        ListBoxChang();

    }
}