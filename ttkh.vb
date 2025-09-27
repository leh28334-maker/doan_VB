Imports System.Data.SqlClient

Public Class ttkh
    Dim connectionString As String = "Data Source=Admin\MSSQLSERVER01;Initial Catalog=QuanLyMuaHang;Integrated Security=True"

    Private Sub form2_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        LoadData()
    End Sub

    Private Sub btn1_Click(sender As Object, e As EventArgs) Handles btn1.Click
        ' Lấy dữ liệu từ các TextBox
        Dim hoTen As String = txt1.Text.Trim()
        Dim soDienThoai As String = txt2.Text.Trim()
        Dim diaChi As String = txt3.Text.Trim()
        Dim ngayGiaoDich As Date = DateTimePicker1.Value
        Dim ghiChu As String = txt5.Text.Trim()

        If hoTen = "" Then
            MessageBox.Show("Vui lòng nhập họ tên.")
            Return
        End If

        ' Lưu vào SQL Server
        Using conn As New SqlConnection(connectionString)
            conn.Open()
            Dim cmd As New SqlCommand("INSERT INTO KhachHang (HoTen, SoDienThoai, DiaChi, NgayGiaoDich, GhiChu) VALUES (@HoTen, @SoDienThoai, @DiaChi, @NgayGiaoDich, @GhiChu)", conn)
            cmd.Parameters.AddWithValue("@HoTen", hoTen)
            cmd.Parameters.AddWithValue("@SoDienThoai", soDienThoai)
            cmd.Parameters.AddWithValue("@DiaChi", diaChi)
            cmd.Parameters.AddWithValue("@NgayGiaoDich", ngayGiaoDich)
            cmd.Parameters.AddWithValue("@GhiChu", ghiChu)
            cmd.ExecuteNonQuery()
        End Using

        ' Hiển thị lên DataGridView
        LoadData()

        ' Xóa thông tin trên các TextBox
        txt1.Text = ""
        txt2.Text = ""
        txt3.Text = ""
        txt5.Text = ""
        DateTimePicker1.Value = DateTime.Now
    End Sub

    Private Sub LoadData()
        ' Hiển thị dữ liệu lên DataGridView
        Using conn As New SqlConnection(connectionString)
            conn.Open()
            Dim da As New SqlDataAdapter("SELECT * FROM KhachHang", conn)
            Dim dt As New DataTable()
            da.Fill(dt)
            DataGridView1.DataSource = dt
        End Using
    End Sub

    Private Sub Btn2_Click(sender As Object, e As EventArgs) Handles Btn2.Click
        ' Xóa hết thông tin trên các TextBox và DateTimePicker
        txt1.Text = ""
        txt2.Text = ""
        txt3.Text = ""
        txt5.Text = ""
        DateTimePicker1.Value = Date.Now
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        hoadon.Show()
        Me.Hide()
    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        timthongtinkhachhang.Show()
        Me.Hide()
    End Sub
End Class