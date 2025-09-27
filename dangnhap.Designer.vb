<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class dangnhap
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(disposing As Boolean)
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
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        btn1 = New Button()
        txt1 = New TextBox()
        lb1 = New Label()
        lb2 = New Label()
        txt2 = New TextBox()
        btn2 = New Button()
        Label3 = New Label()
        btn3 = New Button()
        SuspendLayout()
        ' 
        ' btn1
        ' 
        btn1.Location = New Point(144, 341)
        btn1.Name = "btn1"
        btn1.Size = New Size(94, 29)
        btn1.TabIndex = 0
        btn1.Text = "Xóa "
        btn1.UseVisualStyleBackColor = True
        ' 
        ' txt1
        ' 
        txt1.Location = New Point(201, 118)
        txt1.Name = "txt1"
        txt1.Size = New Size(235, 27)
        txt1.TabIndex = 1
        ' 
        ' lb1
        ' 
        lb1.AutoSize = True
        lb1.Location = New Point(96, 125)
        lb1.Name = "lb1"
        lb1.Size = New Size(85, 20)
        lb1.TabIndex = 2
        lb1.Text = "Đăng Nhập"
        ' 
        ' lb2
        ' 
        lb2.AutoSize = True
        lb2.Location = New Point(109, 220)
        lb2.Name = "lb2"
        lb2.Size = New Size(72, 20)
        lb2.TabIndex = 3
        lb2.Text = "Mật Khẩu"
        ' 
        ' txt2
        ' 
        txt2.Location = New Point(201, 213)
        txt2.Name = "txt2"
        txt2.Size = New Size(235, 27)
        txt2.TabIndex = 4
        ' 
        ' btn2
        ' 
        btn2.Location = New Point(385, 341)
        btn2.Name = "btn2"
        btn2.Size = New Size(94, 29)
        btn2.TabIndex = 5
        btn2.Text = "Đăng Nhập"
        btn2.UseVisualStyleBackColor = True
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Font = New Font("Segoe UI Emoji", 24F, FontStyle.Bold Or FontStyle.Italic, GraphicsUnit.Point, CByte(0))
        Label3.Location = New Point(39, 23)
        Label3.Name = "Label3"
        Label3.Size = New Size(724, 53)
        Label3.TabIndex = 6
        Label3.Text = "Đăng Nhập Tài Khoản Trước Khi Vào"
        ' 
        ' btn3
        ' 
        btn3.Location = New Point(694, 409)
        btn3.Name = "btn3"
        btn3.Size = New Size(94, 29)
        btn3.TabIndex = 7
        btn3.Text = "Thoát"
        btn3.UseVisualStyleBackColor = True
        ' 
        ' Form1
        ' 
        AutoScaleDimensions = New SizeF(8F, 20F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(801, 448)
        Controls.Add(btn3)
        Controls.Add(Label3)
        Controls.Add(btn2)
        Controls.Add(txt2)
        Controls.Add(lb2)
        Controls.Add(lb1)
        Controls.Add(txt1)
        Controls.Add(btn1)
        Name = "Form1"
        Text = "Form1"
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents btn1 As Button
    Friend WithEvents txt1 As TextBox
    Friend WithEvents lb1 As Label
    Friend WithEvents lb2 As Label
    Friend WithEvents txt2 As TextBox
    Friend WithEvents btn2 As Button
    Friend WithEvents Label3 As Label
    Friend WithEvents btn3 As Button

End Class
