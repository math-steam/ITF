using System;
using System.Collections.Generic;
using System.Web;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;
using System.Net;
using System.Net.Mail;

/// <summary>
/// MailSendClass 的摘要描述
/// </summary>
public class MailSendClass
{
    public string MailSend(string FromMail, string FromName, string SubjectTxt, string ToMail, string HostTxt, string BodyTxt, bool Htmlvalue)
    {
        //
        // TODO: 在此加入建構函式的程式碼
        //

        MailMessage msg = new MailMessage();
        msg.To.Add(ToMail); //收件人
        //msg.CC.Add(""); //副本給其他人
        msg.From = new MailAddress(FromMail, FromName, System.Text.Encoding.UTF8);

        msg.Subject = SubjectTxt; //郵件標題
        msg.SubjectEncoding = System.Text.Encoding.UTF8;

        msg.Body = BodyTxt;
        msg.BodyEncoding = System.Text.Encoding.UTF8;

        msg.IsBodyHtml = Htmlvalue; //是否是html郵件

        MailPriority Priority1 = new MailPriority(); //郵件優先順序
        Priority1 = MailPriority.Normal;
        msg.Priority = Priority1; //郵件優先順序

        SmtpClient client = new SmtpClient();
        client.Host = HostTxt; //local寄出郵件設定

        object userState = msg;
        string errorTxt = "";
        try
        {
            client.Send(msg);
            errorTxt = "發送成功";
        }
        catch (SmtpException ex)
        {
            errorTxt = "發送錯誤：" + ex.ToString();
        }
        return errorTxt;
    }
    //===
}