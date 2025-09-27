<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class ttkh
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
        btn1 = New Button()
        lb1 = New Label()
        txt2 = New TextBox()
        DataGridView1 = New DataGridView()
        DateTimePicker1 = New DateTimePicker()
        txt1 = New TextBox()
        txt5 = New TextBox()
        txt3 = New TextBox()
        Btn2 = New Button()
        lb2 = New Label()
        lb3 = New Label()
        lb4 = New Label()
        lb5 = New Label()
        Label6 = New Label()
        Button1 = New Button()
        Button2 = New Button()
        CType(DataGridView1, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' btn1
        ' 
        btn1.Location = New Point(139, 374)
        btn1.Name = "btn1"
        btn1.Size = New Size(94, 29)
        btn1.TabIndex = 0
        btn1.Text = "Lưu"
        btn1.UseVisualStyleBackColor = True
        ' 
        ' lb1
        ' 
        lb1.AutoSize = True
        lb1.Location = New Point(12, 87)
        lb1.Name = "lb1"
        lb1.Size = New Size(76, 20)
        lb1.TabIndex = 1
        lb1.Text = "Họ Và Tên"
        ' 
        ' txt2
        ' 
        txt2.Location = New Point(139, 124)
        txt2.Name = "txt2"
        txt2.Size = New Size(250, 27)
        txt2.TabIndex = 2
        ' 
        ' DataGridView1
        ' 
        DataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        DataGridView1.Location = New Point(463, 80)
        DataGridView1.Name = "DataGridView1"
        DataGridView1.RowHeadersWidth = 51
        DataGridView1.Size = New Size(816, 323)
        DataGridView1.TabIndex = 3
        ' 
        ' DateTimePicker1
        ' 
        DateTimePicker1.Location = New Point(139, 214)
        DateTimePicker1.Name = "DateTimePicker1"
        DateTimePicker1.Size = New Size(250, 27)
        DateTimePicker1.TabIndex = 4
        ' 
        ' txt1
        ' 
        txt1.Location = New Point(139, 80)
        txt1.Name = "txt1"
        txt1.Size = New Size(250, 27)
        txt1.TabIndex = 5
        ' 
        ' txt5
        ' 
        txt5.Location = New Point(139, 268)
        txt5.Name = "txt5"
        txt5.Size = New Size(250, 27)
        txt5.TabIndex = 8
        ' 
        ' txt3
        ' 
        txt3.Location = New Point(139, 169)
        txt3.Name = "txt3"
        txt3.Size = New Size(250, 27)
        txt3.TabIndex = 9
        ' 
        ' Btn2
        ' 
        Btn2.Location = New Point(295, 374)
        Btn2.Name = "Btn2"
        Btn2.Size = New Size(94, 29)
        Btn2.TabIndex = 10
        Btn2.Text = "Xóa"
        Btn2.UseVisualStyleBackColor = True
        ' 
        ' lb2
        ' 
        lb2.AutoSize = True
        lb2.Location = New Point(12, 131)
        lb2.Name = "lb2"
        lb2.Size = New Size(102, 20)
        lb2.TabIndex = 11
        lb2.Text = "Số Điện Thoại"
        ' 
        ' lb3
        ' 
        lb3.AutoSize = True
        lb3.Location = New Point(12, 176)
        lb3.Name = "lb3"
        lb3.Size = New Size(55, 20)
        lb3.TabIndex = 12
        lb3.Text = "Địa chỉ"
        ' 
        ' lb4
        ' 
        lb4.AutoSize = True
        lb4.Location = New Point(12, 219)
        lb4.Name = "lb4"
        lb4.Size = New Size(113, 20)
        lb4.TabIndex = 13
        lb4.Text = "Ngày Giao Dịch"
        ' 
        ' lb5
        ' 
        lb5.AutoSize = True
        lb5.Location = New Point(12, 271)
        lb5.Name = "lb5"
        lb5.Size = New Size(58, 20)
        lb5.TabIndex = 14
        lb5.Text = "Ghi chú"
        ' 
        ' Label6
        ' 
        Label6.AutoSize = True
        Label6.Location = New Point(12, 319)
        Label6.Name = "Label6"
        Label6.Size = New Size(0, 20)
        Label6.TabIndex = 15
        ' 
        ' Button1
        ' 
        Button1.Location = New Point(1206, 454)
        Button1.Name = "Button1"
        Button1.Size = New Size(94, 29)
        Button1.TabIndex = 16
        Button1.Text = "Trung Tâm"
        Button1.UseVisualStyleBackColor = True
        ' 
        ' Button2
        ' 
        Button2.Location = New Point(1106, 454)
        Button2.Name = "Button2"
        Button2.Size = New Size(94, 29)
        Button2.TabIndex = 17
        Button2.Text = "Tìm Thông Tin"
        Button2.UseVisualStyleBackColor = True
        ' 
        ' ttkh
        ' 
        AutoScaleDimensions = New SizeF(8F, 20F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(1302, 486)
        Controls.Add(Button2)
        Controls.Add(Button1)
        Controls.Add(Label6)
        Controls.Add(lb5)
        Controls.Add(lb4)
        Controls.Add(lb3)
        Controls.Add(lb2)
        Controls.Add(Btn2)
        Controls.Add(txt3)
        Controls.Add(txt5)
        Controls.Add(txt1)
        Controls.Add(DateTimePicker1)
        Controls.Add(DataGridView1)
        Controls.Add(txt2)
        Controls.Add(lb1)
        Controls.Add(btn1)
        Name = "ttkh"
        Text = "form2"
        CType(DataGridView1, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents btn1 As Button
    Friend WithEvents lb1 As Label
    Friend WithEvents txt2 As TextBox
    Friend WithEvents DataGridView1 As DataGridView
    Friend WithEvents DateTimePicker1 As DateTimePicker
    Friend WithEvents txt1 As TextBox
    Friend WithEvents txt5 As TextBox
    Friend WithEvents txt3 As TextBox
    Friend WithEvents Btn2 As Button
    Friend WithEvents lb2 As Label
    Friend WithEvents lb3 As Label
    Friend WithEvents lb4 As Label
    Friend WithEvents lb5 As Label
    Friend WithEvents Label6 As Label
    Friend WithEvents Button1 As Button
    Friend WithEvents Button2 As Button
End Class
