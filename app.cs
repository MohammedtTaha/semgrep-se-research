using System;
using System.Data.SqlClient;
using System.Security.Cryptography;
using System.Text;

public class App
{
    // إصلاح 1: قراءة المفتاح السري من متغيرات البيئة
    private readonly string _apiSecret = Environment.GetEnvironmentVariable("API_SECRET") ?? "";

    // إصلاح 2: استخدام خوارزمية تشفير آمنة (SHA-256)
    public byte[] HashPassword(string password)
    {
        using (var sha256 = SHA256.Create())
        {
            return sha256.ComputeHash(Encoding.UTF8.GetBytes(password));
        }
    }

    // إصلاح 3: استخدام الاستعلامات المعلمة الآمنة لمنع SQL Injection
    public void GetUser(string username, SqlConnection conn)
    {
        string query = "SELECT * FROM Users WHERE Username = @username";
        using (SqlCommand cmd = new SqlCommand(query, conn))
        {
            cmd.Parameters.AddWithValue("@username", username);
            cmd.ExecuteReader();
        }
    }
}
