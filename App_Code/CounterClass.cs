using System;
using System.Collections.Generic;
using System.Web;

/// <summary>
/// CounterClass 的摘要描述
/// </summary>
public class CounterClass
{
	public CounterClass()
	{
		//
		// TODO: 在此加入建構函式的程式碼
		//

	}

    //====================新的計數器==程式開始=====================
    //===

    public string NewCounterTxt(string ServerPath, string FirstChar, string FileNameChar, string FileNameTxt, int TypeNoInt, int FirstO, string RWstr)
    {

        string MyDate;
        MyDate = DateTime.Now.Date.ToString();
        char CharTxt = Convert.ToChar(" ");
        string[] MyDateArray = MyDate.Split(CharTxt);

        string MyDate2 = MyDateArray[0].ToString();
        CharTxt = Convert.ToChar("/");
        char CharTxt2 = Convert.ToChar("_");
        MyDate2 = MyDate2.Replace(CharTxt, CharTxt2);


        string path = HttpContext.Current.Request.MapPath("~" + ServerPath);

        switch (TypeNoInt)
        {
            //依檔名存取計數器 1
            case 1:
                MyDate2 = path + FileNameTxt + ".txt";
                break;

            //依日期存取每日計數器, 2
            case 2:
                MyDate2 = path + MyDate2 + FileNameChar + ".txt";
                break;

            //照片計數器,編號前面會有特殊英文字母 3
            case 3:
                MyDate2 = path + FileNameTxt + ".txt";
                break;

            //基本依檔名存取計數器
            default:
                MyDate2 = path + FileNameTxt + ".txt";
                break;
        }

        int CounterNo1;

        //當計數器檔案不存在時,產生檔案並從1計算
        if (!System.IO.File.Exists(MyDate2))
        {
            CounterNo1 = 1;
            System.IO.StreamWriter NoWriter1;
            NoWriter1 = new System.IO.StreamWriter(MyDate2, true);
            NoWriter1.WriteLine(CounterNo1.ToString());
            NoWriter1.Flush();
            NoWriter1.Close();
        }
        else
        {  //當檔案存在時抓取紀錄並+1存入或參數為r就只讀取數字

            if (RWstr == "r")
            {
                System.IO.StreamReader NoReader1;
                NoReader1 = new System.IO.StreamReader(MyDate2);
                CounterNo1 = Convert.ToInt32(NoReader1.ReadLine());
                NoReader1.Close();

            }
            else
            {
                System.IO.StreamReader NoReader1;
                NoReader1 = new System.IO.StreamReader(MyDate2);
                CounterNo1 = Convert.ToInt32(NoReader1.ReadLine()) + 1;
                NoReader1.Close();

                System.IO.StreamWriter NoWriter1;
                NoWriter1 = new System.IO.StreamWriter(MyDate2, false);
                NoWriter1.WriteLine(CounterNo1.ToString());
                NoWriter1.Flush();
                NoWriter1.Close();
            }
            //=============
        }
        //=====
        //===============參數FirstO 補零處理
        string FirstOTxt = "";
        if (FirstO != 0)
        {
            string CounterNo1txt=CounterNo1.ToString();
            int I = 1;
            if (CounterNo1txt.Length < FirstO)
            {
                while (I <= FirstO - CounterNo1txt.Length)
                {
                    FirstOTxt = FirstOTxt + "0";
                    I++;
                }
            }
        }
        //=======輸出的編號依TypeNoInt的參數有不同方式輸出
        string CounterNoOk = "";
        switch (TypeNoInt)
        {
            //計數器 單純數字 1
            case 1:
                CounterNoOk = FirstChar + FirstOTxt + CounterNo1.ToString();
                break;

            //每日計數器  單純數字 2
            case 2:
                CounterNoOk = FirstChar + FirstOTxt + CounterNo1.ToString();
                break;

            //照片計數器  編號前面會有特殊英文字母 3
            case 3:
                CounterNoOk = FirstChar + FirstOTxt + CounterNo1.ToString();
                break;

            default:
                CounterNoOk = FirstChar + FirstOTxt + CounterNo1.ToString();
                break;
        }

        return CounterNoOk;
    }

    //===
    //====================新的計數器==程式結束=====================

    




}