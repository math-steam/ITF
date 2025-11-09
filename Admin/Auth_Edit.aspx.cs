using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;

public partial class Admin_Auth_Edit : System.Web.UI.Page
{

    public string PageName = HttpContext.Current.Request.CurrentExecutionFilePath;

    protected void Page_Load(object sender, EventArgs e)
    {
        if (IsPostBack != true)
        {
            string AccountTxt = "";
            AccountTxt = Request.QueryString["ID"];

            Security mySecurity = new Security();

            string AccountTxt_D = "";

            AccountTxt_D = mySecurity.Encrypt(Convert.ToString(Session["AccountID"]));
            ViewState["AccountID"] = Convert.ToString(Session["AccountID"]);
            ViewState["AccountNoTxt1"] = Convert.ToString(Session["AccountNoTxt1"]);

            if (AccountTxt != AccountTxt_D || Convert.ToString(ViewState["AccountID"]) == "")
            {
                Response.Redirect("Login.aspx");
            }
            else
            {

                PageCheckClass PageCheckData = new PageCheckClass();

                int RowsCountInt = PageCheckData.PageCheck(Convert.ToString(Session["AccountID"]), PageName);
                if (RowsCountInt < 1)
                {
                   // Response.Redirect("menu.aspx?error=201&ID=" + AccountTxt_D);
                }

            }
            

            string indexTxt = "";

            if (Request.QueryString["index"] != null || Request.QueryString["index"] != "")
            {
                indexTxt = mySecurity.Decrypt(Request.QueryString["index"]);

            string SQLtxt = string.Format(@"select PageOptions2.CodeTxt 'CodeTxt',PageOptions2.OptionsName 'OptionsName' from PageOptions PageOptions2 
where PageOptions2.CodeTxt not in(
select PageOptions.CodeTxt from AccountGroups AccountGroups 
join AuthorityRelated AuthorityRelated on AuthorityRelated.GroupsCode=AccountGroups.CodeTxt 
join PageOptions PageOptions on PageOptions.CodeTxt=AuthorityRelated.OptionsCode
where AccountGroups.CodeTxt='{0}' and PageOptions.Status=1)
order by PageOptions2.Nu desc ", indexTxt);
            SearchTableClass SearchTable = new SearchTableClass();
            DataTable MyDataTable = SearchTable.SearchTable(SQLtxt);
            ListBox2.Items.Clear();
            if (MyDataTable.Rows.Count < 1)
            {

               // ListBox2.Items.Add(new ListItem("==請增加功能選項==", "0"));

            }
            else
            {
               // ListBox2.Items.Add(new ListItem("==請選擇功能選項==", "0"));
                int i = 0;
                while (i < MyDataTable.Rows.Count)
                {
                    ListBox2.Items.Add(new ListItem(MyDataTable.Rows[i]["OptionsName"].ToString(), MyDataTable.Rows[i]["CodeTxt"].ToString()));
                    i++;
                }

            }

                SQLtxt = "";
                SQLtxt = string.Format(@"select CodeTxt,GroupsName from AccountGroups where CodeTxt='{0}' ", indexTxt);
                SearchTableClass SearchTable2 = new SearchTableClass();
                DataTable MyDataTable2 = SearchTable2.SearchTable(SQLtxt);

                GroupsNoLb.Text = MyDataTable2.Rows[0]["CodeTxt"].ToString();
                GroupsName.Text = MyDataTable2.Rows[0]["GroupsName"].ToString();

                MyDataTable2.Dispose();

                SQLtxt = "";
                SQLtxt = string.Format(@" select PageOptions.CodeTxt,PageOptions.OptionsName from AccountGroups AccountGroups 
join AuthorityRelated AuthorityRelated on AuthorityRelated.GroupsCode=AccountGroups.CodeTxt 
join PageOptions PageOptions on PageOptions.CodeTxt=AuthorityRelated.OptionsCode
where AccountGroups.CodeTxt='{0}' and PageOptions.Status=1 
order by PageOptions.Nu desc ", GroupsNoLb.Text); 
                SearchTableClass SearchTable3 = new SearchTableClass();
                DataTable MyDataTable3 = SearchTable3.SearchTable(SQLtxt);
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
                        ListBox1.Items.Add(new ListItem(MyDataTable3.Rows[i]["OptionsName"].ToString(), MyDataTable3.Rows[i]["CodeTxt"].ToString()));
                        i++;
                    }

                }



            }




        }
    }
    protected void GoBackBtn_Click(object sender, EventArgs e)
    {
        //回上一頁
        
        string PageIndexTxt = Request.QueryString["PageIndex"];

        Session["AccountID"] = Convert.ToString(ViewState["AccountID"]);
        Session["AccountNoTxt1"] = Convert.ToString(ViewState["AccountNoTxt1"]);
        Security mySecurity = new Security();
        string AccountTxt_D = "";
        AccountTxt_D = mySecurity.Encrypt(Convert.ToString(ViewState["AccountID"]));
        //Server.Transfer("Groups_Show.aspx?ID=" + AccountTxt_D);
        Response.Redirect("Auth_Show.aspx?ID=" + AccountTxt_D + "&PageIndex=" + PageIndexTxt);


    }
    protected void SqlDataSource1_Load(object sender, EventArgs e)
    { 
    //可加入的權限

        string Sql = " select CodeTxt,OptionsName from PageOptions where Status=1 order by Nu desc ";
      //  this.SqlDataSource1.SelectCommand = Sql;
     //   this.SqlDataSource1.SelectCommandType = SqlDataSourceCommandType.Text;
    
    }
    protected void SqlDataSource2_Load(object sender, EventArgs e)
    {
        string Sql = string.Format(@" select PageOptions.CodeTxt,PageOptions.OptionsName from AccountGroups AccountGroups 
join AuthorityRelated AuthorityRelated on AuthorityRelated.GroupsCode=AccountGroups.CodeTxt 
join PageOptions PageOptions on PageOptions.CodeTxt=AuthorityRelated.OptionsCode
where AccountGroups.CodeTxt='' and PageOptions.Status=1 
order by PageOptions.Nu desc ");
     //   this.SqlDataSource1.SelectCommand = Sql;
     //   this.SqlDataSource1.SelectCommandType = SqlDataSourceCommandType.Text;
    
    }

    protected void Button1_Click(object sender, EventArgs e)
    {

        //加入權限

        String rootWebConfigTxt = System.Configuration.ConfigurationManager.ConnectionStrings["MyDBConnectionString"].ToString();
        SqlConnection conn = new SqlConnection(rootWebConfigTxt);
        conn.Open();
        SqlCommand Command1 = new SqlCommand("INSERT AuthorityRelated (GroupsCode,OptionsCode,Status) VALUES (@GroupsCode,@OptionsCode,1)", conn);

        Command1.Parameters.Add("@GroupsCode", SqlDbType.NVarChar, 100, "GroupsCode").Value = GroupsNoLb.Text;
        Command1.Parameters.Add("@OptionsCode", SqlDbType.NVarChar, 100, "OptionsCode").Value = ListBox2.SelectedValue;
        Command1.ExecuteNonQuery();
        conn.Close();
        ListBoxChang();
    }
    protected void Button2_Click(object sender, EventArgs e)
    {
        //減少權限

        String rootWebConfigTxt = System.Configuration.ConfigurationManager.ConnectionStrings["MyDBConnectionString"].ToString();
        SqlConnection conn = new SqlConnection(rootWebConfigTxt);
        conn.Open();
        
        SqlCommand Command1 = new SqlCommand("delete AuthorityRelated where GroupsCode=@GroupsCode and OptionsCode=@OptionsCode ", conn);

        Command1.Parameters.Add("@GroupsCode", SqlDbType.NVarChar, 100, "GroupsCode").Value = GroupsNoLb.Text;
        Command1.Parameters.Add("@OptionsCode", SqlDbType.NVarChar, 100, "OptionsCode").Value = ListBox1.SelectedValue;
        Command1.ExecuteNonQuery();
        conn.Close();
        ListBoxChang();
    }
    protected void ListBoxChang()
    {
                    string indexTxt = "";
                    Security mySecurity = new Security();
                    if (Request.QueryString["index"] != null || Request.QueryString["index"] != "")
                    {
                        indexTxt = mySecurity.Decrypt(Request.QueryString["index"]);

                        string SQLtxt = string.Format(@"select PageOptions2.CodeTxt 'CodeTxt',PageOptions2.OptionsName 'OptionsName' from PageOptions PageOptions2 
                        where PageOptions2.CodeTxt not in(
                        select PageOptions.CodeTxt from AccountGroups AccountGroups 
                        join AuthorityRelated AuthorityRelated on AuthorityRelated.GroupsCode=AccountGroups.CodeTxt 
                        join PageOptions PageOptions on PageOptions.CodeTxt=AuthorityRelated.OptionsCode
                        where AccountGroups.CodeTxt='{0}' and PageOptions.Status=1)
                        order by PageOptions2.Nu desc ", indexTxt);
                        SearchTableClass SearchTable = new SearchTableClass();
                        DataTable MyDataTable = SearchTable.SearchTable(SQLtxt);
                        ListBox2.Items.Clear();
                        if (MyDataTable.Rows.Count < 1)
                        {

                            // ListBox2.Items.Add(new ListItem("==請增加功能選項==", "0"));

                        }
                        else
                        {
                            // ListBox2.Items.Add(new ListItem("==請選擇功能選項==", "0"));
                            int i = 0;
                            while (i < MyDataTable.Rows.Count)
                            {
                                ListBox2.Items.Add(new ListItem(MyDataTable.Rows[i]["OptionsName"].ToString(), MyDataTable.Rows[i]["CodeTxt"].ToString()));
                                i++;
                            }

                        }

                        SQLtxt = "";

                        SQLtxt = string.Format(@" select PageOptions.CodeTxt,PageOptions.OptionsName from AccountGroups AccountGroups 
                        join AuthorityRelated AuthorityRelated on AuthorityRelated.GroupsCode=AccountGroups.CodeTxt 
                        join PageOptions PageOptions on PageOptions.CodeTxt=AuthorityRelated.OptionsCode
                        where AccountGroups.CodeTxt='{0}' and PageOptions.Status=1 
                        order by PageOptions.Nu desc ", GroupsNoLb.Text);
                        SearchTableClass SearchTable3 = new SearchTableClass();
                        DataTable MyDataTable3 = SearchTable3.SearchTable(SQLtxt);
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
                                ListBox1.Items.Add(new ListItem(MyDataTable3.Rows[i]["OptionsName"].ToString(), MyDataTable3.Rows[i]["CodeTxt"].ToString()));
                                i++;
                            }

                        }

                        //===
                    }


    }



}