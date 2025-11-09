using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;

public partial class Admin_Groups_add : System.Web.UI.Page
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
                  //  Response.Redirect("menu.aspx?error=201&ID=" + AccountTxt_D);
                }

                CounterClass CounterTxt = new CounterClass();
                string CounterNotxt2 = CounterTxt.NewCounterTxt("/upload/", "G", "", "GroupsNo", 3, 7, "w");

                ViewState["GroupsNoTxt"] = CounterNotxt2;

                GroupsNoLb.Text = Convert.ToString(ViewState["GroupsNoTxt"]);

            }

            //====

        }
        //====
    }

    protected void GoBackBtn_Click(object sender, EventArgs e)
    {
        //回上一頁
        //帳號群組管理
        Session["AccountID"] = Convert.ToString(ViewState["AccountID"]);
        Session["AccountNoTxt1"] = Convert.ToString(ViewState["AccountNoTxt1"]);
        Security mySecurity = new Security();
        string AccountTxt_D = "";
        AccountTxt_D = mySecurity.Encrypt(Convert.ToString(ViewState["AccountID"]));
        //Server.Transfer("Menu.aspx?ID=" + AccountTxt_D);
        Response.Redirect("Groups_Show.aspx?ID=" + AccountTxt_D);
    }


    protected void Button1_Click(object sender, EventArgs e)
    {
        //新增資料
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
            String rootWebConfigTxt = System.Configuration.ConfigurationManager.ConnectionStrings["MyDBConnectionString"].ToString();
            SqlConnection conn = new SqlConnection(rootWebConfigTxt);

            conn.Open();
            SqlCommand Command = new SqlCommand("INSERT AccountGroups (CodeTxt,GroupsName,DataTxt1,DataTxt2,ModifyDate,CreateUser,EditUser,Nu,Status) VALUES (@CodeTxt,@GroupsName,@DataTxt1,@DataTxt2,GETDATE(),@CreateUser,@EditUser,@Nu,@Status)", conn);
            Command.Parameters.Add("@CodeTxt", SqlDbType.NVarChar, 100, "CodeTxt").Value = Convert.ToString(ViewState["GroupsNoTxt"]);
            Command.Parameters.Add("@GroupsName", SqlDbType.NVarChar, 50, "GroupsName").Value = GroupsName_txt.Text;
            Command.Parameters.Add("@DataTxt1", SqlDbType.NVarChar, 200, "DataTxt1").Value = DataTxt1_txt.Text;
            Command.Parameters.Add("@DataTxt2", SqlDbType.NVarChar, 200, "DataTxt2").Value = DataTxt2_txt.Text;
            Command.Parameters.Add("@CreateUser", SqlDbType.NVarChar, 30, "CreateUser").Value = Convert.ToString(ViewState["AccountID"]);
            Command.Parameters.Add("@EditUser", SqlDbType.NVarChar, 30, "EditUser").Value = Convert.ToString(ViewState["AccountID"]);
            Command.Parameters.Add("@Nu", SqlDbType.Int, 4, "Nu").Value = Convert.ToInt32(Nu_Txt.Text);
            Command.Parameters.Add("@Status", SqlDbType.Int, 4, "Status").Value = Status.SelectedValue;
           
            Command.ExecuteNonQuery();
            conn.Close();

            Session["AccountID"] = Convert.ToString(ViewState["AccountID"]);
            Session["AccountNoTxt1"] = Convert.ToString(ViewState["AccountNoTxt1"]);

            //===========記錄檔======================
            string AccountTxt = Convert.ToString(ViewState["AccountID"]);
            string IpTxt = "";
            string AcctionTxt = "新增一筆群組帳號(" + Convert.ToString(ViewState["GroupsNoTxt"]) + ")。";
            IpTxt = HttpContext.Current.Request.UserHostAddress;
            EventClass EventClass = new EventClass(AccountTxt, Session["AccountNoTxt1"].ToString(), PageName, AcctionTxt, IpTxt);
            //=================================

            Security mySecurity = new Security();

            string AccountTxt_D = "";
            AccountTxt_D = mySecurity.Encrypt(Convert.ToString(ViewState["AccountID"]));
            //Server.Transfer("Groups_Show.aspx?ID=" + AccountTxt_D);
            Response.Redirect("Groups_Show.aspx?ID=" + AccountTxt_D);
        }


        //===
    }
    protected void Button2_Click(object sender, EventArgs e)
    {
        //清除欄位資料

        GroupsName_txt.Text="";
        DataTxt1_txt.Text="";
        DataTxt2_txt.Text="";
        Nu_Txt.Text = "";

    }
}