using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;


public partial class Admin_Location_Account : System.Web.UI.Page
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
                    Response.Redirect("menu.aspx?error=201&ID=" + AccountTxt_D);
                }

            }


            string indexTxt = "";

            string SQLtxt = "select CodeTxt,GroupsName from AccountGroups where status=1 order by Nu desc ";
            SearchTableClass SearchTable = new SearchTableClass();
            DataTable MyDataTable = SearchTable.SearchTable(SQLtxt);
            GroupsDL.Items.Clear();
            if (MyDataTable.Rows.Count < 1)
            {

                GroupsDL.Items.Add(new ListItem("==請選擇群組==", "0"));

            }
            else
            {
                GroupsDL.Items.Add(new ListItem("==請選擇群組==", "0"));
                int i = 0;
                while (i < MyDataTable.Rows.Count)
                {
                    GroupsDL.Items.Add(new ListItem(MyDataTable.Rows[i]["GroupsName"].ToString(), MyDataTable.Rows[i]["CodeTxt"].ToString()));
                    i++;
                }

            }




            /*
             select Account.AutoNo 'CodeTxt',Account.AccountName 'OptionsName' from Account Account 
            join LctAccountRelated LctAccountRelated on LctAccountRelated.AccountNo=Account.AutoNo 
            where LctAccountRelated.LctCode ='009' 
              */
            if (Request.QueryString["index"] != null || Request.QueryString["index"] != "")
            {
                indexTxt = mySecurity.Decrypt(Request.QueryString["index"]);

                SQLtxt = "";
                SQLtxt = string.Format(@"select LctName from LocationData where LctCode='{0}' ", indexTxt);
                SearchTableClass SearchTable2 = new SearchTableClass();
                DataTable MyDataTable2 = SearchTable2.SearchTable(SQLtxt);

                Label1.Text = MyDataTable2.Rows[0]["LctName"].ToString();

                MyDataTable2.Dispose();


                SQLtxt = "";
                SQLtxt = string.Format(@" select Account.AutoNo 'CodeTxt',Account.AccountName 'OptionsName' from Account Account 
            join LctAccountRelated LctAccountRelated on LctAccountRelated.AccountNo=Account.AutoNo 
            where LctAccountRelated.LctCode ='{0}' ", indexTxt);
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
                //==========





                MyDataTable3.Dispose();
            }
            SQLtxt = "";
            MyDataTable.Dispose();
            

            //====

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
        Response.Redirect("LocationData_Show.aspx?ID=" + AccountTxt_D + "&PageIndex=" + PageIndexTxt);

    }
    protected void Button1_Click(object sender, EventArgs e)
    {
        //加入帳號
        string indexTxt = "";
        Security mySecurity = new Security();
        indexTxt = mySecurity.Decrypt(Request.QueryString["index"]);

        String rootWebConfigTxt = System.Configuration.ConfigurationManager.ConnectionStrings["MyDBConnectionString"].ToString();
        SqlConnection conn = new SqlConnection(rootWebConfigTxt);
        conn.Open();
        SqlCommand Command1 = new SqlCommand("INSERT LctAccountRelated (LctCode,AccountNo,Status) VALUES (@LctCode,@AccountNo,1)", conn);

        Command1.Parameters.Add("@LctCode", SqlDbType.NVarChar, 100, "LctCode").Value = indexTxt;
        Command1.Parameters.Add("@AccountNo", SqlDbType.Int, 4, "AccountNo").Value = ListBox2.SelectedValue;
        Command1.ExecuteNonQuery();
        conn.Close();


        ListBoxChang();

    }
    protected void Button2_Click(object sender, EventArgs e)
    {
        //刪除帳號
        string indexTxt = "";
        Security mySecurity = new Security();
        indexTxt = mySecurity.Decrypt(Request.QueryString["index"]);

        String rootWebConfigTxt = System.Configuration.ConfigurationManager.ConnectionStrings["MyDBConnectionString"].ToString();
        SqlConnection conn = new SqlConnection(rootWebConfigTxt);
        conn.Open();

        SqlCommand Command1 = new SqlCommand("delete LctAccountRelated where LctCode=@LctCode and AccountNo=@AccountNo ", conn);

        Command1.Parameters.Add("@LctCode", SqlDbType.NVarChar, 100, "LctCode").Value = indexTxt;
        Command1.Parameters.Add("@AccountNo", SqlDbType.Int,4, "AccountNo").Value = ListBox1.SelectedValue;
        Command1.ExecuteNonQuery();
        conn.Close();

        ListBoxChang();

    }

    protected void ListBoxChang()
    {
        Security mySecurity = new Security();
        string indexTxt = "";
        string SQLtxt = "";

        if (Request.QueryString["index"] != null || Request.QueryString["index"] != "")
        {
            indexTxt = mySecurity.Decrypt(Request.QueryString["index"]);
            
            SQLtxt = string.Format(@" select Account.AutoNo 'CodeTxt',Account.AccountName 'OptionsName' from Account Account 
            join LctAccountRelated LctAccountRelated on LctAccountRelated.AccountNo=Account.AutoNo 
            where LctAccountRelated.LctCode ='{0}' ", indexTxt);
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
            //==========

            MyDataTable3.Dispose();

            if (GroupsDL.SelectedValue != "0")
            {


                /*
    select Account.AutoNo 'CodeTxt',Account.AccountName 'OptionsName' from Account Account 
    join AAccountRelated AAccountRelated on AAccountRelated.AccountNo=Account.AutoNo
    where AAccountRelated.GroupsCode='G0000008' 
    and AAccountRelated.AccountNo not in(
    select AccountNo from LctAccountRelated LctAccountRelated where LctAccountRelated.LctCode='009'
    ) and Account.Status=1             
                 */


                SQLtxt = string.Format(@"select Account.AutoNo 'CodeTxt',Account.AccountName 'OptionsName' from Account Account 
    join AAccountRelated AAccountRelated on AAccountRelated.AccountNo=Account.AutoNo
    where AAccountRelated.GroupsCode='{0}' 
    and AAccountRelated.AccountNo not in(
    select AccountNo from LctAccountRelated LctAccountRelated where LctAccountRelated.LctCode='{1}'
    ) and Account.Status=1 ", GroupsDL.SelectedValue, indexTxt);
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


            }
            //====

        }
    
    }

    protected void GroupsDL_SelectedIndexChanged(object sender, EventArgs e)
    {
        //選擇群組

        string indexTxt = "";
        Security mySecurity = new Security();

        if (Request.QueryString["index"] != null || Request.QueryString["index"] != "")
        {
            indexTxt = mySecurity.Decrypt(Request.QueryString["index"]);



            if (GroupsDL.SelectedValue != "0")
            {


                /*
    select Account.AutoNo 'CodeTxt',Account.AccountName 'OptionsName' from Account Account 
    join AAccountRelated AAccountRelated on AAccountRelated.AccountNo=Account.AutoNo
    where AAccountRelated.GroupsCode='G0000008' 
    and AAccountRelated.AccountNo not in(
    select AccountNo from LctAccountRelated LctAccountRelated where LctAccountRelated.LctCode='009'
    ) and Account.Status=1             
                 */


                string SQLtxt = string.Format(@"select Account.AutoNo 'CodeTxt',Account.AccountName 'OptionsName' from Account Account 
    join AAccountRelated AAccountRelated on AAccountRelated.AccountNo=Account.AutoNo
    where AAccountRelated.GroupsCode='{0}' 
    and AAccountRelated.AccountNo not in(
    select AccountNo from LctAccountRelated LctAccountRelated where LctAccountRelated.LctCode='{1}'
    ) and Account.Status=1 ", GroupsDL.SelectedValue, indexTxt);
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


            }
            else {
                string SQLtxt = string.Format(@"select Account.AutoNo 'CodeTxt',Account.AccountName 'OptionsName' from Account Account 
    join AAccountRelated AAccountRelated on AAccountRelated.AccountNo=Account.AutoNo
    where AAccountRelated.GroupsCode='{0}' 
    and AAccountRelated.AccountNo not in(
    select AccountNo from LctAccountRelated LctAccountRelated where LctAccountRelated.LctCode='{1}'
    ) and Account.Status=1 ", GroupsDL.SelectedValue, indexTxt);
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
            //===
            }
            //=====
        }







     

        //ListBox2



    }



}