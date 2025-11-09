using System;
using System.Collections.Generic;
using System.Web;

/// <summary>
/// StringClass 的摘要描述
/// 確認文字是否輸入正確的驗證
/// 
/// 狀態變數說明:(StatusCode)
/// 1.英文字串,可以含數字,不含符號.(帳號欄位使用)
/// 2.英文字串,一定要含數字,不含符號(密碼使用).
/// 3.中英文字串,可以含數字,不含符號.(中英文字串名稱使用).
/// 4.中英文字串,可以含數字,含@與.符號(E-mail使用)
/// 5.英文字串,不含數字,不可以有符號(英文編碼使用)
/// 6.只有數字,不可以有符號(數值檢查使用)
/// 7.中英文字串可以含數字,不可以有特殊符號(文章文字檢查使用)
/// 8.中英文字串可以含數字,可以有網址的特殊符號(網址檢查使用)
/// 9.中英文字串可以含數字,可以有網址的特殊符號(HTML使用)
/// </summary>
public class StringClass
{
    //
    //定義變數與欄位
    public string ErrorMessage;
    public int ErrorNo = 0;

    public StringClass(string InputString, int StatusCode)
	{

        switch (StatusCode)
        {
            //1.英文字串,可以含數字,不含符號.(帳號欄位使用)
            case 1:

                if ((InputString.Length != 0 && NumberConfirm(InputString, "abcdefghijklnmopqrstuvwxyz") > 0 && (NumberConfirm(InputString, "abcdefghijklnmopqrstuvwxyz") + NumberConfirm(InputString, "ABCDEFGHIJKLNMOPQRSTUVWXYZ") + NumberConfirm(InputString, "1234567890")) == InputString.Length) || InputString.Length != 0 && NumberConfirm(InputString, "ABCDEFGHIJKLNMOPQRSTUVWXYZ") > 0 && (NumberConfirm(InputString, "abcdefghijklnmopqrstuvwxyz") + NumberConfirm(InputString, "ABCDEFGHIJKLNMOPQRSTUVWXYZ") + NumberConfirm(InputString, "1234567890")) == InputString.Length)
                {
                    ErrorMessage = "";
                }
                else {

                    ErrorMessage = "請輸入正確英文或英文含數字的帳號 Please enter the correct account!";
                }
                break;

            //2.英文字串,一定要含數字,不含符號,不含空白(密碼使用).
            case 2:

                if (NumberConfirm(InputString, "abcdefghijklnmopqrstuvwxyz") + NumberConfirm(InputString, "ABCDEFGHIJKLNMOPQRSTUVWXYZ") != 0 && NumberConfirm(InputString, "1234567890") != 0 && NumberConfirm(InputString, "abcdefghijklnmopqrstuvwxyz") != 0 && NumberConfirm(InputString, "abcdefghijklnmopqrstuvwxyz") + NumberConfirm(InputString, "ABCDEFGHIJKLNMOPQRSTUVWXYZ") + NumberConfirm(InputString, "1234567890") == InputString.Length)
                {
                    ErrorMessage = "";
                    //ErrorMessage = "密碼是正確的 The password is correct";
                }
                else
                {
                    ErrorMessage = "請輸入正確的密碼 Please enter the correct password!";
                }
                break;

            //3.中英文字串,可以含數字,不含符號.(中英文字串名稱使用).
            case 3:

                if (NumberConfirm(InputString, "!@$%^*-=[]{}|:;\\\"'<>,./") == 0)
                {
                    ErrorMessage = "";
                    //ErrorMessage = "文字是正確的 The text is correct";
                }
                else
                {
                    ErrorMessage = "你輸入了特殊符號 You to enter special symbols not allowed!";
                }

                break;

            //4.中英文字串,可以含數字,含@與.符號(E-mail使用)
            case 4:
                if (NumberConfirm(InputString, "ABCDEFGHIJKLNMOPQRSTUVWXYZ") + NumberConfirm(InputString, "!#$%^&*()=+[]{}|:;\\\"'<>,/") + NumberConfirm(InputString, " ") == 0)
                {
                    ErrorMessage = "";
                    //ErrorMessage = "E-mail位址是正確的 The E-mail is correct";

                }
                else
                {
                    ErrorMessage = "請輸入正確的E-mail位址 Please enter a valid E-mail!";
                }
                break;

            //5.英文字串,不含數字,不可以有符號(英文編碼使用)
            case 5:
                if (NumberConfirm(InputString, "ABCDEFGHIJKLNMOPQRSTUVWXYZ") + NumberConfirm(InputString, "abcdefghijklnmopqrstuvwxyz") == InputString.Length)
                {
                    ErrorMessage = "";

                }
                else
                {
                    ErrorMessage = "請輸入正確的英文字元!";
                }
                break;


            //6.只有數字,不可以有符號(數值檢查使用)
            case 6:
                if (NumberConfirm(InputString, "1234567890") == InputString.Length)
                {
                    ErrorMessage = "";

                }
                else
                {
                    ErrorMessage = "請輸入正確的數字字元!";
                }
                break;

            //7.中英文字串可以含數字,不可以有特殊符號(文章文字檢查使用)
            case 7:
                if (NumberConfirm(InputString, "@$%^*-=[]{}|:\\\"'<>/") == 0)
                {
                    ErrorMessage = "";
                    //ErrorMessage = "文字是正確的 The text is correct";
                }
                else
                {
                    ErrorMessage = "你輸入了特殊符號 You to enter special symbols not allowed!";
                }

                break;
            //8.中英文字串可以含數字,可以有網址的特殊符號(網址檢查使用)
            case 8:
                if (NumberConfirm(InputString, "@$%^*-[]{}|\\\"'<>") == 0)
                {
                    ErrorMessage = "";
                    //ErrorMessage = "網址是正確的 The text is correct";
                }
                else
                {
                    ErrorMessage = "你輸入了特殊符號 You to enter special symbols not allowed!";
                }

                break;

            //9.中英文字串可以含數字,可以有網址的特殊符號(HTML使用)
            case 9:
                if (NumberConfirm(InputString, "@$%^*[]{}|") == 0)
                {
                    ErrorMessage = "";
                    //ErrorMessage = "HTML是正確的 The text is correct";
                }
                else
                {
                    ErrorMessage = "你輸入了特殊符號 You to enter special symbols not allowed!";
                }

                break;

            //10.只有數字,不可以有符號(數值檢查使用)
            case 10:
                if (NumberConfirm(InputString, "1234567890(-)#轉分機") == InputString.Length)
                {
                    ErrorMessage = "";

                }
                else
                {
                    ErrorMessage = "請輸入正確的電話號碼格式!";
                }
                break;

        }

        //===
	}

    private int NumberConfirm(string InputString, string ConfirmString)
    {

        int NumberConfirmCount = 0;

        for (int I = 1; I <= InputString.Length; I++)
        {

            if (ConfirmString.Contains(InputString.Substring(I - 1, 1)) == true)
            {
                NumberConfirmCount = NumberConfirmCount + 1;
            }
            else
            {
                NumberConfirmCount = NumberConfirmCount + 0;
            }

        }

        if (NumberConfirmCount > 0)
        {
            return NumberConfirmCount;
        }
        else
        {
            return NumberConfirmCount;
        }
        //==
    }

}