using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;

public partial class Admin_PageFile_add : System.Web.UI.Page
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
                  //  Response.Redirect("menu.aspx?error=201&ID=" + AccountTxt_D);
                }

                CounterClass CounterTxt = new CounterClass();
                string CounterNotxt2 = CounterTxt.NewCounterTxt("/upload/", "PGF", "", "PageFileNo", 3, 7, "w");

                ViewState["PageFileNoTxt"] = CounterNotxt2;

                PageFileNoLb.Text = Convert.ToString(ViewState["PageFileNoTxt"]);

            
            }

            string SQLtxt = "select CodeTxt,LevelName from PageLevel where status=1 order by Nu desc ";
            SearchTableClass SearchTable = new SearchTableClass();
            DataTable MyDataTable = SearchTable.SearchTable(SQLtxt);
            PageLevelDL.Items.Clear();
            if (MyDataTable.Rows.Count < 1)
            {

                PageLevelDL.Items.Add(new ListItem("==請選擇網頁層次==", "0"));
                PageOpsDL.Items.Add(new ListItem("==請選擇網頁功能==", "0"));

            }
            else
            {
                PageLevelDL.Items.Add(new ListItem("==請選擇網頁層次==", "0"));
                PageOpsDL.Items.Add(new ListItem("==請選擇網頁功能==", "0"));
                int i = 0;
                while (i < MyDataTable.Rows.Count)
                {
                    PageLevelDL.Items.Add(new ListItem(MyDataTable.Rows[i]["LevelName"].ToString(), MyDataTable.Rows[i]["CodeTxt"].ToString()));
                    i++;
                }

            }

            SQLtxt = "";
            MyDataTable.Dispose();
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
        Response.Redirect("PageFile_Show.aspx?ID=" + AccountTxt_D);
    }
    protected void Button1_Click(object sender, EventArgs e)
    {
        //新增資料

        StringClass StringClass;
        String ErrorMessageTxt = "";

        int isokint = 12;

        //PageLevelDL
        if (PageLevelDL.SelectedValue == "0")
        {
            ClientScript.RegisterStartupScript(GetType(), "fail", "alert('" + "請選擇一個網頁層次" + "');", true);
            isokint = isokint - 1; //1
        }

        //PageOpsDL
        if (PageOpsDL.SelectedValue == "0")
        {
            ClientScript.RegisterStartupScript(GetType(), "fail", "alert('" + "請選擇一個功能選項" + "');", true);
            isokint = isokint - 1; //2
        }

        //PageTitle
        if (PageTitle.Text == "")
        {
            ClientScript.RegisterStartupScript(GetType(), "fail", "alert('" + "請輸入網頁抬頭名稱" + "');", true);
            isokint = isokint - 1; //3
        }
        else
        {
            StringClass = new StringClass(PageTitle.Text, 3);
            ErrorMessageTxt = StringClass.ErrorMessage;
            if (ErrorMessageTxt != "")
            {
                ClientScript.RegisterStartupScript(GetType(), "fail", "alert('" + ErrorMessageTxt + "');", true);
                isokint = isokint - 1; //3
            }
        }

        //FileName
        if (FileName.Text != "")
        {
            StringClass = new StringClass(FileName.Text, 7);
            ErrorMessageTxt = StringClass.ErrorMessage;
            if (ErrorMessageTxt != "")
            {
                ClientScript.RegisterStartupScript(GetType(), "fail", "alert('" + ErrorMessageTxt + "');", true);
                isokint = isokint - 1; //4
            }
        }

        //PathTxt
        if (PathTxt.Text != "")
        {
            StringClass = new StringClass(PathTxt.Text, 8);
            ErrorMessageTxt = StringClass.ErrorMessage;
            if (ErrorMessageTxt != "")
            {
                ClientScript.RegisterStartupScript(GetType(), "fail", "alert('" + ErrorMessageTxt + "');", true);
                isokint = isokint - 1; //5
            }
        }

        //CKEditorControl1
        if (CKEditorControl1.Text != "")
        {
            StringClass = new StringClass(CKEditorControl1.Text, 9);
            ErrorMessageTxt = StringClass.ErrorMessage;
            if (ErrorMessageTxt != "")
            {
                ClientScript.RegisterStartupScript(GetType(), "fail", "alert('" + ErrorMessageTxt + "');", true);
                isokint = isokint - 1; //6
            }
        }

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


        if (isokint != 12)
        {

        }
        else
        {

            String rootWebConfigTxt = System.Configuration.ConfigurationManager.ConnectionStrings["MyDBConnectionString"].ToString();
            SqlConnection conn = new SqlConnection(rootWebConfigTxt);

            conn.Open();

            SqlCommand Command = new SqlCommand("INSERT PageFile (PageCode,PageTitle,FileName,PathTxt,ContentTxt,ModifyDate,CreateUser,EditUser,Nu,Status) VALUES (@PageCode,@PageTitle,@FileName,@PathTxt,@ContentTxt,GetDate(),@CreateUser,@EditUser,@Nu,@Status)", conn);

            Command.Parameters.Add("@PageCode", SqlDbType.NVarChar, 100, "PageCode").Value = PageFileNoLb.Text;
            Command.Parameters.Add("@PageTitle", SqlDbType.NVarChar, 100, "PageTitle").Value = PageTitle.Text;
            Command.Parameters.Add("@FileName", SqlDbType.NVarChar, 200, "FileName").Value = FileName.Text;
            Command.Parameters.Add("@PathTxt", SqlDbType.NVarChar, 200, "PathTxt").Value = PathTxt.Text;
            Command.Parameters.Add("@ContentTxt", SqlDbType.NVarChar, 2000, "ContentTxt").Value = CKEditorControl1.Text;
            Command.Parameters.Add("@CreateUser", SqlDbType.NVarChar, 30, "CreateUser").Value = Convert.ToString(ViewState["AccountID"]);
            Command.Parameters.Add("@EditUser", SqlDbType.NVarChar, 30, "EditUser").Value = Convert.ToString(ViewState["AccountID"]);
            Command.Parameters.Add("@Nu", SqlDbType.Int, 4, "Nu").Value = Convert.ToInt32(NuTxt.Text);
            Command.Parameters.Add("@Status", SqlDbType.Int, 4, "Status").Value = Status.SelectedValue;

            Command.ExecuteNonQuery();

            string PageOpsDLTxt = PageOpsDL.SelectedValue;

            SqlCommand Command2 = new SqlCommand("INSERT OPageRelated (OptionsCode,PageCode,ModifyDate,CreateUser,EditUser,Nu,Status) VALUES (@OptionsCode,@PageCode,GETDATE(),@CreateUser,@EditUser,@Nu,@Status)", conn);

            Command2.Parameters.Add("@OptionsCode", SqlDbType.NVarChar, 100, "OptionsCode").Value = PageOpsDLTxt;
            Command2.Parameters.Add("@PageCode", SqlDbType.NVarChar, 100, "PageCode").Value = PageFileNoLb.Text;
            Command2.Parameters.Add("@CreateUser", SqlDbType.NVarChar, 30, "CreateUser").Value = Convert.ToString(ViewState["AccountID"]);
            Command2.Parameters.Add("@EditUser", SqlDbType.NVarChar, 30, "EditUser").Value = Convert.ToString(ViewState["AccountID"]);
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
            string AcctionTxt = "新增網頁檔案(" + PageFileNoLb.Text + "；名稱為：" + PageTitle.Text + "；類別為：" + PageOpsDLTxt + ")。";
            IpTxt = HttpContext.Current.Request.UserHostAddress;
            EventClass EventClass = new EventClass(AccountTxt, Convert.ToString(ViewState["AccountNoTxt1"]), PageName, AcctionTxt, IpTxt);
            //=================================

            Response.Redirect("PageFile_Show.aspx?ID=" + AccountTxt_D);


        }
        //===

    }
    protected void Button2_Click(object sender, EventArgs e)
    {
        //清除欄位
     PageTitle.Text="";
     FileName.Text="";

     PathTxt.Text="";
     CKEditorControl1.Text="";
     NuTxt.Text = "";

    }
    protected void PageLevelDL_SelectedIndexChanged(object sender, EventArgs e)
    {
        //選擇網頁層次 下拉選單
        /*
select PageOptions.OptionsName 'OptionsName',PageOptions.CodeTxt 'CodeTxt' from PlevelRelated PlevelRelated 
join PageLevel PageLevel on PlevelRelated.LevelCode=PageLevel.CodeTxt 
join PageOptions PageOptions on PageOptions.CodeTxt=PlevelRelated.OptionsCode 
where PageLevel.CodeTxt='' and PageOptions.Status=1 order by PageOptions.Nu desc 
         * 
         */
        string SQLtxt = string.Format(@"select PageOptions.OptionsName 'OptionsName',PageOptions.CodeTxt 'CodeTxt' from PlevelRelated PlevelRelated 
join PageLevel PageLevel on PlevelRelated.LevelCode=PageLevel.CodeTxt 
join PageOptions PageOptions on PageOptions.CodeTxt=PlevelRelated.OptionsCode 
where PageLevel.CodeTxt='{0}' and PageOptions.Status=1 order by PageOptions.Nu desc ", PageLevelDL.SelectedValue);
        SearchTableClass SearchTable = new SearchTableClass();
        DataTable MyDataTable = SearchTable.SearchTable(SQLtxt);
        PageOpsDL.Items.Clear();
        if (MyDataTable.Rows.Count < 1)
        {
            PageOpsDL.Items.Add(new ListItem("==請選擇網頁功能==", "0"));
        }
        else
        {
            PageOpsDL.Items.Add(new ListItem("==請選擇網頁功能==", "0"));
            int i = 0;
            while (i < MyDataTable.Rows.Count)
            {
                PageOpsDL.Items.Add(new ListItem(MyDataTable.Rows[i]["OptionsName"].ToString(), MyDataTable.Rows[i]["CodeTxt"].ToString()));
                i++;
            }
        }

        SQLtxt = "";
        MyDataTable.Dispose();

    }
}