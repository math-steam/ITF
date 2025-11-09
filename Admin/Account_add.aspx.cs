using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;


public partial class Admin_Account_add : System.Web.UI.Page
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

            string SQLtxt = "select CodeTxt,GroupsName from AccountGroups where status=1 order by Nu desc ";
            SearchTableClass SearchTable = new SearchTableClass();
            DataTable MyDataTable = SearchTable.SearchTable(SQLtxt);
            GroupsDL.Items.Clear();
            if (MyDataTable.Rows.Count < 1)
            {

                GroupsDL.Items.Add(new ListItem("==請選擇類別==", "0"));

            }
            else
            {
                GroupsDL.Items.Add(new ListItem("==請選擇類別==", "0"));
                int i = 0;
                while (i < MyDataTable.Rows.Count)
                {
                    GroupsDL.Items.Add(new ListItem(MyDataTable.Rows[i]["GroupsName"].ToString(), MyDataTable.Rows[i]["CodeTxt"].ToString()));
                    i++;
                }

            }

            SQLtxt = "";
            MyDataTable.Dispose();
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
        Response.Redirect("Account_Show.aspx?ID=" + AccountTxt_D);
    }
    protected void Button1_Click(object sender, EventArgs e)
    {
        //新增資料

        StringClass StringClass;
        String ErrorMessageTxt = "";

        int isokint = 12;

        if (GroupsDL.SelectedValue == "0")
        {
            ClientScript.RegisterStartupScript(GetType(), "fail", "alert('" + "請選擇一個帳號群組" + "');", true);
            isokint = isokint - 1; //1
        }

        if (AccountNameTxt.Text == "")
        {
            ClientScript.RegisterStartupScript(GetType(), "fail", "alert('" + "請輸入帳號" + "');", true);
            isokint = isokint - 1; //2
        }
        else
        {

            string SQLtxt = "select * from Account where AccountName='" + AccountNameTxt.Text + "'";
            SearchTableClass SearchTable = new SearchTableClass();
            DataTable AccountTable = SearchTable.SearchTable(SQLtxt);

            if (AccountTable.Rows.Count < 1)
            {

            }
            else
            {
                ClientScript.RegisterStartupScript(GetType(), "fail", "alert('" + "帳號重複,請重新輸入" + "');", true);
                isokint = isokint - 1;
                AccountNameTxt.Text = "";
            }

            StringClass = new StringClass(AccountNameTxt.Text, 1);
            ErrorMessageTxt = StringClass.ErrorMessage;
            if (ErrorMessageTxt != "")
            {
                ClientScript.RegisterStartupScript(GetType(), "fail", "alert('" + ErrorMessageTxt + "');", true);
                isokint = isokint - 1; //2
            }

        }

        //===

        if (PasswordTxt.Text == "")
        {
            ClientScript.RegisterStartupScript(GetType(), "fail", "alert('" + "請輸入密碼" + "');", true);
            isokint = isokint - 1; //3
        }
        else
        {

            StringClass = new StringClass(PasswordTxt.Text, 2);
            ErrorMessageTxt = StringClass.ErrorMessage;
            if (ErrorMessageTxt != "")
            {
                ClientScript.RegisterStartupScript(GetType(), "fail", "alert('" + ErrorMessageTxt + "');", true);
                isokint = isokint - 1; //3
            }

        }

        //===

        if (PasswordTxt2.Text == "")
        {
            ClientScript.RegisterStartupScript(GetType(), "fail", "alert('" + "請輸入再次確認密碼" + "');", true);
            isokint = isokint - 1; //3
        }
        else
        {

            StringClass = new StringClass(PasswordTxt2.Text, 2);
            ErrorMessageTxt = StringClass.ErrorMessage;
            if (ErrorMessageTxt != "")
            {
                ClientScript.RegisterStartupScript(GetType(), "fail", "alert('" + ErrorMessageTxt + "');", true);
                isokint = isokint - 1; //3
            }

        }

        //===

        if (PasswordTxt.Text != PasswordTxt2.Text)
        {
            ClientScript.RegisterStartupScript(GetType(), "fail", "alert('" + "密碼與再次確認密碼並不相符" + "');", true);
            isokint = isokint - 1; //4
        }


        //===

        if (CNameTxt.Text == "")
        {
            ClientScript.RegisterStartupScript(GetType(), "fail", "alert('" + "請輸入此帳號使用者的名稱" + "');", true);
            isokint = isokint - 1; //5
        }
        else
        {

            StringClass = new StringClass(CNameTxt.Text, 3);
            ErrorMessageTxt = StringClass.ErrorMessage;
            if (ErrorMessageTxt != "")
            {
                ClientScript.RegisterStartupScript(GetType(), "fail", "alert('" + ErrorMessageTxt + "');", true);
                isokint = isokint - 1; //5
            }

        }

        //===

        if (EmailTxt.Text == "")
        {
            ClientScript.RegisterStartupScript(GetType(), "fail", "alert('" + "請輸入E-mail" + "');", true);
            isokint = isokint - 1; //5
        }
        else
        {

            StringClass = new StringClass(EmailTxt.Text, 4);
            ErrorMessageTxt = StringClass.ErrorMessage;
            if (ErrorMessageTxt != "")
            {
                ClientScript.RegisterStartupScript(GetType(), "fail", "alert('" + ErrorMessageTxt + "');", true);
                isokint = isokint - 1; //5
            }

        }

        //===

        if (Nu_Txt.Text == "")
        {
            ClientScript.RegisterStartupScript(GetType(), "fail", "alert('" + "請輸入排序數據" + "');", true);
            isokint = isokint - 1; //6
        }
        else
        {

            StringClass = new StringClass(Nu_Txt.Text, 6);
            ErrorMessageTxt = StringClass.ErrorMessage;
            if (ErrorMessageTxt != "")
            {
                ClientScript.RegisterStartupScript(GetType(), "fail", "alert('" + ErrorMessageTxt + "');", true);
                isokint = isokint - 1; //6
            }

        }

        //===

        if (isokint != 12)
        {

        }
        else
        {
            String rootWebConfigTxt = System.Configuration.ConfigurationManager.ConnectionStrings["MyDBConnectionString"].ToString();
            SqlConnection conn = new SqlConnection(rootWebConfigTxt);

            conn.Open();

            SqlCommand Command = new SqlCommand("INSERT Account (AccountName,PasswordTxt,Cname,Email,LastSID,ModifyDate,CreateUser,EditUser,Nu,Status) VALUES (@AccountName,@PasswordTxt,@Cname,@Email,@LastSID,GETDATE(),@CreateUser,@EditUser,@Nu,@Status)", conn);

            Command.Parameters.Add("@AccountName", SqlDbType.NVarChar, 30, "AccountName").Value = AccountNameTxt.Text;
            Command.Parameters.Add("@PasswordTxt", SqlDbType.NVarChar, 30, "PasswordTxt").Value = PasswordTxt.Text;
            Command.Parameters.Add("@Cname", SqlDbType.NVarChar, 50, "Cname").Value = CNameTxt.Text;
            Command.Parameters.Add("@Email", SqlDbType.NVarChar, 150, "Email").Value = EmailTxt.Text;
            Command.Parameters.Add("@LastSID", SqlDbType.NVarChar, 200, "LastSID").Value = "";
            Command.Parameters.Add("@CreateUser", SqlDbType.NVarChar, 30, "CreateUser").Value = Convert.ToString(ViewState["AccountID"]);
            Command.Parameters.Add("@EditUser", SqlDbType.NVarChar, 30, "EditUser").Value = Convert.ToString(ViewState["AccountID"]);
            Command.Parameters.Add("@Nu", SqlDbType.Int, 4, "Nu").Value = Convert.ToInt32(Nu_Txt.Text);
            Command.Parameters.Add("@Status", SqlDbType.Int, 4, "Status").Value = Status.SelectedValue;

            Command.ExecuteNonQuery();


            SearchTableClass SearchTable = new SearchTableClass();
            string SQLtxt = " select AutoNo from Account where AccountName='" + AccountNameTxt.Text + "' and PasswordTxt='" + PasswordTxt.Text + "'";
            int indexInt =Convert.ToInt32(SearchTable.getAutoNo2(0,"AutoNo", SQLtxt));

            string GroupsDLTxt = GroupsDL.SelectedValue;

            SqlCommand Command2 = new SqlCommand("INSERT AAccountRelated (GroupsCode,AccountNo,ModifyDate,CreateUser,EditUser,Nu,Status) VALUES (@GroupsCode,@AccountNo,GETDATE(),@CreateUser,@EditUser,@Nu,@Status)", conn);

            Command2.Parameters.Add("@GroupsCode", SqlDbType.NVarChar, 100, "GroupsCode").Value = GroupsDLTxt;
            Command2.Parameters.Add("@AccountNo", SqlDbType.Int, 4, "AccountNo").Value = indexInt;

            Command2.Parameters.Add("@CreateUser", SqlDbType.NVarChar, 30, "CreateUser").Value = Convert.ToString(ViewState["AccountID"]);
            Command2.Parameters.Add("@EditUser", SqlDbType.NVarChar, 30, "EditUser").Value = Convert.ToString(ViewState["AccountID"]);
            Command2.Parameters.Add("@Nu", SqlDbType.Int, 4, "Nu").Value = Convert.ToInt32(Nu_Txt.Text);
            Command2.Parameters.Add("@Status", SqlDbType.Int, 4, "Status").Value = Status.SelectedValue;

            Command2.ExecuteNonQuery();

            conn.Close();

            Session["AccountID"] = Convert.ToString(ViewState["AccountID"]);
            Session["AccountNoTxt1"] = Convert.ToString(ViewState["AccountNoTxt1"]);

            Security mySecurity = new Security();

            string AccountTxt_D = "";
            AccountTxt_D = mySecurity.Encrypt(Convert.ToString(ViewState["AccountID"]));

            //===========記錄檔======================
            string AccountTxt = Convert.ToString(ViewState["AccountID"]);
            string IpTxt = "";
            string AcctionTxt = "新增一筆帳號(" + AccountNameTxt.Text + "；在" + GroupsDL.SelectedItem.Text + ")。";
            IpTxt = HttpContext.Current.Request.UserHostAddress;
            EventClass EventClass = new EventClass(AccountTxt, Convert.ToString(ViewState["AccountNoTxt1"]), PageName, AcctionTxt, IpTxt);
            //=================================

            Response.Redirect("Account_Show.aspx?ID=" + AccountTxt_D);

        }


    }

    protected void Button2_Click(object sender, EventArgs e)
    {
        //清除欄位資料
        AccountNameTxt.Text = "";
        PasswordTxt.Text = "";
        PasswordTxt2.Text = "";
        CNameTxt.Text = "";
        EmailTxt.Text = "";
        Nu_Txt.Text = "";

    }

    protected void AccountBtnSrc_Click(object sender, EventArgs e)
    {
        //帳號查詢

        string SQLtxt = "select * from Account where AccountName='" + AccountNameTxt.Text + "'";
        SearchTableClass SearchTable = new SearchTableClass();
        DataTable AccountTable = SearchTable.SearchTable(SQLtxt);

        if (AccountTable.Rows.Count < 1)
        {

            if (AccountNameTxt.Text=="")
            {
                ClientScript.RegisterStartupScript(GetType(), "fail", "alert('" + "請輸入帳號" + "');", true);
            }
            else{
                ClientScript.RegisterStartupScript(GetType(), "fail", "alert('" + "此帳號可以使用" + "');", true);
            }
            
        }
        else
        {
            ClientScript.RegisterStartupScript(GetType(), "fail", "alert('" + "帳號重複,請重新輸入" + "');", true);
            AccountNameTxt.Text = "";
        }

        string ErrorMessageTxt = "";
        StringClass StringClass = new StringClass(AccountNameTxt.Text, 1);
        ErrorMessageTxt = StringClass.ErrorMessage;

        if (ErrorMessageTxt != "")
        {
            ClientScript.RegisterStartupScript(GetType(), "fail", "alert('" + ErrorMessageTxt + "');", true);
        }

    }
}