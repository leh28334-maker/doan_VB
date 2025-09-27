Imports System.Data.SqlClient

Public Class timthongtinkhachhang
    Dim connectionString As String = "Data Source=Admin\MSSQLSERVER01;Initial Catalog=QuanLyMuaHang;Integrated Security=True"

    Private Sub btnTimKiem_Click(sender As Object, e As EventArgs) Handles btnTimKiem.Click
        Dim hoTen As String = txtHoTen.Text.Trim()
        Dim ngayGiaoDich As Date = dtpNgayGiaoDich.Value.Date

        Using conn As New SqlConnection(connectionString)
            conn.Open()
            Dim sql As String = "SELECT * FROM KhachHang WHERE HoTen LIKE @HoTen AND NgayGiaoDich = @NgayGiaoDich"
            Dim cmd As New SqlCommand(sql, conn)
            cmd.Parameters.AddWithValue("@HoTen", "%" & hoTen & "%")
            cmd.Parameters.AddWithValue("@NgayGiaoDich", ngayGiaoDich)
            Dim da As New SqlDataAdapter(cmd)
            Dim dt As New DataTable()
            da.Fill(dt)
            dgvKetQua.DataSource = dt
        End Using
    End Sub
End Class