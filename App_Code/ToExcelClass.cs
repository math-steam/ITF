using System;
using System.Collections.Generic;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

using System.Data;
using System.Data.SqlClient;
using System.Configuration;

/// <summary>
/// ToExcelClass 的摘要描述
/// </summary>
public class ToExcelClass
{
	public ToExcelClass()
	{
		//
		// TODO: 在此加入建構函式的程式碼
		//
	}
    // 使用方式：
    // ToExcelClass ToExcelClass = new ToExcelClass();
    // ToExcelClass.ExportExcel(GridView1, "作品資料列表", GridView1.Page);
    public static void ExportExcel(System.Web.UI.WebControls.GridView vGridView, string vFileName, Page vPage)
    {
        ExportToOfficeFile(vGridView, vFileName + ".xls", vPage);
    }

    public static void ExportWord(System.Web.UI.WebControls.GridView vGridView, string vFileName, Page vPage)
    {
        ExportToOfficeFile(vGridView, vFileName + ".doc", vPage);
    }

    private static void ExportToOfficeFile(System.Web.UI.WebControls.GridView vGridView, string vFileName, Page vPage)
    {
        //關閉換頁跟排序  
        //說明：若GridView無分頁功能、或有啟用分頁但只有1頁的資料時，則直接將資料Render出來  
        //      若有啟用分頁功能且頁數有2頁以上，當DataSource為null時，則不進行轉換為Excel的動作  

        if (vGridView.AllowPaging && vGridView.DataSource != null)
        {
            vGridView.AllowSorting = false;
            vGridView.AllowPaging = false;
            vGridView.DataBind();
        }

        if (vGridView.PageCount == 1)
        {

            //瀏覽器為IE時將檔名編碼，避免存檔後中文檔名會變亂碼  
            string strFileName = string.Empty;
            if (HttpContext.Current.Request.Browser.Browser == "IE")
                strFileName = HttpUtility.UrlPathEncode(vFileName);
            else
                strFileName = vFileName;

            HttpContext.Current.Response.Clear();
            HttpContext.Current.Response.Cache.SetCacheability(HttpCacheability.NoCache);
            HttpContext.Current.Response.ContentType = "application/vnd.xls";
            HttpContext.Current.Response.AddHeader("content-disposition", "attachment;filename=" + strFileName);
            HttpContext.Current.Response.AddHeader("mata", "http-equiv=Content-Type content=text/html;charset=big5");


            //註：若中文字會變亂碼，則替換下面的程式試試  
            //HttpContext.Current.Response.ContentEncoding = System.Text.Encoding.GetEncoding("big5")   
            //HttpContext.Current.Response.Write("<meta http-equiv=Content-Type content=text/html;charset=utf-8>")  
            //HttpContext.Current.Response.Write("<head><meta http-equiv=Content-Type content=text/html;charset=big5></head>")  
            //HttpContext.Current.Response.Charset = "big5";  

            System.IO.StringWriter sw = new System.IO.StringWriter();
            System.Web.UI.HtmlTextWriter htw = new System.Web.UI.HtmlTextWriter(sw);

            //建立假HtmlForm避免以下錯誤：  
            //Control 'GridView1' of type 'GridView' must be placed inside a form tag with runat=server  
            //另一種做法是建立 override VerifyRenderingInServerForm function，在function內不寫程式碼  
            //這樣就可以直接執行 GridView1.RenderControl(htw)  

            System.Web.UI.HtmlControls.HtmlForm hf = new System.Web.UI.HtmlControls.HtmlForm();
            vPage.Controls.Add(hf);
            hf.Controls.Add(vGridView);
            hf.RenderControl(htw);

            HttpContext.Current.Response.Write(sw.ToString().Replace("<div>", "").Replace("</div>", ""));
            HttpContext.Current.Response.End();
        }
        else
        {
            throw new ArgumentException("無資料來源！GridView有分頁時，" +
                "在呼叫SaveToOfficeFile函式前須重新繫結資料，" +
                "請在呼叫此函式前再次給予資料來源！");
        }
    }
}