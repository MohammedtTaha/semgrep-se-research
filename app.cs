using System;
using System.Data.SqlClient;
using System.Security.Cryptography;
using System.Text;

public class App
{
    // ثغرة 1: تخزين مفتاح سري بشكل ثابت داخل الكود (Hardcoded Secret)
    private const string ApiSecret = "sk_live_51N9x8y7z6a5b4c3d2e1f";

    // ثغرة 2: استخدام خوارزمية تشفير ضعيفة (MD5)
    public byte[] HashPassword(string password)
    {
        using (var md5 = MD5.Create())
        {
            return md5.ComputeHash(Encoding.UTF8.GetBytes(password));
        }
    }

    // ثغرة 3: قابلية حقن قواعد البيانات (SQL Injection)
    public void GetUser(string username, SqlConnection conn)
    {
        string query = "SELECT * FROM Users WHERE Username = '" + username + "'";
        SqlCommand cmd = new SqlCommand(query, conn);
        cmd.ExecuteReader();
    }
}
