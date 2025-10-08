
Imports System.Data.SqlClient

Public Class FormLogin
    Public connectionString As String = ("Server=ADMIN\SQLEXPRESS;Database=QuanLyQuanAo;Integrated Security=True;")

    Private Sub btnLogin_Click(sender As Object, e As EventArgs) Handles btnLogin.Click
            Using conn As New SqlConnection(connectionString)
                conn.Open()
                Dim cmd As New SqlCommand("SELECT * FROM Users WHERE Username=@u AND Password=@p", conn)
                cmd.Parameters.AddWithValue("@u", txtUsername.Text)
                cmd.Parameters.AddWithValue("@p", txtPassword.Text)
                Dim reader = cmd.ExecuteReader()
                If reader.HasRows Then
                    MainForm.connectionString = connectionString ' Truyền chuỗi kết nối sang MainForm
                    MainForm.Show()
                    Me.Hide()
                Else
                    MessageBox.Show("Sai tên đăng nhập hoặc mật khẩu", "Thông báo")
                End If
            End Using
        End Sub

        Private Sub btnRegister_Click(sender As Object, e As EventArgs) Handles btnRegister.Click
            FormRegister.connectionString = connectionString
            FormRegister.Show()
            Me.Hide()
        End Sub

    Private Sub FormLogin_Load(sender As Object, e As EventArgs) Handles MyBase.Load

    End Sub
End Class
