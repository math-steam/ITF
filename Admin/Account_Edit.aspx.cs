using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;

public partial class Admin_Account_Edit : System.Web.UI.Page
{
    public string PageName = HttpContext.Current.Request.CurrentExecutionFilePath;

    protected void Page_Load(object sender, EventArgs e)
    {
        //public string PageIndexTxt = Request.QueryString["PageIndex"];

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

                string indexTxt = mySecurity.Decrypt(Request.QueryString["index"]);

                SQLtxt =string.Format(@"select 
                Account.*,
                AccountGroups.GroupsName 'GroupsName',
                AccountGroups.CodeTxt 'GroupsCodeTxt'
                from AAccountRelated AAccountRelated 
                right join Account Account on Account.AutoNo=AAccountRelated.AccountNo 
                left join AccountGroups AccountGroups on AccountGroups.CodeTxt= AAccountRelated.GroupsCode
                where Account.AutoNo={0} 
                ", indexTxt);

                SearchTableClass SearchTable2 = new SearchTableClass();
                DataTable MyDataTable2 = SearchTable2.SearchTable(SQLtxt);

                //string CounterNotxt2 = MyDataTable.Rows[Convert.ToInt32(indexTxt)]["CodeTxt"].ToString();
                //ViewState["GroupsNoTxt"] = CounterNotxt2;

                GroupsDL.SelectedValue = MyDataTable2.Rows[0]["GroupsCodeTxt"].ToString();
                AccountNameTxt.Text = MyDataTable2.Rows[0]["AccountName"].ToString();
               // PasswordTxt.Text = MyDataTable2.Rows[0]["PasswordTxt"].ToString();
               // PasswordTxt2.Text = MyDataTable2.Rows[0]["PasswordTxt"].ToString();
                CNameTxt.Text = MyDataTable2.Rows[0]["CName"].ToString();
                EmailTxt.Text = MyDataTable2.Rows[0]["Email"].ToString();
                Nu_Txt.Text = MyDataTable2.Rows[0]["Nu"].ToString();
                Status.SelectedValue = MyDataTable2.Rows[0]["Status"].ToString();

            }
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
        Response.Redirect("Account_Show.aspx?ID=" + AccountTxt_D + "&PageIndex=" + PageIndexTxt);

    }
    protected void AccountBtnSrc_Click(object sender, EventArgs e)
    {
        //帳號查詢是否有重複
        Security mySecurity = new Security();
         string indexTxt = mySecurity.Decrypt(Request.QueryString["index"]);

         string SQLtxt = string.Format(@"select * from Account where AccountName='{0}' and AutoNo not in({1})", AccountNameTxt.Text, indexTxt);
        SearchTableClass SearchTable = new SearchTableClass();
        DataTable AccountTable = SearchTable.SearchTable(SQLtxt);

        if (AccountTable.Rows.Count < 1)
        {

            if (AccountNameTxt.Text == "")
            {
                ClientScript.RegisterStartupScript(GetType(), "fail", "alert('" + "請輸入帳號" + "');", true);
            }
            else
            {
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

    protected void Button1_Click(object sender, EventArgs e)
    {
        //修改資料

        StringClass StringClass;
        String ErrorMessageTxt = "";

        Security mySecurity = new Security();
        string indexTxt = mySecurity.Decrypt(Request.QueryString["index"]);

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

            string SQLtxt = "select * from Account where AccountName='" + AccountNameTxt.Text + "' and AutoNo not in(" + indexTxt + ")";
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

            if (PasswordTxt.Text == "")
            {


            }
            else {

                StringClass = new StringClass(PasswordTxt.Text, 2);
                ErrorMessageTxt = StringClass.ErrorMessage;
                if (ErrorMessageTxt != "")
                {
                    ClientScript.RegisterStartupScript(GetType(), "fail", "alert('" + ErrorMessageTxt + "');", true);
                    isokint = isokint - 1; //3
                }            
            
            }

            if (PasswordTxt.Text != "")
            {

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

            //===更新資料

            if (isokint != 12)
            {

            }
            else
            {
                String rootWebConfigTxt = System.Configuration.ConfigurationManager.ConnectionStrings["MyDBConnectionString"].ToString();
                SqlConnection conn = new SqlConnection(rootWebConfigTxt);

                conn.Open();

                SQLtxt = string.Format(@"select 
                Account.*,
                AccountGroups.GroupsName 'GroupsName',
                AccountGroups.CodeTxt 'GroupsCodeTxt'
                from AAccountRelated AAccountRelated 
                right join Account Account on Account.AutoNo=AAccountRelated.AccountNo 
                left join AccountGroups AccountGroups on AccountGroups.CodeTxt= AAccountRelated.GroupsCode
                where Account.AutoNo={0} 
                ", indexTxt);

                SearchTableClass SearchTable2 = new SearchTableClass();
                DataTable MyDataTable2 = SearchTable2.SearchTable(SQLtxt);


                SqlCommand Command = new SqlCommand("update Account set AccountName=@AccountName,PasswordTxt=@PasswordTxt,Cname=@Cname,Email=@Email,ModifyDate=GETDATE(),EditUser=@EditUser,Nu=@Nu,Status=@Status where AutoNo=@AutoNo", conn);

                Command.Parameters.Add("@AccountName", SqlDbType.NVarChar, 30, "AccountName").Value = AccountNameTxt.Text;

                if (PasswordTxt.Text == "")
                {
                    Command.Parameters.Add("@PasswordTxt", SqlDbType.NVarChar, 30, "PasswordTxt").Value = MyDataTable2.Rows[0]["PasswordTxt"].ToString();
                }
                else {
                    Command.Parameters.Add("@PasswordTxt", SqlDbType.NVarChar, 30, "PasswordTxt").Value = PasswordTxt.Text;
                }

                Command.Parameters.Add("@Cname", SqlDbType.NVarChar, 50, "Cname").Value = CNameTxt.Text;
                Command.Parameters.Add("@Email", SqlDbType.NVarChar, 150, "Email").Value = EmailTxt.Text;
                Command.Parameters.Add("@LastSID", SqlDbType.NVarChar, 200, "LastSID").Value = "";
                Command.Parameters.Add("@EditUser", SqlDbType.NVarChar, 30, "EditUser").Value = Convert.ToString(ViewState["AccountID"]);
                Command.Parameters.Add("@Nu", SqlDbType.Int, 4, "Nu").Value = Convert.ToInt32(Nu_Txt.Text);
                Command.Parameters.Add("@Status", SqlDbType.Int, 4, "Status").Value = Status.SelectedValue;
                Command.Parameters.Add("@AutoNo", SqlDbType.Int, 4, "Status").Value = Convert.ToInt32(indexTxt);

                Command.ExecuteNonQuery();

                SqlCommand Command2 = new SqlCommand("delete AAccountRelated where AccountNo=@AccountNo ", conn);
                Command2.Parameters.Add("@AccountNo", SqlDbType.Int, 4, "AccountNo").Value = Convert.ToInt32(indexTxt);

                Command2.ExecuteNonQuery();

                string GroupsDLTxt = GroupsDL.SelectedValue;

                SqlCommand Command3 = new SqlCommand("INSERT AAccountRelated (GroupsCode,AccountNo,ModifyDate,CreateUser,EditUser,Nu,Status) VALUES (@GroupsCode,@AccountNo,GETDATE(),@CreateUser,@EditUser,@Nu,@Status)", conn);

                Command3.Parameters.Add("@GroupsCode", SqlDbType.NVarChar, 100, "GroupsCode").Value = GroupsDLTxt;
                Command3.Parameters.Add("@AccountNo", SqlDbType.Int, 4, "AccountNo").Value = Convert.ToInt32(indexTxt);

                Command3.Parameters.Add("@CreateUser", SqlDbType.NVarChar, 30, "CreateUser").Value = Convert.ToString(ViewState["AccountID"]);
                Command3.Parameters.Add("@EditUser", SqlDbType.NVarChar, 30, "EditUser").Value = Convert.ToString(ViewState["AccountID"]);
                Command3.Parameters.Add("@Nu", SqlDbType.Int, 4, "Nu").Value = Convert.ToInt32(Nu_Txt.Text);
                Command3.Parameters.Add("@Status", SqlDbType.Int, 4, "Status").Value = Status.SelectedValue;

                Command3.ExecuteNonQuery();

                conn.Close();


                Session["AccountID"] = Convert.ToString(ViewState["AccountID"]);
                Session["AccountNoTxt1"] = Convert.ToString(ViewState["AccountNoTxt1"]);

                string AccountTxt_D = "";
                AccountTxt_D = mySecurity.Encrypt(Convert.ToString(ViewState["AccountID"]));

                //===========記錄檔======================
                string AccountTxt = Convert.ToString(ViewState["AccountID"]);
                string IpTxt = "";
                string AcctionTxt = "變更一筆帳號(" + indexTxt + ")。";
                IpTxt = HttpContext.Current.Request.UserHostAddress;
                EventClass EventClass = new EventClass(AccountTxt, Convert.ToString(ViewState["AccountNoTxt1"]), PageName, AcctionTxt, IpTxt);
                //=================================

                ClientScript.RegisterStartupScript(GetType(), "fail", "alert('" + "變更資料儲存完成" + "');", true);

            }



        }

         //===


    }
}