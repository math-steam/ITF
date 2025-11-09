using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;

public partial class Admin_Degree_Edit : System.Web.UI.Page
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

                string SQLtxt = string.Format(@"select Degree.AutoNo 'AutoNo',Degree.DegreeCode 'DegreeCode',
Degree.DegreeNu 'DegreeNu',Degree.DegreeName 'DegreeName',
Degree.DegreeEName 'DegreeEName',
Degree.DegreeTxt 'DegreeTxt',Degree.ModifyDate 'ModifyDate',Degree.Nu 'Nu',Degree.Status 'Status'
from Degree Degree 
where Degree.DegreeCode='{0}' ", indexTxt);

                SearchTableClass SearchTable = new SearchTableClass();
                DataTable MyDataTable2 = SearchTable.SearchTable(SQLtxt);

                DegreeCodeLb.Text = MyDataTable2.Rows[0]["DegreeCode"].ToString();
                DegreeNu.Text = MyDataTable2.Rows[0]["DegreeNu"].ToString();
                DegreeTxt.Text = MyDataTable2.Rows[0]["DegreeTxt"].ToString();
                DegreeName.Text = MyDataTable2.Rows[0]["DegreeName"].ToString();
                DegreeEName.Text = MyDataTable2.Rows[0]["DegreeEName"].ToString();
                NuTxt.Text = MyDataTable2.Rows[0]["Nu"].ToString();
                Status.SelectedValue = MyDataTable2.Rows[0]["Status"].ToString();

                SQLtxt = "";
                MyDataTable2.Dispose();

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
        Response.Redirect("Degree_Show.aspx?ID=" + AccountTxt_D + "&PageIndex=" + PageIndexTxt);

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
        //修改資料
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
            string IpTxt = "";
            IpTxt = HttpContext.Current.Request.UserHostAddress;


            String rootWebConfigTxt = System.Configuration.ConfigurationManager.ConnectionStrings["MyDBConnectionString"].ToString();
            SqlConnection conn = new SqlConnection(rootWebConfigTxt);

            conn.Open();

            SqlCommand Command = new SqlCommand(@"Update Degree set DegreeName=@DegreeName,
DegreeEName=@DegreeEName,DegreeTxt=@DegreeTxt,DegreeNu=@DegreeNu,
ModifyDate=GetDate(),EditUser=@EditUser,Nu=@Nu,Status=@Status where DegreeCode=@DegreeCode ", conn);

            Command.Parameters.Add("@DegreeCode", SqlDbType.NVarChar, 100, "DegreeCode").Value = DegreeCodeLb.Text;
            Command.Parameters.Add("@DegreeName", SqlDbType.NVarChar, 100, "DegreeName").Value = DegreeName.Text;
            Command.Parameters.Add("@DegreeEName", SqlDbType.NVarChar, 100, "DegreeEName").Value = DegreeEName.Text;
            Command.Parameters.Add("@DegreeTxt", SqlDbType.NVarChar, 1000, "DegreeTxt").Value = DegreeTxt.Text;
            Command.Parameters.Add("@DegreeNu", SqlDbType.Int, 4, "DegreeNu").Value = Convert.ToInt32(DegreeNu.Text);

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
            // string IpTxt = "";
            string AcctionTxt = "修改級數資料(" + DegreeName.Text + ")。";
            // IpTxt = HttpContext.Current.Request.UserHostAddress;
            EventClass EventClass = new EventClass(AccountTxt, Convert.ToString(ViewState["AccountNoTxt1"]), PageName, AcctionTxt, IpTxt);
            //=================================

            ClientScript.RegisterStartupScript(GetType(), "fail", "alert('" + "變更資料儲存完成" + "');", true);

        }

    }

}