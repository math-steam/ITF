using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;

public partial class Admin_CourseData_show : System.Web.UI.Page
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
            Panel1.Visible = false;
            Panel2.Visible = false;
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

                string SQLtxt = string.Format(@"select ClassData.AutoNo 'AutoNo',
ClassData.ClassCode 'ClassCode',
ClassData.ClassName 'ClassName',
ClassData.ModifyDate 'ModifyDate',ClassData.Nu 'Nu',ClassData.Status 'Status'
from ClassData ClassData 
where ClassData.ClassCode='{0}' ", indexTxt);

                SearchTableClass SearchTable = new SearchTableClass();
                DataTable MyDataTable2 = SearchTable.SearchTable(SQLtxt);

                ClassCodeLb.Text = MyDataTable2.Rows[0]["ClassCode"].ToString();
                ClassNameLb.Text = MyDataTable2.Rows[0]["ClassName"].ToString();

                SQLtxt = "";
                MyDataTable2.Dispose();
                SqlDataSource1_Load(SqlDataSource1, e);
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
        Response.Redirect("ClassData_Show.aspx?ID=" + AccountTxt_D + "&PageIndex=" + PageIndexTxt);

    }



    protected void CourseDateBtn_Click(object sender, ImageClickEventArgs e)
    {
        //選擇課程日期
        Panel2.Visible = true;
    }

    protected void CloseWinBtn_Click(object sender, EventArgs e)
    {
        char dod = Convert.ToChar(" ");
        string Calendar0txt = Calendar1.SelectedDate.ToString();
        string[] Calendar1txt = Calendar0txt.Split(dod);
        CourseDate.Focus();
        CourseDate.Text = Calendar1txt[0];
        Panel2.Visible = false;

    }

    protected void PageIndexChanging(Object sender, GridViewPageEventArgs e)
    {
        //頁面變更
        SqlDataSource1_Load(SqlDataSource1, e);

        string PageIndexTxt = "";
        PageIndexTxt = Request.QueryString["PageIndex"];
        if (PageIndexTxt != "")
        {

            GridView1.PageIndex = Convert.ToInt32(PageIndexTxt);

        }

    }

    protected void CancelBtn_Click(object sender, EventArgs e)
    {
        //取消刪除
        Session["DelNo"] = "";
        Panel1.Visible = false;
    }

    protected void GridView1_RowCommand(object sender, GridViewCommandEventArgs e)
    {

        if (e.CommandName == "DeleteData")
        {
            //===重要值抓取====開始

            int indexint = Convert.ToInt32(e.CommandArgument);
            string indexStr = Convert.ToString(GridView1.DataKeys[indexint]["CourseCode"].ToString());

            //===重要值抓取====結束

            Panel1.Visible = true;
            
            Session["DelNo"] = indexStr;

        }
    
    
    }

    protected void DelBtn2_Click(object sender, EventArgs e)
    {
        //刪除資料

        String rootWebConfigTxt = System.Configuration.ConfigurationManager.ConnectionStrings["MyDBConnectionString"].ToString();
        SqlConnection conn = new SqlConnection(rootWebConfigTxt);
        conn.Open();

        string SQLtxt3 = string.Format("delete from Class_CourseRelated where CourseCode='{0}'", Convert.ToString(Session["DelNo"]));
        SqlCommand Command3 = new SqlCommand(SQLtxt3, conn);
        Command3.ExecuteNonQuery();

        string SQLtxt4 = string.Format("delete from CourseDate where CourseCode='{0}'", Convert.ToString(Session["DelNo"]));
        SqlCommand Command4 = new SqlCommand(SQLtxt4, conn);
        Command4.ExecuteNonQuery();

        conn.Close();

        //===========記錄檔======================
        string AccountTxt = Convert.ToString(ViewState["AccountID"]);
        string IpTxt = "";
        string AcctionTxt = "刪除課程日期(" + Convert.ToString(Session["DelNo"]) + ")。";
        IpTxt = HttpContext.Current.Request.UserHostAddress;
        EventClass EventClass = new EventClass(AccountTxt, Session["AccountNoTxt1"].ToString(), PageName, AcctionTxt, IpTxt);
        //=================================
        Session["DelNo"] = "";
        Panel1.Visible = false;
        SqlDataSource1_Load(SqlDataSource1, e);

    }
    protected void Button1_Click(object sender, EventArgs e)
    {
        //新增課程日期
        //修改資料
        StringClass StringClass;
        String ErrorMessageTxt = "";

        int isokint = 12;


        //CourseHour
        if (CourseHour.Text == "")
        {
            ClientScript.RegisterStartupScript(GetType(), "fail", "alert('" + "請輸入課程時數" + "');", true);
            isokint = isokint - 1; //2
        }
        else
        {

            StringClass = new StringClass(CourseHour.Text, 6);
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

            CounterClass CounterTxt = new CounterClass();
            string CounterNotxt2 = CounterTxt.NewCounterTxt("/upload/", "CR", "", "CourseNo", 3, 8, "w");
            string CourseCodeTxt = CounterNotxt2;

            String rootWebConfigTxt = System.Configuration.ConfigurationManager.ConnectionStrings["MyDBConnectionString"].ToString();
            SqlConnection conn = new SqlConnection(rootWebConfigTxt);

            conn.Open();
            SqlCommand Command = new SqlCommand(@"INSERT Class_CourseRelated 
(ClassCode,CourseCode,CreateUser,Nu,Status) VALUES 
(@ClassCode,@CourseCode,@CreateUser,1,1)", conn);
            Command.Parameters.Add("@ClassCode", SqlDbType.NVarChar, 100, "ClassCode").Value = ClassCodeLb.Text;
            Command.Parameters.Add("@CourseCode", SqlDbType.NVarChar, 100, "CourseCode").Value = CourseCodeTxt;
            Command.Parameters.Add("@CreateUser", SqlDbType.NVarChar, 30, "EditUser").Value = Convert.ToString(ViewState["AccountID"]);
            Command.ExecuteNonQuery();

            SqlCommand Command2 = new SqlCommand(@"INSERT CourseDate 
(CourseCode,CourseDate,CourseType,CourseHour,ModifyDate,CreateUser,EditUser,Nu,Status) VALUES 
(@CourseCode,@CourseDate,1,@CourseHour,GetDate(),@CreateUser,@EditUser,1,1)", conn);
            Command2.Parameters.Add("@CourseCode", SqlDbType.NVarChar, 100, "CourseCode").Value = CourseCodeTxt;
            //string CourseDate2 = CourseDate.Text;
            Command2.Parameters.Add("@CourseDate", SqlDbType.DateTime, 8, "CourseDate").Value = Convert.ToDateTime(CourseDate.Text);
            Command2.Parameters.Add("@CourseHour", SqlDbType.Int, 4, "CourseHour").Value = Convert.ToInt32(CourseHour.Text);
            Command2.Parameters.Add("@CreateUser", SqlDbType.NVarChar, 30, "CreateUser").Value = Convert.ToString(ViewState["AccountID"]);
            Command2.Parameters.Add("@EditUser", SqlDbType.NVarChar, 30, "EditUser").Value = Convert.ToString(ViewState["AccountID"]);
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
            string AcctionTxt = "新增班級課程日期(" + ClassCodeLb.Text + ")。";
            IpTxt = HttpContext.Current.Request.UserHostAddress;
            EventClass EventClass = new EventClass(AccountTxt, Convert.ToString(ViewState["AccountNoTxt1"]), PageName, AcctionTxt, IpTxt);
            //=================================

            ClientScript.RegisterStartupScript(GetType(), "fail", "alert('" + "新增資料完成" + "');", true);
            SqlDataSource1_Load(SqlDataSource1, e);
            GridView1.DataBind();
            //GridView1.Focus();
            GridView1.FooterRow.Focus();
        }
    }

    protected void SqlDataSource1_Load(object sender, EventArgs e)
    {

        Security mySecurity = new Security();
        string indexTxt = mySecurity.Decrypt(Request.QueryString["index"]);

        string Sql = string.Format(@" select 
CourseDate.AutoNo 'AutoNo',
CourseDate.CourseCode 'CourseCode',
CourseDate.CourseDate 'CourseDate',
CourseDate.CourseHour 'CourseHour'
from Class_CourseRelated Class_CourseRelated 
Join CourseDate CourseDate on CourseDate.CourseCode=Class_CourseRelated.CourseCode 

 where Class_CourseRelated.ClassCode='{0}'", indexTxt);

        this.SqlDataSource1.SelectCommand = Sql;
        this.SqlDataSource1.SelectCommandType = SqlDataSourceCommandType.Text;
    
    }


}