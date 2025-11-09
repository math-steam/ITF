using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;

public partial class Admin_Login : System.Web.UI.Page
{
    public string PageName = HttpContext.Current.Request.CurrentExecutionFilePath;

    protected void Page_Load(object sender, EventArgs e)
    {


    }
    protected void Login_Click(object sender, EventArgs e)
    {
        //按下

        int isokint = 8;

        //圖片檢驗碼確認
        string ExamineCode = Convert.ToString(Session["Captcha"]);
        string VerificationTxt = Verification.Text.ToString();

        if (ExamineCode != VerificationTxt)
        {
            ClientScript.RegisterStartupScript(GetType(), "fail", "alert('請輸入正確的驗證碼');", true);
            isokint = isokint - 1; //1 
        }
        else
        {

            //登入帳號
            string AccountTxt = AccountText.Text;
            string PasswordNu = PasswordText.Text;
            //帳號查詢
            SearchTableClass SearchTableDate = new SearchTableClass();
            string SQLtxt = " select AutoNo,AccountName from Account where AccountName='" + AccountTxt + "' and PasswordTxt='" + PasswordNu + "' and Status=1 ";
            DataTable MyTableDate = SearchTableDate.SearchTable(SQLtxt);


            //登入前的檢查
            //=================================================
            if (MyTableDate.Rows.Count < 1)
            {
                if (AccountText.Text != "" )
                {
                    ClientScript.RegisterStartupScript(GetType(), "fail", "alert('請檢查帳號密碼是否正確!');", true);

                }
                else
                {
                    ClientScript.RegisterStartupScript(GetType(), "fail", "alert('請輸入登入帳號!');", true);
                }

            }
            else
            {
                //======輸入正確可登入=====================

                Session["AccountID"] = AccountTxt;
                string AccountNoTxt= MyTableDate.Rows[0]["AutoNo"].ToString();
                Session["AccountNoTxt1"] = AccountNoTxt;
                string IpTxt = "";
                string AcctionTxt="帳號登入成功。";
                IpTxt=HttpContext.Current.Request.UserHostAddress;
                EventClass EventClass = new EventClass(AccountTxt, Session["AccountNoTxt1"].ToString(), PageName, AcctionTxt, IpTxt);

                Security mySecurity = new Security();

                string AccountTxtE = mySecurity.Encrypt(AccountTxt);
                Response.Redirect("menu.aspx?ID=" + AccountTxtE);
            }
            //=================================================
        }

    }
}