<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class timthongtinkhachhang
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        txtHoTen = New TextBox()
        dgvKetQua = New DataGridView()
        dtpNgayGiaoDich = New DateTimePicker()
        btnTimKiem = New Button()
        Label1 = New Label()
        CType(dgvKetQua, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' txtHoTen
        ' 
        txtHoTen.Location = New Point(23, 93)
        txtHoTen.Name = "txtHoTen"
        txtHoTen.Size = New Size(250, 27)
        txtHoTen.TabIndex = 0
        ' 
        ' dgvKetQua
        ' 
        dgvKetQua.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        dgvKetQua.Location = New Point(417, 78)
        dgvKetQua.Name = "dgvKetQua"
        dgvKetQua.RowHeadersWidth = 51
        dgvKetQua.Size = New Size(371, 265)
        dgvKetQua.TabIndex = 1
        ' 
        ' dtpNgayGiaoDich
        ' 
        dtpNgayGiaoDich.Location = New Point(23, 148)
        dtpNgayGiaoDich.Name = "dtpNgayGiaoDich"
        dtpNgayGiaoDich.Size = New Size(250, 27)
        dtpNgayGiaoDich.TabIndex = 2
        ' 
        ' btnTimKiem
        ' 
        btnTimKiem.Location = New Point(23, 332)
        btnTimKiem.Name = "btnTimKiem"
        btnTimKiem.Size = New Size(94, 29)
        btnTimKiem.TabIndex = 3
        btnTimKiem.Text = "Tìm "
        btnTimKiem.UseVisualStyleBackColor = True
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Location = New Point(23, 36)
        Label1.Name = "Label1"
        Label1.Size = New Size(188, 20)
        Label1.TabIndex = 4
        Label1.Text = "Tìm Thông Tin Khách Hàng"
        ' 
        ' Form3
        ' 
        AutoScaleDimensions = New SizeF(8F, 20F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(800, 450)
        Controls.Add(Label1)
        Controls.Add(btnTimKiem)
        Controls.Add(dtpNgayGiaoDich)
        Controls.Add(dgvKetQua)
        Controls.Add(txtHoTen)
        Name = "Form3"
        Text = "Form3"
        CType(dgvKetQua, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents txtHoTen As TextBox
    Friend WithEvents dgvKetQua As DataGridView
    Friend WithEvents dtpNgayGiaoDich As DateTimePicker
    Friend WithEvents btnTimKiem As Button
    Friend WithEvents Label1 As Label
End Class
