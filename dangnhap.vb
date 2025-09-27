Public Class dangnhap
    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ' Ẩn ký tự nhập mật khẩu bằng dấu *
        txt2.PasswordChar = "*"
    End Sub

    Private Sub TextBox2_TextChanged(sender As Object, e As EventArgs) Handles txt2.TextChanged

    End Sub

    Private Sub TextBox1_TextChanged(sender As Object, e As EventArgs) Handles txt1.TextChanged

    End Sub

    Private Sub txt2_KeyDown(sender As Object, e As KeyEventArgs) Handles txt2.KeyDown
        ' Đăng nhập khi nhấn Enter
        If e.KeyCode = Keys.Enter Then
            DangNhap()
        End If
    End Sub

    Private Sub btn1_Click(sender As Object, e As EventArgs) Handles btn1.Click
        ' Xóa hết nội dung các ô nhập liệu
        txt1.Text = ""
        txt2.Text = ""
    End Sub

    Private Sub btn2_Click(sender As Object, e As EventArgs) Handles btn2.Click
        DangNhap()
    End Sub

    Private Sub DangNhap()
        ' Kiểm tra tài khoản và mật khẩu
        If txt1.Text = "admin" And txt2.Text = "123456" Then
            Dim f2 As New ttkh()
            f2.Show()
            Me.Hide()
        Else
            MessageBox.Show("Sai tài khoản hoặc mật khẩu!", "Đăng nhập thất bại", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End If
    End Sub

    Private Sub btnThoat_Click(sender As Object, e As EventArgs) Handles btn3.Click
        Application.Exit()
    End Sub

End Class
