using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;

public partial class Admin_SkillSet_Edit : System.Web.UI.Page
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
            ViewState["PasswordTxt5"] = "";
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


            if (Request.QueryString["index"] != null || Request.QueryString["index"] != "")
            {
                string indexTxt = mySecurity.Decrypt(Request.QueryString["index"]);

                string SQLtxt = string.Format(@"select Skill_Set.AutoNo 'AutoNo',Skill_Set.SkillCode 'SkillCode',
Skill_Related.SkillTypeCode 'SkillTypeCode',Skill_Set.SkillName 'SkillName',
Skill_Set.SkillEName 'SkillEName',Skill_Set.ModifyDate 'ModifyDate',Skill_Set.Nu 'Nu',Skill_Set.Status 'Status'
from Skill_Set Skill_Set 
join Skill_Related Skill_Related on Skill_Related.SkillCode=Skill_Set.SkillCode
where Skill_Set.SkillCode='{0}' ", indexTxt);

                SearchTableClass SearchTable = new SearchTableClass();
                DataTable MyDataTable2 = SearchTable.SearchTable(SQLtxt);

                string SkillTypeCodeTxt = "";

                SkillCodeLb.Text = MyDataTable2.Rows[0]["SkillCode"].ToString();
                SkillTypeCodeTxt = MyDataTable2.Rows[0]["SkillTypeCode"].ToString();
                SkillName.Text = MyDataTable2.Rows[0]["SkillName"].ToString();
                SkillEName.Text = MyDataTable2.Rows[0]["SkillEName"].ToString();
                NuTxt.Text = MyDataTable2.Rows[0]["Nu"].ToString();
                Status.SelectedValue = MyDataTable2.Rows[0]["Status"].ToString();

                SQLtxt = "";
                MyDataTable2.Dispose();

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

                SkillTypeDL.SelectedValue = SkillTypeCodeTxt;

                SQLtxt6 = "";
                MyDataTable6.Dispose();


            }
            //===
        }
        //==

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
        Response.Redirect("SkillSet_Show.aspx?ID=" + AccountTxt_D + "&PageIndex=" + PageIndexTxt);


    }

    protected void Button2_Click(object sender, EventArgs e)
    {
        //清除欄位資料
        SkillName.Text = "";
        SkillEName.Text = "";
        NuTxt.Text = "";
        SkillTypeDL.SelectedValue = "0";
    }


    protected void Button1_Click(object sender, EventArgs e)
    {
        //修改資料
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
            string IpTxt = "";
            IpTxt = HttpContext.Current.Request.UserHostAddress;


            String rootWebConfigTxt = System.Configuration.ConfigurationManager.ConnectionStrings["MyDBConnectionString"].ToString();
            SqlConnection conn = new SqlConnection(rootWebConfigTxt);

            conn.Open();

            SqlCommand Command = new SqlCommand(@"Update Skill_Set set SkillName=@SkillName,SkillEName=@SkillEName,
ModifyDate=GetDate(),EditUser=@EditUser,Nu=@Nu,Status=@Status where SkillCode=@SkillCode ", conn);

            Command.Parameters.Add("@SkillCode", SqlDbType.NVarChar, 100, "SkillCode").Value = SkillCodeLb.Text;
            Command.Parameters.Add("@SkillName", SqlDbType.NVarChar, 100, "SkillName").Value = SkillName.Text;
            Command.Parameters.Add("@SkillEName", SqlDbType.NVarChar, 100, "SkillTypeEName").Value = SkillEName.Text;

            Command.Parameters.Add("@EditUser", SqlDbType.NVarChar, 30, "EditUser").Value = Convert.ToString(ViewState["AccountID"]);
            Command.Parameters.Add("@Nu", SqlDbType.Int, 4, "Nu").Value = Convert.ToInt32(NuTxt.Text);
            Command.Parameters.Add("@Status", SqlDbType.Int, 4, "Status").Value = Status.SelectedValue;
            Command.ExecuteNonQuery();

            string SQLtxt4 = string.Format("delete from Degree_SkillRelated where SkillCode='{0}'", SkillCodeLb.Text);
            SqlCommand Command4 = new SqlCommand(SQLtxt4, conn);
            Command4.ExecuteNonQuery();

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
            // string IpTxt = "";
            string AcctionTxt = "修改技能資料(" + SkillName.Text + ")。";
            // IpTxt = HttpContext.Current.Request.UserHostAddress;
            EventClass EventClass = new EventClass(AccountTxt, Convert.ToString(ViewState["AccountNoTxt1"]), PageName, AcctionTxt, IpTxt);
            //=================================

            ClientScript.RegisterStartupScript(GetType(), "fail", "alert('" + "變更資料儲存完成" + "');", true);


        }

    }

}