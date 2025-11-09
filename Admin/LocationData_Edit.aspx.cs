using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;

public partial class Admin_LocationData_Edit : System.Web.UI.Page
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
                    Response.Redirect("menu.aspx?error=201&ID=" + AccountTxt_D);
                }
            }
        
            string SQLtxt = "";

            string indexTxt = "";

            if (Request.QueryString["index"] != null || Request.QueryString["index"] != "")
            {
                indexTxt = mySecurity.Decrypt(Request.QueryString["index"]);

                SQLtxt = string.Format(@"select * from LocationData LocationData where LctCode='{0}' ", indexTxt);

                SearchTableClass SearchTable2 = new SearchTableClass();
                DataTable MyDataTable2 = SearchTable2.SearchTable(SQLtxt);

                LctCodeLb.Text = MyDataTable2.Rows[0]["LctCode"].ToString();
                LctNameTxt.Text=MyDataTable2.Rows[0]["LctName"].ToString();
BranchNameTxt.Text=MyDataTable2.Rows[0]["BranchName"].ToString();

Tel1Txt.Text=MyDataTable2.Rows[0]["Tel1"].ToString();
Tel2Txt.Text=MyDataTable2.Rows[0]["Tel2"].ToString();
AddressTxt.Text=MyDataTable2.Rows[0]["Address"].ToString();

ContactNameTxt.Text=MyDataTable2.Rows[0]["ContactName"].ToString();

CKEditorControl1.Text=MyDataTable2.Rows[0]["ORTItxt"].ToString();
NuTxt.Text=MyDataTable2.Rows[0]["Nu"].ToString();

Status.SelectedValue = MyDataTable2.Rows[0]["Status"].ToString();


            }
            //=====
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
        Response.Redirect("LocationData_Show.aspx?ID=" + AccountTxt_D + "&PageIndex=" + PageIndexTxt);
 
    }
    protected void Button1_Click(object sender, EventArgs e)
    {
        //修改資料

        StringClass StringClass;
        String ErrorMessageTxt = "";

        int isokint = 12;

                //庇護工場名稱
        if (LctNameTxt.Text == "")
        {
            ClientScript.RegisterStartupScript(GetType(), "fail", "alert('" + "請輸入庇護工場名稱" + "');", true);
            isokint = isokint - 1; //3
        }
        else
        {
            StringClass = new StringClass(LctNameTxt.Text, 3);
            ErrorMessageTxt = StringClass.ErrorMessage;
            if (ErrorMessageTxt != "")
            {
                ClientScript.RegisterStartupScript(GetType(), "fail", "alert('" + ErrorMessageTxt + "');", true);
                isokint = isokint - 1; //3
            }
        }

        //辦理單位名稱
        if (BranchNameTxt.Text == "")
        {
            ClientScript.RegisterStartupScript(GetType(), "fail", "alert('" + "請輸入辦理單位名稱" + "');", true);
            isokint = isokint - 1; //3
        }
        else
        {
            StringClass = new StringClass(BranchNameTxt.Text, 3);
            ErrorMessageTxt = StringClass.ErrorMessage;
            if (ErrorMessageTxt != "")
            {
                ClientScript.RegisterStartupScript(GetType(), "fail", "alert('" + ErrorMessageTxt + "');", true);
                isokint = isokint - 1; //3
            }
        }

        //連絡人
        if (ContactNameTxt.Text == "")
        {
            ClientScript.RegisterStartupScript(GetType(), "fail", "alert('" + "請輸入連絡人" + "');", true);
            isokint = isokint - 1; //3
        }
        else
        {
            StringClass = new StringClass(ContactNameTxt.Text, 3);
            ErrorMessageTxt = StringClass.ErrorMessage;
            if (ErrorMessageTxt != "")
            {
                ClientScript.RegisterStartupScript(GetType(), "fail", "alert('" + ErrorMessageTxt + "');", true);
                isokint = isokint - 1; //3
            }
        }

        //電話1 Tel1Txt
        if (Tel1Txt.Text == "")
        {
            ClientScript.RegisterStartupScript(GetType(), "fail", "alert('" + "請輸入電話1" + "');", true);
            isokint = isokint - 1; //3
        }
        else
        {
            StringClass = new StringClass(Tel1Txt.Text, 10);
            ErrorMessageTxt = StringClass.ErrorMessage;
            if (ErrorMessageTxt != "")
            {
                ClientScript.RegisterStartupScript(GetType(), "fail", "alert('" + ErrorMessageTxt + "');", true);
                isokint = isokint - 1; //3
            }
        }

        //電話2 Tel2Txt
        if (Tel2Txt.Text != "")
        {
            StringClass = new StringClass(Tel2Txt.Text, 10);
            ErrorMessageTxt = StringClass.ErrorMessage;
            if (ErrorMessageTxt != "")
            {
                ClientScript.RegisterStartupScript(GetType(), "fail", "alert('" + ErrorMessageTxt + "');", true);
                isokint = isokint - 1; //3
            }
        }

        //地址 AddressTxt
        if (AddressTxt.Text == "")
        {
            ClientScript.RegisterStartupScript(GetType(), "fail", "alert('" + "請輸入地址" + "');", true);
            isokint = isokint - 1; //3
        }
        else
        {
            StringClass = new StringClass(AddressTxt.Text,7);
            ErrorMessageTxt = StringClass.ErrorMessage;
            if (ErrorMessageTxt != "")
            {
                ClientScript.RegisterStartupScript(GetType(), "fail", "alert('" + ErrorMessageTxt + "');", true);
                isokint = isokint - 1; //3
            }
        }

        //營業項目簡介 CKEditorControl1
        if (CKEditorControl1.Text == "")
        {
            ClientScript.RegisterStartupScript(GetType(), "fail", "alert('" + "請輸入營業項目簡介" + "');", true);
            isokint = isokint - 1; //3
        }
        else
        {
            StringClass = new StringClass(CKEditorControl1.Text, 9);
            ErrorMessageTxt = StringClass.ErrorMessage;
            if (ErrorMessageTxt != "")
            {
                ClientScript.RegisterStartupScript(GetType(), "fail", "alert('" + ErrorMessageTxt + "');", true);
                isokint = isokint - 1; //3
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

            //LctCode,LctName,BranchName,Tel1,Tel2,Address,ORTItxt,ContactName,ModifyDate,CreateUser,EditUser,Nu,Status
            //@LctCode,@LctName,@BranchName,@Tel1,@Tel2,@Address,@ORTItxt,@ContactName,GetDate(),@CreateUser,@EditUser,@Nu,@Status

            SqlCommand Command = new SqlCommand(@"Update LocationData 
set LctName=@LctName,BranchName=@BranchName,Tel1=@Tel1,Tel2=@Tel2,
Address=@Address,ORTItxt=@ORTItxt,ContactName=@ContactName,
ModifyDate=GetDate(),EditUser=@EditUser,Nu=@Nu,Status=@Status where LctCode=@LctCode ", conn);

            Command.Parameters.Add("@LctName", SqlDbType.NVarChar, 100, "LctName").Value = LctNameTxt.Text;
            Command.Parameters.Add("@BranchName", SqlDbType.NVarChar, 100, "BranchName").Value = BranchNameTxt.Text;
            Command.Parameters.Add("@Tel1", SqlDbType.NVarChar, 30, "Tel1").Value = Tel1Txt.Text;
            Command.Parameters.Add("@Tel2", SqlDbType.NVarChar, 30, "Tel2").Value = Tel2Txt.Text;
            Command.Parameters.Add("@Address", SqlDbType.NVarChar, 200, "Address").Value = AddressTxt.Text;
            Command.Parameters.Add("@ORTItxt", SqlDbType.NVarChar, 1000, "ORTItxt").Value = CKEditorControl1.Text;
            Command.Parameters.Add("@ContactName", SqlDbType.NVarChar, 50, "ContactName").Value = ContactNameTxt.Text;
            Command.Parameters.Add("@EditUser", SqlDbType.NVarChar, 30, "EditUser").Value = Convert.ToString(ViewState["AccountID"]);
            Command.Parameters.Add("@Nu", SqlDbType.Int, 4, "Nu").Value = Convert.ToInt32(NuTxt.Text);
            Command.Parameters.Add("@Status", SqlDbType.Int, 4, "Status").Value = Status.SelectedValue;

            Command.Parameters.Add("@LctCode", SqlDbType.NVarChar, 100, "LctCode").Value = LctCodeLb.Text;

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
            string AcctionTxt = "修改工場資料(" + LctCodeLb.Text + "；名稱為：" + LctNameTxt.Text + ")。";
            IpTxt = HttpContext.Current.Request.UserHostAddress;
            EventClass EventClass = new EventClass(AccountTxt, Convert.ToString(ViewState["AccountNoTxt1"]), PageName, AcctionTxt, IpTxt);
            //=================================

            ClientScript.RegisterStartupScript(GetType(), "fail", "alert('" + "變更資料儲存完成" + "');", true);
        
        }

    }


    protected void Button2_Click(object sender, EventArgs e)
    {
        //清除欄位資料
        LctNameTxt.Text = "";
        BranchNameTxt.Text = "";
        ContactNameTxt.Text = "";
        Tel1Txt.Text = "";
        Tel2Txt.Text = "";
        AddressTxt.Text = "";
        CKEditorControl1.Text = "";
        NuTxt.Text = "";
    }
}