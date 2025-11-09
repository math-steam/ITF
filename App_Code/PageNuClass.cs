using System;
using System.Collections.Generic;
using System.Web;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;

/// <summary>
/// PageNuClass 的摘要描述
/// </summary>
public class PageNuClass
{
	public PageNuClass()
	{
		//
		// TODO: 在此加入建構函式的程式碼
		//
	}

    public int[] PageArray(string InputSQLtxt, int SetPage, int PageNu)
    {
        //Select Count(*) as Records From News where SelectWeb=1

        string SQLtxt=" Select Count(*) as Records From "+InputSQLtxt;

        SearchTableClass SearchTable = new SearchTableClass();
        DataTable MyDataTable = SearchTable.SearchTable(SQLtxt);

        /*
        String rootWebConfigTxt = System.Configuration.ConfigurationManager.ConnectionStrings["MyDBConnectionString"].ToString();
        SqlConnection conn = new SqlConnection(rootWebConfigTxt);
        conn.Open();
        SqlCommand cmd = new SqlCommand(InputSQLtxt, conn);
        SqlDataReader rd = cmd.ExecuteReader();
        */

        int PageTotal = 0; //總筆數
        int PageTNu = 0; //總頁數
        int RemainderNu = 0; //最後一頁餘數(除了之後剩餘筆數)
        int upPage = 0; //是否有上一頁
        int downPage = 0; //是否有下一頁
        int PageInt = 0; //目前頁共有幾筆
        int uptenPage=0; //是否有上十頁
        int downtenPage=0; //是否有下十頁
        int StartInt = 0; //開始筆數
        int indexPage = 0; //目前頁的整數
        int[] Page_Array;

        if (MyDataTable.Rows.Count < 1)
        {
            PageTotal = 0; //總筆數小於1,沒有資料,總筆數設定為1
            Page_Array = new int[] { 0,0,0,0,0,0,0,0,0,0,0,0 };
        }
        else {
            PageTotal = Convert.ToInt32(MyDataTable.Rows[0]["Records"]); //總筆數
            RemainderNu = PageTotal % SetPage; //最後一頁餘數(除了之後剩餘筆數)

            if (RemainderNu==0)
            {
                PageTNu = PageTotal / SetPage; //總筆數 除以 頁筆數=總頁數
            }
            else
            {
                PageTNu = PageTotal / SetPage + 1; //總筆數 除以 頁筆數 之後加1=總頁數
            }


            if(PageNu <= 1) //判斷是否有上一頁
            {
                 upPage = 0;
            }
            else{
                 upPage = 1;
            }


            if (PageNu >= PageTNu) //判斷是否有下一頁
            {
                downPage = 0;
            }
            else
            {
                downPage = 1;
            }

            // 開始筆數 As Integer = 頁筆數 * 目頁 - 頁筆數 + 1 '目前頁面第一筆筆數

            StartInt = SetPage * PageNu - SetPage + 1;

            if (PageNu == PageTNu)
            {
                if (RemainderNu == 0)
                {
                    PageInt= SetPage; //目前頁共幾筆=頁筆數
                }
                else {
                    PageInt = RemainderNu; //目前頁共幾筆=頁餘數
                }
            }
            else {
                PageInt = SetPage; //目前頁共幾筆=頁筆數
            }


            //判斷是否有上十頁
            if (PageNu / 10 >= 1)
            {
                uptenPage = 1; //有上十頁
            }
            else 
            {
                uptenPage = 0; //沒有上十頁
            }

            indexPage = PageNu + (10 - PageNu % 10); //目前頁的整數

            //判斷是否有下十頁
            if ((PageTNu - indexPage) >= 10)
            {
                downtenPage = 1; //有下十頁
            }
            else
            {
                downtenPage = 0; //沒有下十頁
            }

            //==============
            //{頁筆數, 目頁, 總筆數, 總頁數, 頁餘數, 上一頁, 下一頁, 開始筆數, 目頁共幾筆, 上十頁, 下十頁, 目頁整數}
            Page_Array = new int[] { PageInt, PageNu, PageTotal, PageTNu, RemainderNu, upPage, downPage, StartInt, PageInt, uptenPage, downtenPage, indexPage };
         }

        
        return Page_Array;
    
    }

}