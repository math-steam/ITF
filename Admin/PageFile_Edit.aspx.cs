using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;

public partial class Admin_PageFile_Edit : System.Web.UI.Page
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
                  //  Response.Redirect("menu.aspx?error=201&ID=" + AccountTxt_D);
                }
            }

            string SQLtxt = "select CodeTxt,LevelName from PageLevel where status=1 order by Nu desc ";
            SearchTableClass SearchTable = new SearchTableClass();
            DataTable MyDataTable = SearchTable.SearchTable(SQLtxt);
            PageLevelDL.Items.Clear();
            if (MyDataTable.Rows.Count < 1)
            {

                PageLevelDL.Items.Add(new ListItem("==請選擇網頁層次==", "0"));
               // PageOpsDL.Items.Add(new ListItem("==請選擇網頁功能==", "0"));

            }
            else
            {
                PageLevelDL.Items.Add(new ListItem("==請選擇網頁層次==", "0"));
              //  PageOpsDL.Items.Add(new ListItem("==請選擇網頁功能==", "0"));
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

                SQLtxt = string.Format(@"select 
 PageLevel.CodeTxt 'CodeTxt',
 PageOptions.CodeTxt 'CodeTxt2',
 PageFile.AutoNo 'AutoNo',
 PageFile.PageCode 'PageCode',
 PageFile.PageTitle 'PageTitle',
 PageFile.PathTxt 'PathTxt',
 PageFile.FileName 'FileName',
 PageFile.ContentTxt 'ContentTxt',
 PageFile.Nu 'Nu',
 PageFile.Status 'Status'
 
from PageFile PageFile
join OPageRelated OPageRelated on OPageRelated.PageCode=PageFile.PageCode 
join PageOptions PageOptions on PageOptions.CodeTxt=OPageRelated.OptionsCode 
join PLevelRelated PLevelRelated on PLevelRelated.OptionsCode=PageOptions.CodeTxt 
join PageLevel PageLevel on PageLevel.CodeTxt=PLevelRelated.LevelCode 
where PageFile.PageCode='{0}' ", indexTxt);

                SearchTableClass SearchTable2 = new SearchTableClass();
                DataTable MyDataTable2 = SearchTable2.SearchTable(SQLtxt);

                PageFileNoLb.Text = MyDataTable2.Rows[0]["PageCode"].ToString();
                PageTitle.Text = MyDataTable2.Rows[0]["PageTitle"].ToString();
                FileName.Text = MyDataTable2.Rows[0]["FileName"].ToString();
                PathTxt.Text = MyDataTable2.Rows[0]["PathTxt"].ToString();
                CKEditorControl1.Text = MyDataTable2.Rows[0]["ContentTxt"].ToString();
                NuTxt.Text = MyDataTable2.Rows[0]["Nu"].ToString();
                Status.SelectedValue = MyDataTable2.Rows[0]["Status"].ToString();

                PageLevelDL.SelectedValue = MyDataTable2.Rows[0]["CodeTxt"].ToString();
                string OpsCode = "";
                OpsCode = MyDataTable2.Rows[0]["CodeTxt2"].ToString();

                SQLtxt = "";
                SQLtxt = string.Format(@"select PageOptions.OptionsName 'OptionsName',PageOptions.CodeTxt 'CodeTxt' from PlevelRelated PlevelRelated 
join PageLevel PageLevel on PlevelRelated.LevelCode=PageLevel.CodeTxt 
join PageOptions PageOptions on PageOptions.CodeTxt=PlevelRelated.OptionsCode 
where PageLevel.CodeTxt='{0}' and PageOptions.Status=1 order by PageOptions.Nu desc ", PageLevelDL.SelectedValue);
                SearchTableClass SearchTable3 = new SearchTableClass();
                DataTable MyDataTable3 = SearchTable.SearchTable(SQLtxt);
                PageOpsDL.Items.Clear();
                if (MyDataTable3.Rows.Count < 1)
                {
                    PageOpsDL.Items.Add(new ListItem("==請選擇網頁功能==", "0"));
                }
                else
                {
                    PageOpsDL.Items.Add(new ListItem("==請選擇網頁功能==", "0"));
                    int i = 0;
                    while (i < MyDataTable3.Rows.Count)
                    {
                        PageOpsDL.Items.Add(new ListItem(MyDataTable3.Rows[i]["OptionsName"].ToString(), MyDataTable3.Rows[i]["CodeTxt"].ToString()));
                        i++;
                    }
                }

                PageOpsDL.SelectedValue = OpsCode;

                SQLtxt = "";

                MyDataTable3.Dispose();

            }


            MyDataTable.Dispose();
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
        Response.Redirect("PageFile_Show.aspx?ID=" + AccountTxt_D + "&PageIndex=" + PageIndexTxt);
    }
    protected void PageLevelDL_SelectedIndexChanged(object sender, EventArgs e)
    {
        //選擇層次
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
    protected void Button1_Click(object sender, EventArgs e)
    {
        //修改資料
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

        //===
        if (isokint != 12)
        {

        }
        else
        {

            String rootWebConfigTxt = System.Configuration.ConfigurationManager.ConnectionStrings["MyDBConnectionString"].ToString();
            SqlConnection conn = new SqlConnection(rootWebConfigTxt);

            conn.Open();

            //PageCode,PageTitle,FileName,PathTxt,ContentTxt,ModifyDate,CreateUser,EditUser,Nu,Status
            //@PageCode,@PageTitle,@FileName,@PathTxt,@ContentTxt,GetDate(),@CreateUser,@EditUser,@Nu,@Status

            SqlCommand Command = new SqlCommand(@"Update PageFile set PageTitle=@PageTitle,FileName=@FileName,PathTxt=@PathTxt,ContentTxt=@ContentTxt,ModifyDate=GetDate(),EditUser=@EditUser,Nu=@Nu,Status=@Status where PageCode=@PageCode ", conn);

            Command.Parameters.Add("@PageTitle", SqlDbType.NVarChar, 100, "PageTitle").Value = PageTitle.Text;
            Command.Parameters.Add("@FileName", SqlDbType.NVarChar, 200, "FileName").Value = FileName.Text;
            Command.Parameters.Add("@PathTxt", SqlDbType.NVarChar, 200, "PathTxt").Value = PathTxt.Text;
            Command.Parameters.Add("@ContentTxt", SqlDbType.NVarChar, 2000, "ContentTxt").Value = CKEditorControl1.Text;
            Command.Parameters.Add("@CreateUser", SqlDbType.NVarChar, 30, "CreateUser").Value = Convert.ToString(ViewState["AccountID"]);
            Command.Parameters.Add("@EditUser", SqlDbType.NVarChar, 30, "EditUser").Value = Convert.ToString(ViewState["AccountID"]);
            Command.Parameters.Add("@Nu", SqlDbType.Int, 4, "Nu").Value = Convert.ToInt32(NuTxt.Text);
            Command.Parameters.Add("@Status", SqlDbType.Int, 4, "Status").Value = Status.SelectedValue;
            Command.Parameters.Add("@PageCode", SqlDbType.NVarChar, 100, "PageCode").Value = PageFileNoLb.Text;
            Command.ExecuteNonQuery();

            SqlCommand Command2 = new SqlCommand("Delete OPageRelated where PageCode=@PageCode ", conn);
            Command2.Parameters.Add("@PageCode", SqlDbType.NVarChar, 100, "PageCode").Value = PageFileNoLb.Text;
            Command2.ExecuteNonQuery();

            string PageOpsDLTxt = PageOpsDL.SelectedValue;

            SqlCommand Command3 = new SqlCommand("INSERT OPageRelated (OptionsCode,PageCode,ModifyDate,CreateUser,EditUser,Nu,Status) VALUES (@OptionsCode,@PageCode,GETDATE(),@CreateUser,@EditUser,@Nu,@Status)", conn);
            Command3.Parameters.Add("@OptionsCode", SqlDbType.NVarChar, 100, "OptionsCode").Value = PageOpsDLTxt;
            Command3.Parameters.Add("@PageCode", SqlDbType.NVarChar, 100, "PageCode").Value = PageFileNoLb.Text;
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
            string AcctionTxt = "修改一筆選項對應檔案(" + PageFileNoLb.Text + "；檔案名稱為：" + PageTitle.Text + "；功能選項：" + PageOpsDLTxt + ")。";
            IpTxt = HttpContext.Current.Request.UserHostAddress;
            EventClass EventClass = new EventClass(AccountTxt, Convert.ToString(ViewState["AccountNoTxt1"]), PageName, AcctionTxt, IpTxt);
            //=================================

            ClientScript.RegisterStartupScript(GetType(), "fail", "alert('" + "變更資料儲存完成" + "');", true);

        }

    }
    protected void Button2_Click(object sender, EventArgs e)
    {
        //清除欄位
        PageTitle.Text = "";
        FileName.Text = "";
        PathTxt.Text = "";
        CKEditorControl1.Text = "";
        NuTxt.Text = "";
    }
}