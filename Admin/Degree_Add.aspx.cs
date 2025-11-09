using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;

public partial class Admin_Degree_Add : System.Web.UI.Page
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
                string CounterNotxt2 = CounterTxt.NewCounterTxt("/upload/", "DG", "", "DGNo", 3, 7, "w");

                ViewState["DegreeCodeTxt"] = CounterNotxt2;

                DegreeCodeLb.Text = Convert.ToString(ViewState["DegreeCodeTxt"]);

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
        Response.Redirect("Degree_Show.aspx?ID=" + AccountTxt_D);
    }

    protected void Button2_Click(object sender, EventArgs e)
    {
        //清除欄位資料
        DegreeName.Text = "";
        DegreeEName.Text = "";
        DegreeTxt.Text = "";
        DegreeNu.Text = "";
        NuTxt.Text = "";
    }

    protected void Button1_Click(object sender, EventArgs e)
    {
        //新增級數資料

        StringClass StringClass;
        String ErrorMessageTxt = "";

        int isokint = 12;

        //DegreeName
        if (DegreeName.Text == "")
        {
            ClientScript.RegisterStartupScript(GetType(), "fail", "alert('" + "請輸入級數名稱" + "');", true);
            isokint = isokint - 1; //1
        }
        else
        {
            StringClass = new StringClass(DegreeName.Text, 3);
            ErrorMessageTxt = StringClass.ErrorMessage;
            if (ErrorMessageTxt != "")
            {
                ClientScript.RegisterStartupScript(GetType(), "fail", "alert('" + ErrorMessageTxt + "');", true);
                isokint = isokint - 1; //1
            }
        }

        //DegreeEName
        if (DegreeEName.Text == "")
        {
            ClientScript.RegisterStartupScript(GetType(), "fail", "alert('" + "請輸入級數英文" + "');", true);
            isokint = isokint - 1; //1
        }
        else
        {
            StringClass = new StringClass(DegreeEName.Text, 3);
            ErrorMessageTxt = StringClass.ErrorMessage;
            if (ErrorMessageTxt != "")
            {
                ClientScript.RegisterStartupScript(GetType(), "fail", "alert('" + ErrorMessageTxt + "');", true);
                isokint = isokint - 1; //1
            }
        }


        //DegreeTxt
        if (DegreeTxt.Text == "")
        {
            // ClientScript.RegisterStartupScript(GetType(), "fail", "alert('" + "請輸入級數敘述" + "');", true);
            // isokint = isokint - 1; //1
        }
        else
        {
            StringClass = new StringClass(DegreeTxt.Text, 7);
            ErrorMessageTxt = StringClass.ErrorMessage;
            if (ErrorMessageTxt != "")
            {
                ClientScript.RegisterStartupScript(GetType(), "fail", "alert('" + ErrorMessageTxt + "');", true);
                isokint = isokint - 1; //1
            }
        }


        //NuTxt
        if (DegreeNu.Text == "")
        {
            ClientScript.RegisterStartupScript(GetType(), "fail", "alert('" + "請輸入級數排序" + "');", true);
            isokint = isokint - 1; //2
        }
        else
        {

            StringClass = new StringClass(DegreeNu.Text, 6);
            ErrorMessageTxt = StringClass.ErrorMessage;
            if (ErrorMessageTxt != "")
            {
                ClientScript.RegisterStartupScript(GetType(), "fail", "alert('" + ErrorMessageTxt + "');", true);
                isokint = isokint - 1; //2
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

            SqlCommand Command = new SqlCommand(@"INSERT Degree 
(DegreeCode,DegreeName,DegreeEName,DegreeTxt,DegreeNu,ModifyDate,CreateUser,EditUser,Nu,Status) VALUES 
(@DegreeCode,@DegreeName,@DegreeEName,@DegreeTxt,@DegreeNu,GetDate(),@CreateUser,@EditUser,@Nu,@Status)", conn);
            Command.Parameters.Add("@DegreeCode", SqlDbType.NVarChar, 100, "DegreeCode").Value = DegreeCodeLb.Text;
            Command.Parameters.Add("@DegreeName", SqlDbType.NVarChar, 100, "DegreeName").Value = DegreeName.Text;
            Command.Parameters.Add("@DegreeEName", SqlDbType.NVarChar, 100, "DegreeEName").Value = DegreeEName.Text;
            Command.Parameters.Add("@DegreeTxt", SqlDbType.NVarChar, 1000, "DegreeTxt").Value = DegreeTxt.Text;
            Command.Parameters.Add("@DegreeNu", SqlDbType.Int, 4, "DegreeNu").Value = Convert.ToInt32(DegreeNu.Text);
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
            string AcctionTxt = "新增級數設定(" + DegreeCodeLb.Text + "；技能名稱名稱：" + DegreeName.Text + ")。";
            IpTxt = HttpContext.Current.Request.UserHostAddress;
            EventClass EventClass = new EventClass(AccountTxt, Session["AccountNoTxt1"].ToString(), PageName, AcctionTxt, IpTxt);
            //=================================

            Response.Redirect("Degree_Show.aspx?ID=" + AccountTxt_D);

        }

    }



}