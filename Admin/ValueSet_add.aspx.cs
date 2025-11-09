using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;

public partial class Admin_ValueSet_add : System.Web.UI.Page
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
                // Server.Transfer("Login.aspx");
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
        //Server.Transfer("Menu.aspx?ID=" + AccountTxt_D);
        Response.Redirect("ValueSet_Show.aspx?ID=" + AccountTxt_D);
    }


    protected void Button2_Click(object sender, EventArgs e)
    {
        //清除欄位
        ValueName.Text="";
        Value_1txt.Text="";
        Value_2txt.Text="";
        Value_3txt.Text="";
        ContactTxt.Text = "";

    }
    protected void Button1_Click(object sender, EventArgs e)
    {
        //新增資料
        StringClass StringClass;
        String ErrorMessageTxt = "";

        int isokint = 12;

        //ValueName
        if (ValueName.Text == "")
        {
            ClientScript.RegisterStartupScript(GetType(), "fail", "alert('" + "請輸入參數名稱" + "');", true);
            isokint = isokint - 1; //1
        }
        else
        {
            StringClass = new StringClass(ValueName.Text, 3);
            ErrorMessageTxt = StringClass.ErrorMessage;
            if (ErrorMessageTxt != "")
            {
                ClientScript.RegisterStartupScript(GetType(), "fail", "alert('" + ErrorMessageTxt + "');", true);
                isokint = isokint - 1; //1
            }
        }

        //Value_1txt

        if (Value_1txt.Text == "")
        {
            ClientScript.RegisterStartupScript(GetType(), "fail", "alert('" + "請輸入參數值1" + "');", true);
            isokint = isokint - 1; //2
        }
        else
        {
            StringClass = new StringClass(Value_1txt.Text, 6);
            ErrorMessageTxt = StringClass.ErrorMessage;
            if (ErrorMessageTxt != "")
            {
                ClientScript.RegisterStartupScript(GetType(), "fail", "alert('" + ErrorMessageTxt + "');", true);
                isokint = isokint - 1; //2
            }
        }


        //Value_2txt

        if (Value_2txt.Text == "")
        {
            ClientScript.RegisterStartupScript(GetType(), "fail", "alert('" + "請輸入參數值2" + "');", true);
            isokint = isokint - 1; //3
        }
        else
        {
            StringClass = new StringClass(Value_2txt.Text, 6);
            ErrorMessageTxt = StringClass.ErrorMessage;
            if (ErrorMessageTxt != "")
            {
                ClientScript.RegisterStartupScript(GetType(), "fail", "alert('" + ErrorMessageTxt + "');", true);
                isokint = isokint - 1; //3
            }
        }

        //Value_3txt

        if (Value_3txt.Text == "")
        {
            ClientScript.RegisterStartupScript(GetType(), "fail", "alert('" + "請輸入參數值3" + "');", true);
            isokint = isokint - 1; //4
        }
        else
        {
            StringClass = new StringClass(Value_3txt.Text, 6);
            ErrorMessageTxt = StringClass.ErrorMessage;
            if (ErrorMessageTxt != "")
            {
                ClientScript.RegisterStartupScript(GetType(), "fail", "alert('" + ErrorMessageTxt + "');", true);
                isokint = isokint - 1; //4
            }
        }

        //ContactTxt

        if (ContactTxt.Text == "")
        {
            ClientScript.RegisterStartupScript(GetType(), "fail", "alert('" + "請輸入備註說明" + "');", true);
            isokint = isokint - 1; //5
        }
        else
        {
            StringClass = new StringClass(ContactTxt.Text, 7);
            ErrorMessageTxt = StringClass.ErrorMessage;
            if (ErrorMessageTxt != "")
            {
                ClientScript.RegisterStartupScript(GetType(), "fail", "alert('" + ErrorMessageTxt + "');", true);
                isokint = isokint - 1; //5
            }
        }

        //NuTxt
        if (NuTxt.Text == "")
        {
            ClientScript.RegisterStartupScript(GetType(), "fail", "alert('" + "請輸入排序數據" + "');", true);
            isokint = isokint - 1; //6
        }
        else
        {

            StringClass = new StringClass(NuTxt.Text, 6);
            ErrorMessageTxt = StringClass.ErrorMessage;
            if (ErrorMessageTxt != "")
            {
                ClientScript.RegisterStartupScript(GetType(), "fail", "alert('" + ErrorMessageTxt + "');", true);
                isokint = isokint - 1; //6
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

            SqlCommand Command = new SqlCommand("INSERT ValueSet (ValueName,ValueType,Value_1,Value_2,Value_3,ContactTxt,ModifyDate,CreateUser,EditUser,Nu,Status) VALUES (@ValueName,@ValueType,@Value_1,@Value_2,@Value_3,@ContactTxt,GetDate(),@CreateUser,@EditUser,@Nu,@Status)", conn);

            Command.Parameters.Add("@ValueName", SqlDbType.NVarChar, 100, "ValueName").Value = ValueName.Text;
            Command.Parameters.Add("@ValueType", SqlDbType.Int, 4, "ValueType").Value = ValueType.SelectedValue;
            Command.Parameters.Add("@Value_1", SqlDbType.NVarChar, 100, "Value_1").Value = Value_1txt.Text;
            Command.Parameters.Add("@Value_2", SqlDbType.NVarChar, 100, "Value_2").Value = Value_2txt.Text;
            Command.Parameters.Add("@Value_3", SqlDbType.NVarChar, 100, "Value_3").Value = Value_3txt.Text;
            Command.Parameters.Add("@ContactTxt", SqlDbType.NVarChar, 100, "ContactTxt").Value = ContactTxt.Text;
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
            string AcctionTxt = "新增參數及數值(名稱為：" + ValueName.Text + ")。";
            IpTxt = HttpContext.Current.Request.UserHostAddress;
            EventClass EventClass = new EventClass(AccountTxt, Convert.ToString(ViewState["AccountNoTxt1"]), PageName, AcctionTxt, IpTxt);
            //=================================

            Response.Redirect("ValueSet_Show.aspx?ID=" + AccountTxt_D);

        }

        //============

    }


}