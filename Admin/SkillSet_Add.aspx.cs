using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;

public partial class Admin_SkillSet_Add : System.Web.UI.Page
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
                string CounterNotxt2 = CounterTxt.NewCounterTxt("/upload/", "SK", "", "SKNo", 3, 7, "w");

                ViewState["SKCodeTxt"] = CounterNotxt2;

                SkillCodeLb.Text = Convert.ToString(ViewState["SKCodeTxt"]);

            }

            string SQLtxt6 = "select SkillTypeCode,SkillTypeName from Skill_Type where status=1 order by Nu desc ";
            SearchTableClass SearchTable6 = new SearchTableClass();
            DataTable MyDataTable6 = SearchTable6.SearchTable(SQLtxt6);
            SkillTypeDL.Items.Clear();
            if (MyDataTable6.Rows.Count < 1)
            {

                SkillTypeDL.Items.Add(new ListItem("==請選擇分類==", "0"));


            }
            else
            {
                SkillTypeDL.Items.Add(new ListItem("==請選擇分類==", "0"));

                int i = 0;
                while (i < MyDataTable6.Rows.Count)
                {
                    SkillTypeDL.Items.Add(new ListItem(MyDataTable6.Rows[i]["SkillTypeName"].ToString(), MyDataTable6.Rows[i]["SkillTypeCode"].ToString()));
                    i++;
                }

            }

            SQLtxt6 = "";
            MyDataTable6.Dispose();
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
        Response.Redirect("SkillSet_Show.aspx?ID=" + AccountTxt_D);

    }

    protected void Button2_Click(object sender, EventArgs e)
    {
        //清除欄位資料
        SkillName.Text = "";
        SkillEName.Text = "";
        SkillTypeDL.SelectedValue = "0";
        NuTxt.Text = "";
    }

    protected void Button1_Click(object sender, EventArgs e)
    {
        //新增技能資料

        StringClass StringClass;
        String ErrorMessageTxt = "";

        int isokint = 12;

        //SkillName
        if (SkillName.Text == "")
        {
            ClientScript.RegisterStartupScript(GetType(), "fail", "alert('" + "請輸入技能名稱" + "');", true);
            isokint = isokint - 1; //1
        }
        else
        {
            StringClass = new StringClass(SkillName.Text, 3);
            ErrorMessageTxt = StringClass.ErrorMessage;
            if (ErrorMessageTxt != "")
            {
                ClientScript.RegisterStartupScript(GetType(), "fail", "alert('" + ErrorMessageTxt + "');", true);
                isokint = isokint - 1; //1
            }
        }

        //SkillEName
        if (SkillEName.Text == "")
        {
            ClientScript.RegisterStartupScript(GetType(), "fail", "alert('" + "請輸入技能英文" + "');", true);
            isokint = isokint - 1; //1
        }
        else
        {
            StringClass = new StringClass(SkillEName.Text, 3);
            ErrorMessageTxt = StringClass.ErrorMessage;
            if (ErrorMessageTxt != "")
            {
                ClientScript.RegisterStartupScript(GetType(), "fail", "alert('" + ErrorMessageTxt + "');", true);
                isokint = isokint - 1; //1
            }
        }

        //SkillTypeDL
        if (SkillTypeDL.SelectedValue == "0") 
        {
            ClientScript.RegisterStartupScript(GetType(), "fail", "alert('" + "請選擇分類" + "');", true);
            isokint = isokint - 1; //2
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

            SqlCommand Command = new SqlCommand(@"INSERT Skill_Set (SkillCode,SkillName,SkillEName,ModifyDate,CreateUser,EditUser,Nu,Status) VALUES (@SkillCode,@SkillName,@SkillEName,GetDate(),@CreateUser,@EditUser,@Nu,@Status)", conn);
            Command.Parameters.Add("@SkillCode", SqlDbType.NVarChar, 100, "SkillCode").Value = SkillCodeLb.Text;
            Command.Parameters.Add("@SkillName", SqlDbType.NVarChar, 100, "SkillName").Value = SkillName.Text;
            Command.Parameters.Add("@SkillEName", SqlDbType.NVarChar, 100, "SkillEName").Value = SkillEName.Text;
            Command.Parameters.Add("@CreateUser", SqlDbType.NVarChar, 30, "CreateUser").Value = Convert.ToString(ViewState["AccountID"]);
            Command.Parameters.Add("@EditUser", SqlDbType.NVarChar, 30, "EditUser").Value = Convert.ToString(ViewState["AccountID"]);
            Command.Parameters.Add("@Nu", SqlDbType.Int, 4, "Nu").Value = Convert.ToInt32(NuTxt.Text);
            Command.Parameters.Add("@Status", SqlDbType.Int, 4, "Status").Value = Status.SelectedValue;
            Command.ExecuteNonQuery();

            SqlCommand Command2 = new SqlCommand(@"INSERT Skill_Related (SkillCode,SkillTypeCode,CreateUser,Nu,Status) VALUES (@SkillCode,@SkillTypeCode,@CreateUser,@Nu,@Status)", conn);
            Command2.Parameters.Add("@SkillCode", SqlDbType.NVarChar, 100, "SkillCode").Value = SkillCodeLb.Text;
            Command2.Parameters.Add("@SkillTypeCode", SqlDbType.NVarChar, 100, "SkillTypeCode").Value = SkillTypeDL.SelectedValue;
            Command2.Parameters.Add("@CreateUser", SqlDbType.NVarChar, 30, "CreateUser").Value = Convert.ToString(ViewState["AccountID"]);
            Command2.Parameters.Add("@Nu", SqlDbType.Int, 4, "Nu").Value = Convert.ToInt32(NuTxt.Text);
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
            string AcctionTxt = "新增技能設定(" + SkillCodeLb.Text + "；技能名稱名稱：" + SkillName.Text + ")。";
            IpTxt = HttpContext.Current.Request.UserHostAddress;
            EventClass EventClass = new EventClass(AccountTxt, Session["AccountNoTxt1"].ToString(), PageName, AcctionTxt, IpTxt);
            //=================================

            Response.Redirect("SkillSet_Show.aspx?ID=" + AccountTxt_D);

        }

    }

}