using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;

public partial class Admin_PageOps_Edit : System.Web.UI.Page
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
                   // Response.Redirect("menu.aspx?error=201&ID=" + AccountTxt_D);
                }
            }

            CounterClass CounterTxt = new CounterClass();
            string CounterNotxt2 = CounterTxt.NewCounterTxt("/upload/", "OPS", "", "PageOpsNo", 3, 7, "w");

            ViewState["PageOpsNoTxt"] = CounterNotxt2;

            PageOpsNoLb.Text = Convert.ToString(ViewState["PageOpsNoTxt"]);


            string SQLtxt = "select CodeTxt,LevelName from PageLevel where status=1 order by Nu desc ";
            SearchTableClass SearchTable = new SearchTableClass();
            DataTable MyDataTable = SearchTable.SearchTable(SQLtxt);
            PageLevelDL.Items.Clear();
            if (MyDataTable.Rows.Count < 1)
            {

                PageLevelDL.Items.Add(new ListItem("==請選擇類別==", "0"));

            }
            else
            {
                PageLevelDL.Items.Add(new ListItem("==請選擇類別==", "0"));
                int i = 0;
                while (i < MyDataTable.Rows.Count)
                {
                    PageLevelDL.Items.Add(new ListItem(MyDataTable.Rows[i]["LevelName"].ToString(), MyDataTable.Rows[i]["CodeTxt"].ToString()));
                    i++;
                }

            }

            SQLtxt = "";

            string indexTxt = "";

            if (Request.QueryString["index"] != null || Request.QueryString["index"] != "")
            {
                indexTxt = mySecurity.Decrypt(Request.QueryString["index"]);

                SQLtxt = string.Format(@"select PageOptions.CodeTxt 'CodeTxt',PageOptions.OptionsName 'OptionsName',
PageLevel.CodeTxt 'CodeTxt2',PageOptions.Nu 'Nu',PageOptions.Status 'Status' from PageOptions PageOptions
join PLevelRelated PLevelRelated on PLevelRelated.OptionsCode=PageOptions.CodeTxt 
join PageLevel PageLevel on PageLevel.CodeTxt=PLevelRelated.LevelCode
where PageOptions.CodeTxt='{0}' ", indexTxt);

                SearchTableClass SearchTable2 = new SearchTableClass();
                DataTable MyDataTable2 = SearchTable2.SearchTable(SQLtxt);

                PageOpsNoLb.Text = MyDataTable2.Rows[0]["CodeTxt"].ToString();
                OptionsName.Text = MyDataTable2.Rows[0]["OptionsName"].ToString();

                PageLevelDL.SelectedValue = MyDataTable2.Rows[0]["CodeTxt2"].ToString();

                NuTxt.Text = MyDataTable2.Rows[0]["Nu"].ToString();
                Status.SelectedValue = MyDataTable2.Rows[0]["Status"].ToString();

                MyDataTable2.Dispose();

            }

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
        Response.Redirect("PageOps_Show.aspx?ID=" + AccountTxt_D + "&PageIndex=" + PageIndexTxt);

    }
    protected void Button1_Click(object sender, EventArgs e)
    {
        //修改資料
        StringClass StringClass;
        String ErrorMessageTxt = "";

        int isokint = 12;

        //PageLevelDL
        if (PageLevelDL.SelectedValue == "0")
        {
            ClientScript.RegisterStartupScript(GetType(), "fail", "alert('" + "請選擇一個類別" + "');", true);
            isokint = isokint - 1; //1
        }


        //OptionsName
        if (OptionsName.Text == "")
        {
            ClientScript.RegisterStartupScript(GetType(), "fail", "alert('" + "請輸入選項名稱" + "');", true);
            isokint = isokint - 1; //2
        }
        else
        {

            StringClass = new StringClass(OptionsName.Text, 3);
            ErrorMessageTxt = StringClass.ErrorMessage;
            if (ErrorMessageTxt != "")
            {
                ClientScript.RegisterStartupScript(GetType(), "fail", "alert('" + ErrorMessageTxt + "');", true);
                isokint = isokint - 1; //2
            }

        }

        //===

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

        //===
        if (isokint != 12)
        {

        }
        else
        {

            String rootWebConfigTxt = System.Configuration.ConfigurationManager.ConnectionStrings["MyDBConnectionString"].ToString();
            SqlConnection conn = new SqlConnection(rootWebConfigTxt);

            string PageLevelDLTxt = PageLevelDL.SelectedValue;

            conn.Open();

            SqlCommand Command = new SqlCommand("Update PageOptions set CodeTxt=@CodeTxt,OptionsName=@OptionsName,ModifyDate=GetDate(),EditUser=@EditUser,Nu=@Nu,Status=@Status where CodeTxt=@CodeTxt ", conn);
            Command.Parameters.Add("@CodeTxt", SqlDbType.NVarChar, 100, "CodeTxt").Value = PageOpsNoLb.Text;
            Command.Parameters.Add("@OptionsName", SqlDbType.NVarChar, 100, "OptionsName").Value = OptionsName.Text;
            Command.Parameters.Add("@CreateUser", SqlDbType.NVarChar, 30, "CreateUser").Value = Convert.ToString(ViewState["AccountID"]);
            Command.Parameters.Add("@EditUser", SqlDbType.NVarChar, 30, "EditUser").Value = Convert.ToString(ViewState["AccountID"]);
            Command.Parameters.Add("@Nu", SqlDbType.Int, 4, "Nu").Value = Convert.ToInt32(NuTxt.Text);
            Command.Parameters.Add("@Status", SqlDbType.Int, 4, "Status").Value = Status.SelectedValue;
            Command.ExecuteNonQuery();

            SqlCommand Command2 = new SqlCommand("Delete PLevelRelated where OptionsCode=@OptionsCode ", conn);
            Command2.Parameters.Add("@OptionsCode", SqlDbType.NVarChar, 100, "OptionsCode").Value = PageOpsNoLb.Text;
            Command2.ExecuteNonQuery();


            SqlCommand Command3 = new SqlCommand("INSERT PLevelRelated (LevelCode,OptionsCode,ModifyDate,CreateUser,EditUser,Nu,Status) VALUES (@LevelCode,@OptionsCode,GETDATE(),@CreateUser,@EditUser,@Nu,@Status)", conn);

            Command3.Parameters.Add("@LevelCode", SqlDbType.NVarChar, 100, "LevelCode").Value = PageLevelDLTxt;
            Command3.Parameters.Add("@OptionsCode", SqlDbType.NVarChar, 100, "OptionsCode").Value = PageOpsNoLb.Text;
            Command3.Parameters.Add("@CreateUser", SqlDbType.NVarChar, 30, "CreateUser").Value = Convert.ToString(ViewState["AccountID"]);
            Command3.Parameters.Add("@EditUser", SqlDbType.NVarChar, 30, "EditUser").Value = Convert.ToString(ViewState["AccountID"]);
            Command3.Parameters.Add("@Nu", SqlDbType.Int, 4, "Nu").Value = Convert.ToInt32(NuTxt.Text);
            Command3.Parameters.Add("@Status", SqlDbType.Int, 4, "Status").Value = Status.SelectedValue;
            Command3.ExecuteNonQuery();

            conn.Close();

            Session["AccountID"] = Convert.ToString(ViewState["AccountID"]);
            Session["AccountNoTxt1"] = Convert.ToString(ViewState["AccountNoTxt1"]);

            Security mySecurity = new Security();

            string AccountTxt_D = "";
            AccountTxt_D = mySecurity.Encrypt(Convert.ToString(ViewState["AccountID"]));

            //===========記錄檔======================
            string AccountTxt = Convert.ToString(ViewState["AccountID"]);
            string IpTxt = "";
            string AcctionTxt = "修改一筆功能選項(" + PageOpsNoLb.Text + "；名稱為：" + OptionsName.Text + "；類別為：" + PageLevelDLTxt + ")。";
            IpTxt = HttpContext.Current.Request.UserHostAddress;
            EventClass EventClass = new EventClass(AccountTxt, Convert.ToString(ViewState["AccountNoTxt1"]), PageName, AcctionTxt, IpTxt);
            //=================================

            ClientScript.RegisterStartupScript(GetType(), "fail", "alert('" + "變更資料儲存完成" + "');", true);

        }
        //============

    }
    protected void Button2_Click(object sender, EventArgs e)
    {
        //清除欄位資料
        OptionsName.Text="";
        NuTxt.Text = "";
    }

}