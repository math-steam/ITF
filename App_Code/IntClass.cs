using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;

/// <summary>
/// IntClass 的摘要描述
/// 
/// 確認數字或價格是否輸入正確的驗證
/// 
/// 狀態變數說明:(StatusCode)
/// 1.大於數值1,小於數值3(新增 價格欄位使用)
/// </summary>
public class IntClass
{
    //定義變數與欄位
    public string ErrorMessage;
    public int ErrorNo = 0;

    public IntClass(string TableValueName, string IntNu1, string IntNu2, int StatusCode)
	{
		//
		// TODO: 在此加入建構函式的程式碼
		//


        switch (StatusCode)
        {

            //1.大於數值1,小於數值3(新增 價格欄位使用)
            case 1:

                if (IntCheck1(TableValueName,IntNu1) > 0)
                {
                    ErrorMessage = "";
                }
                else
                {

                    ErrorMessage = "數字或金額並不正確,請再確認! ";
                }
                break;
            //2.大於數值1,小於數值3,數字差不能超過數值2(定價與優惠價欄位使用)
            case 2:

                if (IntCheck2(TableValueName, IntNu1,IntNu2) > 0)
                {
                    ErrorMessage = "";
                }
                else
                {

                    ErrorMessage = "數字或金額並不正確,請再確認! ";
                }
                break;
        }



	}

    private int IntCheck1(string TableValueName, string IntNu)
    {
        string SQLtxt = "";
        int IntValue=Convert.ToInt32(IntNu);
        int Value_1, Value_2, Value_3;

        int BackValue = 0;

        SQLtxt = string.Format(@"select Value_1,Value_2,Value_3 from ValueSet 
where ValueName='{0}' and Status=1", TableValueName);

        SearchTableClass SearchTable = new SearchTableClass();
        DataTable MyDataTable = SearchTable.SearchTable(SQLtxt);

        Value_1 = Convert.ToInt32(MyDataTable.Rows[0]["Value_1"].ToString());
        Value_2 = Convert.ToInt32(MyDataTable.Rows[0]["Value_2"].ToString());
        Value_3 = Convert.ToInt32(MyDataTable.Rows[0]["Value_3"].ToString());

        if (IntValue >= Value_1 && IntValue <= Value_3)
        {

            BackValue = 1;

        }
        else {

            BackValue = 0;
        
        }

        MyDataTable.Clear();
        
        return BackValue;
    }

    private int IntCheck2(string TableValueName, string IntNu1,string IntNu2)
    {

        string SQLtxt = "";

        int IntValue1 = Convert.ToInt32(IntNu1);
        int IntValue2 = Convert.ToInt32(IntNu2);

        int Value_1, Value_2, Value_3;

        int BackValue = 0;

        SQLtxt = string.Format(@"select Value_1,Value_2,Value_3 from ValueSet 
where ValueName='{0}' and Status=1", TableValueName);

        SearchTableClass SearchTable = new SearchTableClass();
        DataTable MyDataTable = SearchTable.SearchTable(SQLtxt);

        Value_1 = Convert.ToInt32(MyDataTable.Rows[0]["Value_1"].ToString());
        Value_2 = Convert.ToInt32(MyDataTable.Rows[0]["Value_2"].ToString());
        Value_3 = Convert.ToInt32(MyDataTable.Rows[0]["Value_3"].ToString());

        if (IntValue1 - IntValue2 <= Value_2 && IntValue1 >= Value_1 && IntValue1 <= Value_3 && IntValue2 >= Value_1 && IntValue2 <= Value_3 && IntValue1 >= IntValue2)
        {
            BackValue = 1;
        }
        else
        {
            BackValue = 0;
        }

        MyDataTable.Clear();

        return BackValue;
    }

}