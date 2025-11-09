using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;

public partial class Admin_NewsType_add : System.Web.UI.Page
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

                CounterClass CounterTxt = new CounterClass();
                string CounterNotxt2 = CounterTxt.NewCounterTxt("/upload/", "NTP", "", "NewsTypeNo", 3, 7, "w");

                ViewState["NewsTypeNoTxt"] = CounterNotxt2;

                NewsTypeNoLb.Text = Convert.ToString(ViewState["NewsTypeNoTxt"]);

            }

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
        Response.Redirect("NewsType_Show.aspx?ID=" + AccountTxt_D);

    }

    protected void Button2_Click(object sender, EventArgs e)
    {
        //清除欄位資料
        NTypeName.Text="";
        NTypeTxt.Text="";
        NuTxt.Text = "";

    }

    protected void Button1_Click(object sender, EventArgs e)
    {
        //新增資料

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

            SqlCommand Command = new SqlCommand("INSERT NewsType (NTypeCode,NTypeName,NTypeTxt,ModifyDate,CreateUser,EditUser,Nu,Status) VALUES (@NTypeCode,@NTypeName,@NTypeTxt,GetDate(),@CreateUser,@EditUser,@Nu,@Status)", conn);

            //NTypeCode,NTypeName,NTypeTxt,ModifyDate,CreateUser,EditUser,Nu,Status
            //@NTypeCode,@NTypeName,@NTypeTxt,GetDate(),@CreateUser,@EditUser,@Nu,@Status

            Command.Parameters.Add("@NTypeCode", SqlDbType.NVarChar, 100, "NTypeCode").Value = NewsTypeNoLb.Text;
            Command.Parameters.Add("@NTypeName", SqlDbType.NVarChar, 100, "NTypeName").Value = NTypeName.Text;
            Command.Parameters.Add("@NTypeTxt", SqlDbType.NVarChar, 400, "NTypeTxt").Value = NTypeTxt.Text;
            Command.Parameters.Add("@CreateUser", SqlDbType.NVarChar, 30, "CreateUser").Value = Convert.ToString(ViewState["AccountID"]);
            Command.Parameters.Add("@EditUser", SqlDbType.NVarChar, 30, "EditUser").Value = Convert.ToString(ViewState["AccountID"]);
            Command.Parameters.Add("@Nu", SqlDbType.Int, 4, "Nu").Value = Convert.ToInt32(NuTxt.Text);
            Command.Parameters.Add("@Status", SqlDbType.Int, 4, "Status").Value = Status.SelectedValue;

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
            string AcctionTxt = "新增最新消息類別(" + NewsTypeNoLb.Text + "；名稱為：" + NTypeName.Text +")。";
            IpTxt = HttpContext.Current.Request.UserHostAddress;
            EventClass EventClass = new EventClass(AccountTxt, Convert.ToString(ViewState["AccountNoTxt1"]), PageName, AcctionTxt, IpTxt);
            //=================================

            Response.Redirect("NewsType_Show.aspx?ID=" + AccountTxt_D);
        }

        //====
    }

}