using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;

public partial class Admin_PagePhotoShow : System.Web.UI.Page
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
                //Server.Transfer("Login.aspx");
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


            SqlDataSource1_Load(SqlDataSource1, e);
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

    protected void GridView1_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "DeleteData")
        {

            //刪除檔案
            int IndexInt = Convert.ToInt32(e.CommandArgument);

            string SQLtxt = string.Format(@" select * from FileRecord where AutoNo={0} ", IndexInt);
            SearchTableClass SearchTable = new SearchTableClass();
            DataTable FileTable = SearchTable.SearchTable(SQLtxt);

            string FileNo = FileTable.Rows[0]["FileNo"].ToString();
            string FileName = FileTable.Rows[0]["FileName"].ToString();

            FileClass FileClass = new FileClass();
            FileClass.FileDelete(FileName);

            String rootWebConfigTxt = System.Configuration.ConfigurationManager.ConnectionStrings["MyDBConnectionString"].ToString();
            SqlConnection conn = new SqlConnection(rootWebConfigTxt);
            conn.Open();

            string SQLtxt2 = string.Format("delete from FileRecord where AutoNo={0}", IndexInt);
            SqlCommand Command2 = new SqlCommand(SQLtxt2, conn);
            Command2.ExecuteNonQuery();

            string SQLtxt3 = string.Format("delete from P_PhotoRelated where FileNo='{0}'", FileNo);
            SqlCommand Command3 = new SqlCommand(SQLtxt3, conn);
            Command3.ExecuteNonQuery();

            conn.Close();

            SqlDataSource1_Load(SqlDataSource1, e);
        }
    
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

    protected void Button1_Click(object sender, EventArgs e)
    {
        //新增圖片
        StringClass StringClass;
        String ErrorMessageTxt = "";

        string PhotoFile1 = "";
        string PhotoFile2 = "";
        string PhotoFile3 = "";
        string PhotoFile4 = "";
        string PhotoFile5 = "";

        int isokint = 6;

        //檔案一
        if (FileUpload1.HasFile == false)
        {

        }
        else
        {
            String FileUpload1Txt = FileUpload1.FileName.ToString(); //檔案名字

            char dod = Convert.ToChar(".");
            string[] PhotoFileName = FileUpload1Txt.Split(dod);

            if (PhotoFileName[1].ToString() == "jpg" || PhotoFileName[1].ToString() == "JPG" || PhotoFileName[1].ToString() == "tif" || PhotoFileName[1].ToString() == "TIF")
            {

                PhotoFile1 = FileUpload1.FileName.ToString();
            }
            else
            {
                ClientScript.RegisterStartupScript(GetType(), "fail", "alert('" + "請用jpg或tif圖案格式並不可大於10MB" + "');", true);
                isokint = isokint - 1; //1
            }

        }

        //檔案二
        if (FileUpload2.HasFile == false)
        {

        }
        else
        {
            String FileUpload1Txt = FileUpload2.FileName.ToString(); //檔案名字

            char dod = Convert.ToChar(".");
            string[] PhotoFileName = FileUpload1Txt.Split(dod);

            if (PhotoFileName[1].ToString() == "jpg" || PhotoFileName[1].ToString() == "JPG" || PhotoFileName[1].ToString() == "tif" || PhotoFileName[1].ToString() == "TIF")
            {

                PhotoFile2 = FileUpload2.FileName.ToString();
            }
            else
            {
                ClientScript.RegisterStartupScript(GetType(), "fail", "alert('" + "請用jpg或tif圖案格式並不可大於10MB" + "');", true);
                isokint = isokint - 1; //2
            }

        }

        //檔案三
        if (FileUpload3.HasFile == false)
        {

        }
        else
        {
            String FileUpload1Txt = FileUpload3.FileName.ToString(); //檔案名字

            char dod = Convert.ToChar(".");
            string[] PhotoFileName = FileUpload1Txt.Split(dod);

            if (PhotoFileName[1].ToString() == "jpg" || PhotoFileName[1].ToString() == "JPG" || PhotoFileName[1].ToString() == "tif" || PhotoFileName[1].ToString() == "TIF")
            {

                PhotoFile3 = FileUpload3.FileName.ToString();
            }
            else
            {
                ClientScript.RegisterStartupScript(GetType(), "fail", "alert('" + "請用jpg或tif圖案格式並不可大於10MB" + "');", true);
                isokint = isokint - 1; //3
            }

        }

        //檔案四
        if (FileUpload4.HasFile == false)
        {

        }
        else
        {
            String FileUpload1Txt = FileUpload4.FileName.ToString(); //檔案名字

            char dod = Convert.ToChar(".");
            string[] PhotoFileName = FileUpload1Txt.Split(dod);

            if (PhotoFileName[1].ToString() == "jpg" || PhotoFileName[1].ToString() == "JPG" || PhotoFileName[1].ToString() == "tif" || PhotoFileName[1].ToString() == "TIF")
            {

                PhotoFile4 = FileUpload4.FileName.ToString();
            }
            else
            {
                ClientScript.RegisterStartupScript(GetType(), "fail", "alert('" + "請用jpg或tif圖案格式並不可大於10MB" + "');", true);
                isokint = isokint - 1; //4
            }

        }

        //檔案五
        if (FileUpload5.HasFile == false)
        {

        }
        else
        {
            String FileUpload1Txt = FileUpload5.FileName.ToString(); //檔案名字

            char dod = Convert.ToChar(".");
            string[] PhotoFileName = FileUpload1Txt.Split(dod);

            if (PhotoFileName[1].ToString() == "jpg" || PhotoFileName[1].ToString() == "JPG" || PhotoFileName[1].ToString() == "tif" || PhotoFileName[1].ToString() == "TIF")
            {

                PhotoFile5 = FileUpload5.FileName.ToString();
            }
            else
            {
                ClientScript.RegisterStartupScript(GetType(), "fail", "alert('" + "請用jpg或tif圖案格式並不可大於10MB" + "');", true);
                isokint = isokint - 1; //5
            }

        }
        //====檢驗結束

        if (isokint != 6)
        {

        }
        else
        {

            string FileNameTxt2 = PhotoFile1 + "," + PhotoFile2 + "," + PhotoFile3 + "," + PhotoFile4 + "," + PhotoFile5;

            char dod2 = Convert.ToChar(",");
            string[] FileName;
            FileName = FileNameTxt2.Split(dod2);
            int testint2 = 0;

            Security mySecurity = new Security();
            string indexTxt = mySecurity.Decrypt(Request.QueryString["index"]);

            /*
            string SQLtxt = string.Format(@"select AutoNo,NewsNo from NewsTitle where AutoNo={0}", indexTxt);
            SearchTableClass SearchTable = new SearchTableClass();
            DataTable MyDataTable = SearchTable.SearchTable(SQLtxt);

            string NewsNoTxt = "";
            NewsNoTxt = MyDataTable.Rows[0]["NewsNo"].ToString();
            */

            foreach (string m in FileName)
            {

                if (m == "")
                {
                    testint2 = testint2 + 1;
                }
                else
                {
                    testint2 = testint2 + 1;

                    //======================
                    //======================
                    //======================
                    CounterClass CounterTxt = new CounterClass();
                    string CounterNotxt2 = "";
                    string FileNameTxt = "";
                    FileClass FileClass = new FileClass();

                    String rootWebConfigTxt = System.Configuration.ConfigurationManager.ConnectionStrings["MyDBConnectionString"].ToString();
                    SqlConnection conn = new SqlConnection(rootWebConfigTxt);

                    string SQLtxt1 = "";
                    string SQLtxt2 = "";

                    switch (testint2)
                    {
                        case 1:
                            SQLtxt1 = "";
                            SQLtxt2 = "";

                            CounterNotxt2 = CounterTxt.NewCounterTxt("/upload/", "F", "", "FileNo", 3, 8, "w");
                            FileNameTxt = CounterNotxt2;
                            string[] FileName_Txt1 = m.Split(Convert.ToChar("."));
                            string FileNameTxt31 = FileNameTxt + ".jpg";

                            FileClass.FileUpload(FileUpload1, FileNameTxt + "." + FileName_Txt1[1]);

                            SQLtxt1 = string.Format(@" INSERT FileRecord (FileNo,FileName,Nu,Status,ModifyDate,EditUser) VALUES ('{0}','{1}',{2},{3},GETDATE(),'{4}') ", FileNameTxt, FileNameTxt31, 200, 1, Convert.ToString(ViewState["AccountID"]));
                            SQLtxt2 = string.Format(@" INSERT P_PhotoRelated (PageCode,FileNo,CreateUser) VALUES ('{0}','{1}','{2}')", indexTxt, FileNameTxt, Convert.ToString(ViewState["AccountID"]));

                            //==string path_fileName = HttpContext.Current.Request.MapPath("~/Upload/") + FileNameTxt + "." + FileName_Txt[1];
                            //==FileClass.fixPhoto(path_fileName, Server.MapPath("~/Upload/"), FileNameTxt, 180, 135, 1);

                            //=== Response.Write("<h3>" + testint2 + "," + m + "</h3>");
                            break;

                        case 2:
                            SQLtxt1 = "";
                            SQLtxt2 = "";

                            CounterNotxt2 = CounterTxt.NewCounterTxt("/upload/", "F", "", "FileNo", 3, 8, "w");
                            FileNameTxt = CounterNotxt2;
                            string[] FileName_Txt2 = m.Split(Convert.ToChar("."));
                            string FileNameTxt32 = FileNameTxt + ".jpg";

                            FileClass.FileUpload(FileUpload2, FileNameTxt + "." + FileName_Txt2[1]);

                            SQLtxt1 = string.Format(@" INSERT FileRecord (FileNo,FileName,Nu,Status,ModifyDate,EditUser) VALUES ('{0}','{1}',{2},{3},GETDATE(),'{4}') ", FileNameTxt, FileNameTxt32, 200, 1, Convert.ToString(ViewState["AccountID"]));
                            SQLtxt2 = string.Format(@" INSERT P_PhotoRelated (PageCode,FileNo,CreateUser) VALUES ('{0}','{1}','{2}')", indexTxt, FileNameTxt, Convert.ToString(ViewState["AccountID"]));


                            // Response.Write("<h3>" + testint2 + "," + m + "</h3>");
                            break;

                        case 3:
                            SQLtxt1 = "";
                            SQLtxt2 = "";

                            CounterNotxt2 = CounterTxt.NewCounterTxt("/upload/", "F", "", "FileNo", 3, 8, "w");
                            FileNameTxt = CounterNotxt2;
                            string[] FileName_Txt3 = m.Split(Convert.ToChar("."));
                            string FileNameTxt33 = FileNameTxt + ".jpg";

                            FileClass.FileUpload(FileUpload3, FileNameTxt + "." + FileName_Txt3[1]);

                            SQLtxt1 = string.Format(@" INSERT FileRecord (FileNo,FileName,Nu,Status,ModifyDate,EditUser) VALUES ('{0}','{1}',{2},{3},GETDATE(),'{4}') ", FileNameTxt, FileNameTxt33, 200, 1, Convert.ToString(ViewState["AccountID"]));
                            SQLtxt2 = string.Format(@" INSERT P_PhotoRelated (PageCode,FileNo,CreateUser) VALUES ('{0}','{1}','{2}')", indexTxt, FileNameTxt, Convert.ToString(ViewState["AccountID"]));


                            // Response.Write("<h3>" + testint2 + "," + m + "</h3>");
                            break;

                        case 4:
                            SQLtxt1 = "";
                            SQLtxt2 = "";

                            CounterNotxt2 = CounterTxt.NewCounterTxt("/upload/", "F", "", "FileNo", 3, 8, "w");
                            FileNameTxt = CounterNotxt2;
                            string[] FileName_Txt4 = m.Split(Convert.ToChar("."));
                            string FileNameTxt34 = FileNameTxt + ".jpg";

                            FileClass.FileUpload(FileUpload4, FileNameTxt + "." + FileName_Txt4[1]);

                            SQLtxt1 = string.Format(@" INSERT FileRecord (FileNo,FileName,Nu,Status,ModifyDate,EditUser) VALUES ('{0}','{1}',{2},{3},GETDATE(),'{4}') ", FileNameTxt, FileNameTxt34, 200, 1, Convert.ToString(ViewState["AccountID"]));
                            SQLtxt2 = string.Format(@" INSERT P_PhotoRelated (PageCode,FileNo,CreateUser) VALUES ('{0}','{1}','{2}')", indexTxt, FileNameTxt, Convert.ToString(ViewState["AccountID"]));


                            // Response.Write("<h3>" + testint2 + "," + m + "</h3>");
                            break;

                        case 5:
                            SQLtxt1 = "";
                            SQLtxt2 = "";

                            CounterNotxt2 = CounterTxt.NewCounterTxt("/upload/", "F", "", "FileNo", 3, 8, "w");
                            FileNameTxt = CounterNotxt2;
                            string[] FileName_Txt5 = m.Split(Convert.ToChar("."));
                            string FileNameTxt35 = FileNameTxt + ".jpg";

                            FileClass.FileUpload(FileUpload5, FileNameTxt + "." + FileName_Txt5[1]);

                            SQLtxt1 = string.Format(@" INSERT FileRecord (FileNo,FileName,Nu,Status,ModifyDate,EditUser) VALUES ('{0}','{1}',{2},{3},GETDATE(),'{4}') ", FileNameTxt, FileNameTxt35, 200, 1, Convert.ToString(ViewState["AccountID"]));
                            SQLtxt2 = string.Format(@" INSERT P_PhotoRelated (PageCode,FileNo,CreateUser) VALUES ('{0}','{1}','{2}')", indexTxt, FileNameTxt, Convert.ToString(ViewState["AccountID"]));

                            // Response.Write("<h3>" + testint2 + "," + m + "</h3>");
                            break;

                        default:
                            break;
                    }

                    conn.Open();

                    SqlCommand Command = new SqlCommand(SQLtxt1, conn);
                    Command.ExecuteNonQuery();
                    SqlCommand Command2 = new SqlCommand(SQLtxt2, conn);
                    Command2.ExecuteNonQuery();

                    conn.Close();

                    SqlDataSource1_Load(SqlDataSource1, e);

                    /*
                    string SQLtxt = string.Format(@" select FileRecord.* from P_PhotoRelated P_PhotoRelated
 Join NewsTitle NewsTitle on NewsTitle.NewsNo=N_PhotoRelated.NewsNo
 Join FileRecord FileRecord on FileRecord.FileNo=N_PhotoRelated.FileNo
 where NewsTitle.AutoNo={0}", indexTxt);
                    SearchTableClass SearchTable2 = new SearchTableClass();
                    GridView1.DataSource = SearchTable2.SearchTable(SQLtxt);
                    GridView1.DataBind();
                    */
                    //======================
                    //======================
                    //======================                
                }

                //===
            }


            //==
        }


        //=====
    }

    public string FilePath(string FileName)
    {
        string UploadPath = "/upload/Photo/";
        return UploadPath + FileName;
    }


    protected void SqlDataSource1_Load(object sender, EventArgs e)
    {

        Security mySecurity = new Security();
        string indexTxt = "";
        string UploadPath = "/EasyGo/upload/Photo/";
        if (Request.QueryString["index"] != null || Request.QueryString["index"] != "")
        {

            indexTxt = mySecurity.Decrypt(Request.QueryString["index"]);

        }

        string Sql = string.Format(@" select FileRecord.AutoNo 'AutoNo','{0}'+FileRecord.FileName 'PhotoPath',FileRecord.* from P_PhotoRelated P_PhotoRelated
 Join PageFile PageFile on PageFile.PageCode=P_PhotoRelated.PageCode
 Join FileRecord FileRecord on FileRecord.FileNo=P_PhotoRelated.FileNo
 where PageFile.PageCode='{1}'", UploadPath, indexTxt);

        this.SqlDataSource1.SelectCommand = Sql;
        this.SqlDataSource1.SelectCommandType = SqlDataSourceCommandType.Text;

    }
}