Imports System.Data.SqlClient

Public Class hoadon
    Dim connectionString As String = "Data Source=Admin\MSSQLSERVER01;Initial Catalog=QuanLyMuaHang;Integrated Security=True"
    Dim maHoaDon As Integer = 0 ' Mã hóa đơn hiện tại

    Private Sub Form4_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ' Tạo hóa đơn mới khi mở form (giả sử mã khách hàng là 1, bạn có thể lấy từ đăng nhập)
        Dim maKhachHang As Integer = 1
        Dim ngayLap As Date = DateTime.Now
        Using conn As New SqlConnection(connectionString)
            conn.Open()
            Dim cmd As New SqlCommand("INSERT INTO HoaDon (MaKH, NgayLap) OUTPUT INSERTED.MaHD VALUES (@MaKH, @NgayLap)", conn)
            cmd.Parameters.AddWithValue("@MaKH", maKhachHang)
            cmd.Parameters.AddWithValue("@NgayLap", ngayLap)
            maHoaDon = Convert.ToInt32(cmd.ExecuteScalar())
        End Using

        ' Thêm cột cho DataGridView2 nếu chưa có
        If DataGridView2.Columns.Count = 0 Then
            DataGridView2.Columns.Add("TenMatHang", "Tên mặt hàng")
            DataGridView2.Columns.Add("NhomMatHang", "Nhóm mặt hàng")
            DataGridView2.Columns.Add("DonGia", "Đơn giá")
            DataGridView2.Columns.Add("SoLuong", "Số lượng")
        End If
    End Sub

    Private Sub DataGridView1_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles DataGridView1.CellClick
        If e.RowIndex >= 0 Then
            ' Lấy thông tin mặt hàng từ dòng vừa click
            Dim row As DataGridViewRow = DataGridView1.Rows(e.RowIndex)
            Dim tenMatHang As String = row.Cells("TenMatHang").Value.ToString()
            Dim nhomMatHang As String = row.Cells("NhomMatHang").Value.ToString()
            Dim donGia As Decimal = Convert.ToDecimal(row.Cells("DonGia").Value)
            Dim soLuong As Integer = 1 ' Có thể lấy từ TextBox nhập số lượng nếu muốn

            ' Thêm vào DataGridView2
            DataGridView2.Rows.Add(tenMatHang, nhomMatHang, donGia, soLuong)

            ' Lưu vào bảng ChiTietHoaDon (giả sử có các cột TenMatHang, NhomMatHang, DonGia, SoLuong, MaHD)
            Using conn As New SqlConnection(connectionString)
                conn.Open()
                Dim cmd As New SqlCommand("INSERT INTO ChiTietHoaDon (MaHD, TenMatHang, NhomMatHang, DonGia, SoLuong) VALUES (@MaHD, @TenMatHang, @NhomMatHang, @DonGia, @SoLuong)", conn)
                cmd.Parameters.AddWithValue("@MaHD", maHoaDon)
                cmd.Parameters.AddWithValue("@TenMatHang", tenMatHang)
                cmd.Parameters.AddWithValue("@NhomMatHang", nhomMatHang)
                cmd.Parameters.AddWithValue("@DonGia", donGia)
                cmd.Parameters.AddWithValue("@SoLuong", soLuong)
                cmd.ExecuteNonQuery()
            End Using
        End If
    End Sub

    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click
        Using conn As New SqlConnection(connectionString)
            conn.Open()
            Dim da As New SqlDataAdapter("SELECT * FROM MatHang", conn)
            Dim dt As New DataTable
            da.Fill(dt)
            DataGridView3.DataSource = dt
        End Using
    End Sub
End Class