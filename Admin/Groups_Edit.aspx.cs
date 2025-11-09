using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;


public partial class Admin_Groups_Edit : System.Web.UI.Page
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

            if (AccountTxt != AccountTxt_D || ViewState["AccountID"] == "")
            {
                Server.Transfer("Login.aspx");
            }
            else
            {

                PageCheckClass PageCheckData = new PageCheckClass();

                int RowsCountInt = PageCheckData.PageCheck(Convert.ToString(Session["AccountID"]), PageName);
                if (RowsCountInt < 1)
                {
                   // Response.Redirect("menu.aspx?error=201&ID=" + AccountTxt_D);
                }


                string indexTxt = mySecurity.Decrypt(Request.QueryString["index"]);

                string SQLtxt = string.Format("select * from AccountGroups where CodeTxt='{0}'", indexTxt);
                SearchTableClass SearchTable = new SearchTableClass();
                DataTable MyDataTable = SearchTable.SearchTable(SQLtxt);

                string CounterNotxt2 = MyDataTable.Rows[0]["CodeTxt"].ToString();

                ViewState["GroupsNoTxt"] = CounterNotxt2;

                GroupsNoLb.Text = Convert.ToString(ViewState["GroupsNoTxt"]);
                GroupsName_txt.Text=MyDataTable.Rows[0]["GroupsName"].ToString();
                DataTxt1_txt.Text=MyDataTable.Rows[0]["DataTxt1"].ToString();
                DataTxt2_txt.Text=MyDataTable.Rows[0]["DataTxt2"].ToString();
                Nu_Txt.Text=MyDataTable.Rows[0]["Nu"].ToString();

                Status.SelectedValue = MyDataTable.Rows[0]["Status"].ToString();

            }

            //====
        
        }


    }
    protected void GoBackBtn_Click(object sender, EventArgs e)
    {
        //回上一頁

        Session["AccountID"] = Convert.ToString(ViewState["AccountID"]);
        Session["AccountNoTxt1"] = Convert.ToString(ViewState["AccountNoTxt1"]);
        Security mySecurity = new Security();
        string AccountTxt_D = "";
        AccountTxt_D = mySecurity.Encrypt(Convert.ToString(ViewState["AccountID"]));
        //Server.Transfer("Groups_Show.aspx?ID=" + AccountTxt_D);
        Response.Redirect("Groups_Show.aspx?ID=" + AccountTxt_D);

    }

    protected void Button1_Click(object sender, EventArgs e)
    {
        //修改資料
        StringClass StringClass;
        String ErrorMessageTxt = "";

                int isokint = 5;

        if (GroupsName_txt.Text == "")
        {
            ClientScript.RegisterStartupScript(GetType(), "fail", "alert('" + "請輸入帳號群組名稱" + "');", true);
            isokint = isokint - 1; //1
        }
        else
        {

            StringClass = new StringClass(GroupsName_txt.Text, 7);
            ErrorMessageTxt = StringClass.ErrorMessage;
            if (ErrorMessageTxt != "")
            {
                ClientScript.RegisterStartupScript(GetType(), "fail", "alert('" + ErrorMessageTxt + "');", true);
                isokint = isokint - 1; //1
            }

        }

        //===
        if (DataTxt1_txt.Text!="")
        {
            StringClass = new StringClass(DataTxt1_txt.Text, 7);
            ErrorMessageTxt = StringClass.ErrorMessage;
            if (ErrorMessageTxt != "")
            {
                ClientScript.RegisterStartupScript(GetType(), "fail", "alert('" + ErrorMessageTxt + "');", true);
                isokint = isokint - 1; //2
            }
        }

        //===
        if (DataTxt2_txt.Text != "")
        {
            StringClass = new StringClass(DataTxt2_txt.Text, 7);
            ErrorMessageTxt = StringClass.ErrorMessage;
            if (ErrorMessageTxt != "")
            {
                ClientScript.RegisterStartupScript(GetType(), "fail", "alert('" + ErrorMessageTxt + "');", true);
                isokint = isokint - 1; //3
            }
        }

        //===

        if (Nu_Txt.Text == "")
        {
            ClientScript.RegisterStartupScript(GetType(), "fail", "alert('" + "請輸入排序數據" + "');", true);
            isokint = isokint - 1; //4
        }
        else
        {

            StringClass = new StringClass(Nu_Txt.Text, 6);
            ErrorMessageTxt = StringClass.ErrorMessage;
            if (ErrorMessageTxt != "")
            {
                ClientScript.RegisterStartupScript(GetType(), "fail", "alert('" + ErrorMessageTxt + "');", true);
                isokint = isokint - 1; //4
            }

        }

        //===

        if (isokint != 5)
        {

        }
        else
        {

            Security mySecurity = new Security();
            SearchTableClass SearchTable = new SearchTableClass();

            string indexInt = Convert.ToString(mySecurity.Decrypt(Request.QueryString["index"]));

            String rootWebConfigTxt = System.Configuration.ConfigurationManager.ConnectionStrings["MyDBConnectionString"].ToString();
            SqlConnection conn = new SqlConnection(rootWebConfigTxt);

            conn.Open();
            string SQLtxt = string.Format("update AccountGroups set GroupsName='{0}',DataTxt1='{1}',DataTxt2='{2}',Nu='{3}',Status='{4}',ModifyDate=GETDATE(),EditUser='{5}' where CodeTxt='{6}' ", GroupsName_txt.Text, DataTxt1_txt.Text, DataTxt2_txt.Text, Nu_Txt.Text, Status.SelectedValue, Convert.ToString(ViewState["AccountID"]), indexInt);
            SqlCommand Command = new SqlCommand(SQLtxt, conn);
            Command.ExecuteNonQuery();

            conn.Close();

            Session["AccountID"] = Convert.ToString(ViewState["AccountID"]);
            Session["AccountNoTxt1"] = Convert.ToString(ViewState["AccountNoTxt1"]);


            string AccountTxt_D = "";
            AccountTxt_D = mySecurity.Encrypt(Convert.ToString(ViewState["AccountID"]));

            //===========記錄檔======================
            string AccountTxt = Convert.ToString(ViewState["AccountID"]);
            string IpTxt = "";
            string AcctionTxt = "變更一筆群組帳號(" + GroupsNoLb.Text + ")。";
            IpTxt = HttpContext.Current.Request.UserHostAddress;
            EventClass EventClass = new EventClass(AccountTxt, Convert.ToString(ViewState["AccountNoTxt1"]), PageName, AcctionTxt, IpTxt);
            //=================================


            //Server.Transfer("Groups_Show.aspx?ID=" + AccountTxt_D);
           // Response.Redirect("Groups_Show.aspx?ID=" + AccountTxt_D);

            ClientScript.RegisterStartupScript(GetType(), "fail", "alert('" + "變更資料儲存完成" + "');", true);
        }

        //===

    }

    protected void Button2_Click(object sender, EventArgs e)
    {
        //清除欄位資料

        GroupsName_txt.Text = "";
        DataTxt1_txt.Text = "";
        DataTxt2_txt.Text = "";
        Nu_Txt.Text = "";
    }
}