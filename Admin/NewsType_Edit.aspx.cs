using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;

public partial class Admin_NewsType_Edit : System.Web.UI.Page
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
                  //  Response.Redirect("menu.aspx?error=201&ID=" + AccountTxt_D);
                }
            }

            string SQLtxt = "";
            string indexTxt = "";

            if (Request.QueryString["index"] != null || Request.QueryString["index"] != "")
            {

                indexTxt = mySecurity.Decrypt(Request.QueryString["index"]);

                SQLtxt = string.Format(@" select * from NewsType where NTypeCode='{0}' ", indexTxt);

                SearchTableClass SearchTable = new SearchTableClass();
                DataTable MyDataTable = SearchTable.SearchTable(SQLtxt);

                NewsTypeNoLb.Text = MyDataTable.Rows[0]["NTypeCode"].ToString();
                NTypeName.Text = MyDataTable.Rows[0]["NTypeName"].ToString();
                NTypeTxt.Text = MyDataTable.Rows[0]["NTypeTxt"].ToString();

                NuTxt.Text = MyDataTable.Rows[0]["Nu"].ToString();
                Status.SelectedValue = MyDataTable.Rows[0]["Status"].ToString();

                SQLtxt = "";
                MyDataTable.Dispose();

            }

            
        }
        //=======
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
        Response.Redirect("NewsType_Show.aspx?ID=" + AccountTxt_D + "&PageIndex=" + PageIndexTxt);
    }
    protected void Button2_Click(object sender, EventArgs e)
    {
        //清除欄位
        NTypeName.Text="";
        NTypeTxt.Text="";
        NuTxt.Text = "";

    }
    protected void Button1_Click(object sender, EventArgs e)
    {
        //修改資料

        StringClass StringClass;
        String ErrorMessageTxt = "";

        int isokint = 12;

        //NTypeName
        if (NTypeName.Text == "")
        {
            ClientScript.RegisterStartupScript(GetType(), "fail", "alert('" + "請輸入最新消息類別名稱" + "');", true);
            isokint = isokint - 1; //3
        }
        else
        {
            StringClass = new StringClass(NTypeName.Text, 3);
            ErrorMessageTxt = StringClass.ErrorMessage;
            if (ErrorMessageTxt != "")
            {
                ClientScript.RegisterStartupScript(GetType(), "fail", "alert('" + ErrorMessageTxt + "');", true);
                isokint = isokint - 1; //3
            }
        }

        //NTypeTxt
        if (NTypeTxt.Text != "")
        {
            StringClass = new StringClass(NTypeTxt.Text, 9);
            ErrorMessageTxt = StringClass.ErrorMessage;
            if (ErrorMessageTxt != "")
            {
                ClientScript.RegisterStartupScript(GetType(), "fail", "alert('" + ErrorMessageTxt + "');", true);
                isokint = isokint - 1; //6
            }
        }


        //NuTxt
        if (NuTxt.Text == "")
        {
            ClientScript.RegisterStartupScript(GetType(), "fail", "alert('" + "請輸入排序數據" + "');", true);
            isokint = isokint - 1; //3
        }
        else
        {

            StringClass = new StringClass(NuTxt.Text, 6);
            ErrorMessageTxt = StringClass.ErrorMessage;
            if (ErrorMessageTxt != "")
            {
                ClientScript.RegisterStartupScript(GetType(), "fail", "alert('" + ErrorMessageTxt + "');", true);
                isokint = isokint - 1; //3
            }

        }

        if (isokint != 12)
        {

        }
        else 
        {

            String rootWebConfigTxt = System.Configuration.ConfigurationManager.ConnectionStrings["MyDBConnectionString"].ToString();
            SqlConnection conn = new SqlConnection(rootWebConfigTxt);

            conn.Open();

            SqlCommand Command = new SqlCommand(@"Update NewsType set NTypeName=@NTypeName,NTypeTxt=@NTypeTxt,ModifyDate=GetDate(),EditUser=@EditUser,Nu=@Nu,Status=@Status where NTypeCode=@NTypeCode ", conn);

            Command.Parameters.Add("@NTypeName", SqlDbType.NVarChar, 100, "NTypeName").Value = NTypeName.Text;
            Command.Parameters.Add("@NTypeTxt", SqlDbType.NVarChar, 400, "NTypeTxt").Value = NTypeTxt.Text;
            Command.Parameters.Add("@EditUser", SqlDbType.NVarChar, 30, "EditUser").Value = Convert.ToString(ViewState["AccountID"]);
            Command.Parameters.Add("@Nu", SqlDbType.Int, 4, "Nu").Value = Convert.ToInt32(NuTxt.Text);
            Command.Parameters.Add("@Status", SqlDbType.Int, 4, "Status").Value = Status.SelectedValue;
            Command.Parameters.Add("@NTypeCode", SqlDbType.NVarChar, 100, "NTypeCode").Value = NewsTypeNoLb.Text;
            Command.ExecuteNonQuery();

            conn.Close();

            Session["AccountID"] = Convert.ToString(ViewState["AccountID"]);
            Session["AccountNoTxt1"] = Convert.ToString(ViewState["AccountNoTxt1"]);

            Security mySecurity = new Security();

            string AccountTxt_D = "";
            AccountTxt_D = mySecurity.Encrypt(Convert.ToString(ViewState["AccountID"]));

            //===========記錄檔======================
            string AccountTxt = Convert.ToString(ViewState["AccountID"]);
            string IpTxt = "";
            string AcctionTxt = "修改一筆消息類別資料(" + NewsTypeNoLb.Text + "；類別名稱為：" + NTypeName.Text + ")。";
            IpTxt = HttpContext.Current.Request.UserHostAddress;
            EventClass EventClass = new EventClass(AccountTxt, Convert.ToString(ViewState["AccountNoTxt1"]), PageName, AcctionTxt, IpTxt);
            //=================================

            ClientScript.RegisterStartupScript(GetType(), "fail", "alert('" + "變更資料儲存完成" + "');", true);

        
        }

        //=============

    }

}