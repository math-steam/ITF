using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;

public partial class Admin_ClassData_Add : System.Web.UI.Page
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
            string teststr = Convert.ToString(Session["AccountNoTxt1"]);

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
                string CounterNotxt2 = CounterTxt.NewCounterTxt("/upload/", "CL", "", "ClNo", 3, 7, "w");

                ViewState["CLCodeTxt"] = CounterNotxt2;

                ClassCodeLb.Text = Convert.ToString(ViewState["CLCodeTxt"]);

            }

        }
        //===
    }
    protected void GoBackBtn_Click(object sender, EventArgs e)
    {
        //回上一頁
        Session["AccountID"] = Convert.ToString(ViewState["AccountID"]);
        Session["AccountNoTxt1"] = Convert.ToString(ViewState["AccountNoTxt1"]);
        Security mySecurity = new Security();
        string AccountTxt_D = "";
        AccountTxt_D = mySecurity.Encrypt(Convert.ToString(ViewState["AccountID"]));
        Response.Redirect("ClassData_Show.aspx?ID=" + AccountTxt_D);

    }

    protected void Button2_Click(object sender, EventArgs e)
    {
        //清除欄位資料
        ClassName.Text = "";
        ClassTxt.Text = "";
        CKEditorControl1.Text = "";
        NuTxt.Text = "";
    }

    protected void Button1_Click(object sender, EventArgs e)
    {
        //新增討論區會員等級資料

        StringClass StringClass;
        String ErrorMessageTxt = "";

        int isokint = 12;

        //ClassName
        if (ClassName.Text == "")
        {
            ClientScript.RegisterStartupScript(GetType(), "fail", "alert('" + "請輸入班級名稱" + "');", true);
            isokint = isokint - 1; //1
        }
        else
        {
            StringClass = new StringClass(ClassName.Text, 3);
            ErrorMessageTxt = StringClass.ErrorMessage;
            if (ErrorMessageTxt != "")
            {
                ClientScript.RegisterStartupScript(GetType(), "fail", "alert('" + ErrorMessageTxt + "');", true);
                isokint = isokint - 1; //1
            }
        }


        //ClassTxt
        if (ClassTxt.Text == "")
        {
            ClientScript.RegisterStartupScript(GetType(), "fail", "alert('" + "請輸入班級簡述" + "');", true);
            isokint = isokint - 1; //1
        }
        else
        {
            StringClass = new StringClass(ClassTxt.Text, 7);
            ErrorMessageTxt = StringClass.ErrorMessage;
            if (ErrorMessageTxt != "")
            {
                ClientScript.RegisterStartupScript(GetType(), "fail", "alert('" + ErrorMessageTxt + "');", true);
                isokint = isokint - 1; //1
            }
        }



        //NuTxt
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


        if (isokint != 12)
        {

        }
        else
        {
            String rootWebConfigTxt = System.Configuration.ConfigurationManager.ConnectionStrings["MyDBConnectionString"].ToString();
            SqlConnection conn = new SqlConnection(rootWebConfigTxt);

            conn.Open();

            SqlCommand Command = new SqlCommand(@"INSERT ClassData 
(ClassCode,ClassName,ClassTxt,ClassContent,ModifyDate,CreateUser,EditUser,Nu,Status) VALUES 
(@ClassCode,@ClassName,@ClassTxt,@ClassContent,GetDate(),@CreateUser,@EditUser,@Nu,@Status)", conn);
            Command.Parameters.Add("@ClassCode", SqlDbType.NVarChar, 100, "ClassCode").Value = ClassCodeLb.Text;
            Command.Parameters.Add("@ClassName", SqlDbType.NVarChar, 100, "ClassName").Value = ClassName.Text;
            Command.Parameters.Add("@ClassTxt", SqlDbType.NVarChar, 300, "ClassTxt").Value = ClassTxt.Text;
            Command.Parameters.Add("@ClassContent", SqlDbType.NVarChar, 300, "ClassContent").Value = CKEditorControl1.Text;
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
            string AcctionTxt = "新增班級資料(" + ClassCodeLb.Text + "；班級名稱：" + ClassName.Text + ")。";
            IpTxt = HttpContext.Current.Request.UserHostAddress;
            EventClass EventClass = new EventClass(AccountTxt, Session["AccountNoTxt1"].ToString(), PageName, AcctionTxt, IpTxt);
            //=================================

            Response.Redirect("ClassData_Show.aspx?ID=" + AccountTxt_D);

        }

    }


}