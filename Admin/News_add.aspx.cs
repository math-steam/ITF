using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;

public partial class Admin_News_add : System.Web.UI.Page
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

                CounterClass CounterTxt = new CounterClass();
                string CounterNotxt2 = CounterTxt.NewCounterTxt("/upload/", "NS", "", "NewsNo", 3, 7, "w");

                ViewState["NSCodeTxt"] = CounterNotxt2;

                NSCodeLb.Text = Convert.ToString(ViewState["NSCodeTxt"]);

            }

            string SQLtxt = "select NTypeCode,NTypeName from NewsType where status=1 order by Nu desc ";
            SearchTableClass SearchTable = new SearchTableClass();
            DataTable MyDataTable = SearchTable.SearchTable(SQLtxt);
            NTypeDL.Items.Clear();
            if (MyDataTable.Rows.Count < 1)
            {

                NTypeDL.Items.Add(new ListItem("==請選擇消息類型==", "0"));
                

            }
            else
            {
                NTypeDL.Items.Add(new ListItem("==請選擇消息類型==", "0"));
                
                int i = 0;
                while (i < MyDataTable.Rows.Count)
                {
                    NTypeDL.Items.Add(new ListItem(MyDataTable.Rows[i]["NTypeName"].ToString(), MyDataTable.Rows[i]["NTypeCode"].ToString()));
                    i++;
                }

            }

            SQLtxt = "";
            MyDataTable.Dispose();

            Panel1.Visible = false;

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
        Response.Redirect("News_Show.aspx?ID=" + AccountTxt_D);
    }

    protected void PublishDateBtn_Click(object sender, ImageClickEventArgs e)
    {
        //選擇發佈日期
        Panel1.Visible = true;
        
    }

    protected void CloseWinBtn_Click(object sender, EventArgs e)
    {
        char dod = Convert.ToChar(" ");
        string Calendar0txt = Calendar1.SelectedDate.ToString();
        string[] Calendar1txt = Calendar0txt.Split(dod);
        PublishDate.Focus();
        PublishDate.Text = Calendar1txt[0];
        Panel1.Visible = false;

    }

    protected void Button2_Click(object sender, EventArgs e)
    {
        //清除欄位資料
        NTypeDL.Text="";
        TitleTxt.Text="";
        PublishDate.Text = "";
        CKEditorControl1.Text = "";
    }
    protected void Button1_Click(object sender, EventArgs e)
    {
        //新增資料

        StringClass StringClass;
        String ErrorMessageTxt = "";

        int isokint = 12;

        //NTypeDL
        if (NTypeDL.SelectedValue == "0")
        {
            ClientScript.RegisterStartupScript(GetType(), "fail", "alert('" + "請選擇一個消息類別" + "');", true);
            isokint = isokint - 1; //1
        }

        //TitleTxt
        if (TitleTxt.Text == "")
        {
            ClientScript.RegisterStartupScript(GetType(), "fail", "alert('" + "請輸入最新消息標題" + "');", true);
            isokint = isokint - 1; //3
        }
        else
        {
            StringClass = new StringClass(TitleTxt.Text, 3);
            ErrorMessageTxt = StringClass.ErrorMessage;
            if (ErrorMessageTxt != "")
            {
                ClientScript.RegisterStartupScript(GetType(), "fail", "alert('" + ErrorMessageTxt + "');", true);
                isokint = isokint - 1; //3
            }
        }

        //PublishDate
        if (PublishDate.Text == "")
        {
            ClientScript.RegisterStartupScript(GetType(), "fail", "alert('" + "請選擇最新消息發佈日期" + "');", true);
            isokint = isokint - 1; //3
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

            //NSCode,TitleTxt,ContentTxt,PublishDate,ModifyDate,CreateUser,EditUser,Nu,Status
            //@NSCode,@TitleTxt,@ContentTxt,@PublishDate,GetDate(),@CreateUser,@EditUser,@Nu,@Status

            SqlCommand Command = new SqlCommand("INSERT News (NSCode,TitleTxt,ContentTxt,PublishDate,ModifyDate,CreateUser,EditUser,Nu,Status) VALUES (@NSCode,@TitleTxt,@ContentTxt,@PublishDate,GetDate(),@CreateUser,@EditUser,@Nu,@Status)", conn);

            Command.Parameters.Add("@NSCode", SqlDbType.NVarChar, 100, "NSCode").Value = NSCodeLb.Text;
            Command.Parameters.Add("@TitleTxt", SqlDbType.NVarChar, 200, "TitleTxt").Value = TitleTxt.Text;
            Command.Parameters.Add("@ContentTxt", SqlDbType.NVarChar, 2000, "ContentTxt").Value = CKEditorControl1.Text;
            Command.Parameters.Add("@PublishDate", SqlDbType.DateTime, 8, "PublishDate").Value = PublishDate.Text;
            Command.Parameters.Add("@CreateUser", SqlDbType.NVarChar, 30, "CreateUser").Value = Convert.ToString(ViewState["AccountID"]);
            Command.Parameters.Add("@EditUser", SqlDbType.NVarChar, 30, "EditUser").Value = Convert.ToString(ViewState["AccountID"]);
            Command.Parameters.Add("@Nu", SqlDbType.Int, 4, "Nu").Value = Convert.ToInt32(NuTxt.Text);
            Command.Parameters.Add("@Status", SqlDbType.Int, 4, "Status").Value = Status.SelectedValue;
            Command.ExecuteNonQuery();

            string NTypeDLTxt = NTypeDL.SelectedValue;

            //NTypeCode,NSCode,CreateUser,Status
            //@NTypeCode,@NSCode,@CreateUser,@Status

            SqlCommand Command2 = new SqlCommand("INSERT NS_TypeRelated (NTypeCode,NSCode,CreateUser,Status) VALUES (@NTypeCode,@NSCode,@CreateUser,1)", conn);

            Command2.Parameters.Add("@NTypeCode", SqlDbType.NVarChar, 100, "NTypeCode").Value = NTypeDLTxt;
            Command2.Parameters.Add("@NSCode", SqlDbType.NVarChar, 100, "NSCode").Value = NSCodeLb.Text;
            Command2.Parameters.Add("@CreateUser", SqlDbType.NVarChar, 30, "CreateUser").Value = Convert.ToString(ViewState["AccountID"]);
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
            string AcctionTxt = "新增最新消息(" + NSCodeLb.Text + "；類別為：" + NTypeDLTxt + ")。";
            IpTxt = HttpContext.Current.Request.UserHostAddress;
            EventClass EventClass = new EventClass(AccountTxt, Convert.ToString(ViewState["AccountNoTxt1"]), PageName, AcctionTxt, IpTxt);
            //=================================

            Response.Redirect("News_Show.aspx?ID=" + AccountTxt_D);

        }


    }


}