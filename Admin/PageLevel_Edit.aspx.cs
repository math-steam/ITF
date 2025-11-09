using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;

public partial class Admin_PageLevel_Edit : System.Web.UI.Page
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

            if (Request.QueryString["index"]!=null || Request.QueryString["index"]!="")
            {
                indexTxt = mySecurity.Decrypt(Request.QueryString["index"]);

                string SQLtxt = string.Format(@"select * from PageLevel where AutoNo={0}",indexTxt);

                SearchTableClass SearchTable2 = new SearchTableClass();
                DataTable MyDataTable2 = SearchTable2.SearchTable(SQLtxt);

                PageLevelNoLb.Text = MyDataTable2.Rows[0]["CodeTxt"].ToString();
                LevelName.Text = MyDataTable2.Rows[0]["LevelName"].ToString();
                FirstLast.SelectedValue = MyDataTable2.Rows[0]["FirstLast"].ToString();
                NuTxt.Text = MyDataTable2.Rows[0]["Nu"].ToString();
                Status.SelectedValue = MyDataTable2.Rows[0]["Status"].ToString();

                MyDataTable2.Dispose();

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
        Response.Redirect("PageLevel_Show.aspx?ID=" + AccountTxt_D + "&PageIndex=" + PageIndexTxt);

    }
    protected void Button1_Click(object sender, EventArgs e)
    {
        //修改資料

        StringClass StringClass;
        String ErrorMessageTxt = "";

        int isokint = 12;

        if (LevelName.Text == "")
        {
            ClientScript.RegisterStartupScript(GetType(), "fail", "alert('" + "請輸入頁面層次名稱" + "');", true);
            isokint = isokint - 1; //1
        }
        else
        {

            StringClass = new StringClass(LevelName.Text, 3);
            ErrorMessageTxt = StringClass.ErrorMessage;
            if (ErrorMessageTxt != "")
            {
                ClientScript.RegisterStartupScript(GetType(), "fail", "alert('" + ErrorMessageTxt + "');", true);
                isokint = isokint - 1; //1
            }

        }

        //===

        if (NuTxt.Text == "")
        {
            ClientScript.RegisterStartupScript(GetType(), "fail", "alert('" + "請輸入排序數據" + "');", true);
            isokint = isokint - 1; //2
        }
        else
        {

            StringClass = new StringClass(NuTxt.Text, 6);
            ErrorMessageTxt = StringClass.ErrorMessage;
            if (ErrorMessageTxt != "")
            {
                ClientScript.RegisterStartupScript(GetType(), "fail", "alert('" + ErrorMessageTxt + "');", true);
                isokint = isokint - 1; //2
            }

        }

        //===
        if (isokint != 12)
        {

        }
        else
        {
            Security mySecurity = new Security();
            string indexTxt = mySecurity.Decrypt(Request.QueryString["index"]);

            String rootWebConfigTxt = System.Configuration.ConfigurationManager.ConnectionStrings["MyDBConnectionString"].ToString();
            SqlConnection conn = new SqlConnection(rootWebConfigTxt);

            conn.Open();

            SqlCommand Command = new SqlCommand("Update PageLevel set CodeTxt=@CodeTxt,LevelName=@LevelName,FirstLast=@FirstLast,ModifyDate=GetDate(),EditUser=@EditUser,Nu=@Nu,Status=@Status where AutoNo=@AutoNo ", conn);

            Command.Parameters.Add("@CodeTxt", SqlDbType.NVarChar, 100, "CodeTxt").Value = PageLevelNoLb.Text;
            Command.Parameters.Add("@LevelName", SqlDbType.NVarChar, 50, "LevelName").Value = LevelName.Text;
            Command.Parameters.Add("@FirstLast", SqlDbType.Int, 4, "FirstLast").Value = FirstLast.SelectedValue;
            Command.Parameters.Add("@EditUser", SqlDbType.NVarChar, 30, "EditUser").Value = Convert.ToString(ViewState["AccountID"]);
            Command.Parameters.Add("@Nu", SqlDbType.Int, 4, "Nu").Value = Convert.ToInt32(NuTxt.Text);
            Command.Parameters.Add("@Status", SqlDbType.Int, 4, "Status").Value = Status.SelectedValue;
            Command.Parameters.Add("@AutoNo", SqlDbType.Int, 4, "AutoNo").Value = Convert.ToInt32(indexTxt);

            Command.ExecuteNonQuery();

            conn.Close();

            Session["AccountID"] = Convert.ToString(ViewState["AccountID"]);
            Session["AccountNoTxt1"] = Convert.ToString(ViewState["AccountNoTxt1"]);

            string AccountTxt_D = "";
            AccountTxt_D = mySecurity.Encrypt(Convert.ToString(ViewState["AccountID"]));

            //===========記錄檔======================
            string AccountTxt = Convert.ToString(ViewState["AccountID"]);
            string IpTxt = "";
            string AcctionTxt = "修改一筆頁面層次(" + PageLevelNoLb.Text + "；名稱為：" + LevelName.Text + ")。";
            IpTxt = HttpContext.Current.Request.UserHostAddress;
            EventClass EventClass = new EventClass(AccountTxt, Convert.ToString(ViewState["AccountNoTxt1"]), PageName, AcctionTxt, IpTxt);
            //=================================

            ClientScript.RegisterStartupScript(GetType(), "fail", "alert('" + "變更資料儲存完成" + "');", true);

        }


    }
    protected void Button2_Click(object sender, EventArgs e)
    {
        //清除欄位資料

        LevelName.Text="";
        NuTxt.Text = "";


    }
}