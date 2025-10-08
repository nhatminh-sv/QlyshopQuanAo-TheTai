
Imports System.Data.SqlClient

Public Class FormRegister
    Public connectionString As String = ("Server=ADMIN\SQLEXPRESS;Database=QuanLyQuanAo;Integrated Security=True;")

    Private Sub btnRegister_Click(sender As Object, e As EventArgs) Handles btnRegister.Click
            Using conn As New SqlConnection(connectionString)
                conn.Open()

                ' Kiểm tra trùng username
                Dim checkCmd As New SqlCommand("SELECT * FROM Users WHERE Username=@u", conn)
                checkCmd.Parameters.AddWithValue("@u", txtUsername.Text)
                Dim reader = checkCmd.ExecuteReader()
                If reader.HasRows Then
                    MessageBox.Show("Tên đăng nhập đã tồn tại")
                    reader.Close()
                    Exit Sub
                End If
                reader.Close()

                ' Thêm mới
                Dim cmd As New SqlCommand("INSERT INTO Users (Username, Password) VALUES (@u,@p)", conn)
                cmd.Parameters.AddWithValue("@u", txtUsername.Text)
                cmd.Parameters.AddWithValue("@p", txtPassword.Text)
                cmd.ExecuteNonQuery()

                MessageBox.Show("Đăng ký thành công!")
                MainForm.connectionString = connectionString
                MainForm.Show()
                Me.Hide()
            End Using
        End Sub

    Private Sub FormRegister_Load(sender As Object, e As EventArgs) Handles MyBase.Load

    End Sub
End Class

