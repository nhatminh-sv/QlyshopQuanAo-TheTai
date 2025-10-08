
Imports System.Data.SqlClient

Public Class MainForm
    Public connectionString As String = ("Server=ADMIN\SQLEXPRESS;Database=QuanLyQuanAo;Integrated Security=True;")

    Private Sub MainForm_Load(sender As Object, e As EventArgs) Handles MyBase.Load
            LoadLoaiQuanAo()
            LoadData()
        End Sub

        Private Sub LoadLoaiQuanAo()
            cboLoai.Items.Clear()
            Using conn As New SqlConnection(connectionString)
                conn.Open()
                Dim cmd As New SqlCommand("SELECT CategoryName FROM Categories", conn)
                Dim reader = cmd.ExecuteReader()
                While reader.Read()
                    cboLoai.Items.Add(reader("CategoryName").ToString())
                End While
            End Using
        End Sub

        Private Sub LoadData()
            Using conn As New SqlConnection(connectionString)
                conn.Open()
                Dim query As String = "SELECT c.ID, c.TenQuanAo, cat.CategoryName AS LoaiQuanAo, c.Gia
                                   FROM Clothes c
                                   JOIN Categories cat ON c.CategoryID = cat.CategoryID"
                Dim da As New SqlDataAdapter(query, conn)
                Dim dt As New DataTable()
                da.Fill(dt)
                dgvClothes.DataSource = dt
            End Using
        End Sub

        Private Function GetCategoryID(categoryName As String) As Integer
            Using conn As New SqlConnection(connectionString)
                conn.Open()
                Dim cmd As New SqlCommand("SELECT CategoryID FROM Categories WHERE CategoryName=@name", conn)
                cmd.Parameters.AddWithValue("@name", categoryName)
                Return Convert.ToInt32(cmd.ExecuteScalar())
            End Using
        End Function

        Private Sub btnAdd_Click(sender As Object, e As EventArgs) Handles btnAdd.Click
            Using conn As New SqlConnection(connectionString)
                conn.Open()
                Dim cmd As New SqlCommand("INSERT INTO Clothes (TenQuanAo, CategoryID, Gia) VALUES (@ten,@cat,@gia)", conn)
                cmd.Parameters.AddWithValue("@ten", txtTen.Text)
                cmd.Parameters.AddWithValue("@cat", GetCategoryID(cboLoai.Text))
                cmd.Parameters.AddWithValue("@gia", Decimal.Parse(txtGia.Text))
                cmd.ExecuteNonQuery()
            End Using
            LoadData()
        End Sub

        Private Sub btnEdit_Click(sender As Object, e As EventArgs) Handles btnEdit.Click
            If dgvClothes.CurrentRow Is Nothing Then Exit Sub
            Dim id As Integer = dgvClothes.CurrentRow.Cells("ID").Value
            Using conn As New SqlConnection(connectionString)
                conn.Open()
                Dim cmd As New SqlCommand("UPDATE Clothes SET TenQuanAo=@ten, CategoryID=@cat, Gia=@gia WHERE ID=@id", conn)
                cmd.Parameters.AddWithValue("@ten", txtTen.Text)
                cmd.Parameters.AddWithValue("@cat", GetCategoryID(cboLoai.Text))
                cmd.Parameters.AddWithValue("@gia", Decimal.Parse(txtGia.Text))
                cmd.Parameters.AddWithValue("@id", id)
                cmd.ExecuteNonQuery()
            End Using
            LoadData()
        End Sub

        Private Sub btnDelete_Click(sender As Object, e As EventArgs) Handles btnDelete.Click
            If dgvClothes.CurrentRow Is Nothing Then Exit Sub
            Dim id As Integer = dgvClothes.CurrentRow.Cells("ID").Value
            Using conn As New SqlConnection(connectionString)
                conn.Open()
                Dim cmd As New SqlCommand("DELETE FROM Clothes WHERE ID=@id", conn)
                cmd.Parameters.AddWithValue("@id", id)
                cmd.ExecuteNonQuery()
            End Using
            LoadData()
        End Sub

    Private Sub btnRefresh_Click(sender As Object, e As EventArgs) Handles btnRefresh.Click
        txtTen.Clear()
        txtGia.Clear()
        cboLoai.SelectedIndex = -1
        LoadData()
    End Sub


End Class