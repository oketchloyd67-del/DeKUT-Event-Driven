<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class frmlogin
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmlogin))
        pnlLogin = New Panel()
        btnExit = New Button()
        btnClear = New Button()
        btnlogin = New Button()
        txtpassword = New TextBox()
        lblpassword = New Label()
        TextBox1 = New TextBox()
        lblusername = New Label()
        kkk = New Label()
        lblsubtitle = New Label()
        pnlLogin.SuspendLayout()
        SuspendLayout()
        ' 
        ' pnlLogin
        ' 
        pnlLogin.BackgroundImage = CType(resources.GetObject("pnlLogin.BackgroundImage"), Image)
        pnlLogin.BackgroundImageLayout = ImageLayout.Center
        pnlLogin.BorderStyle = BorderStyle.FixedSingle
        pnlLogin.Controls.Add(btnExit)
        pnlLogin.Controls.Add(btnClear)
        pnlLogin.Controls.Add(btnlogin)
        pnlLogin.Controls.Add(txtpassword)
        pnlLogin.Controls.Add(lblpassword)
        pnlLogin.Controls.Add(TextBox1)
        pnlLogin.Controls.Add(lblusername)
        pnlLogin.Controls.Add(kkk)
        pnlLogin.Controls.Add(lblsubtitle)
        pnlLogin.Location = New Point(455, 180)
        pnlLogin.Name = "pnlLogin"
        pnlLogin.Size = New Size(420, 502)
        pnlLogin.TabIndex = 0
        ' 
        ' btnExit
        ' 
        btnExit.BackColor = Color.Red
        btnExit.FlatStyle = FlatStyle.Popup
        btnExit.Font = New Font("Showcard Gothic", 9F, FontStyle.Bold Or FontStyle.Italic, GraphicsUnit.Point, CByte(0))
        btnExit.ForeColor = Color.Snow
        btnExit.Location = New Point(244, 390)
        btnExit.Name = "btnExit"
        btnExit.Size = New Size(110, 29)
        btnExit.TabIndex = 8
        btnExit.Text = "EXIT"
        btnExit.UseVisualStyleBackColor = False
        ' 
        ' btnClear
        ' 
        btnClear.BackColor = Color.DarkKhaki
        btnClear.Cursor = Cursors.Hand
        btnClear.FlatStyle = FlatStyle.Popup
        btnClear.Font = New Font("Showcard Gothic", 9F, FontStyle.Bold Or FontStyle.Italic, GraphicsUnit.Point, CByte(0))
        btnClear.ForeColor = Color.GhostWhite
        btnClear.Location = New Point(88, 390)
        btnClear.Name = "btnClear"
        btnClear.Size = New Size(104, 29)
        btnClear.TabIndex = 7
        btnClear.Text = "CLEAR"
        btnClear.UseVisualStyleBackColor = False
        ' 
        ' btnlogin
        ' 
        btnlogin.BackColor = Color.ForestGreen
        btnlogin.FlatStyle = FlatStyle.Popup
        btnlogin.Font = New Font("Showcard Gothic", 10.2F, FontStyle.Bold Or FontStyle.Italic, GraphicsUnit.Point, CByte(0))
        btnlogin.ForeColor = Color.Gold
        btnlogin.Location = New Point(70, 294)
        btnlogin.Name = "btnlogin"
        btnlogin.Size = New Size(297, 41)
        btnlogin.TabIndex = 6
        btnlogin.Text = "SIGN IN"
        btnlogin.UseVisualStyleBackColor = False
        ' 
        ' txtpassword
        ' 
        txtpassword.Font = New Font("Vladimir Script", 10.2F, FontStyle.Bold Or FontStyle.Italic, GraphicsUnit.Point, CByte(0))
        txtpassword.Location = New Point(100, 242)
        txtpassword.Name = "txtpassword"
        txtpassword.Size = New Size(221, 28)
        txtpassword.TabIndex = 5
        ' 
        ' lblpassword
        ' 
        lblpassword.AutoSize = True
        lblpassword.BackColor = Color.Transparent
        lblpassword.Font = New Font("Showcard Gothic", 10.2F, FontStyle.Bold Or FontStyle.Italic, GraphicsUnit.Point, CByte(0))
        lblpassword.ForeColor = Color.Black
        lblpassword.Location = New Point(153, 218)
        lblpassword.Name = "lblpassword"
        lblpassword.Size = New Size(112, 21)
        lblpassword.TabIndex = 4
        lblpassword.Text = "Password"
        ' 
        ' TextBox1
        ' 
        TextBox1.Font = New Font("Vladimir Script", 9F, FontStyle.Bold Or FontStyle.Italic, GraphicsUnit.Point, CByte(0))
        TextBox1.Location = New Point(100, 176)
        TextBox1.Name = "TextBox1"
        TextBox1.Size = New Size(221, 26)
        TextBox1.TabIndex = 3
        ' 
        ' lblusername
        ' 
        lblusername.AutoSize = True
        lblusername.BackColor = Color.Transparent
        lblusername.Font = New Font("Showcard Gothic", 9F, FontStyle.Bold Or FontStyle.Italic, GraphicsUnit.Point, CByte(0))
        lblusername.ForeColor = Color.Black
        lblusername.Location = New Point(153, 143)
        lblusername.Name = "lblusername"
        lblusername.Size = New Size(95, 18)
        lblusername.TabIndex = 2
        lblusername.Text = "Username"
        ' 
        ' kkk
        ' 
        kkk.AutoSize = True
        kkk.BackColor = Color.Transparent
        kkk.Font = New Font("Segoe UI Emoji", 10.8F, FontStyle.Bold Or FontStyle.Italic, GraphicsUnit.Point, CByte(0))
        kkk.Location = New Point(111, 86)
        kkk.Name = "kkk"
        kkk.Size = New Size(178, 24)
        kkk.TabIndex = 1
        kkk.Text = "Sign in to continue"
        ' 
        ' lblsubtitle
        ' 
        lblsubtitle.AutoSize = True
        lblsubtitle.BackColor = Color.Transparent
        lblsubtitle.Font = New Font("Modern No. 20", 13.7999992F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lblsubtitle.Location = New Point(88, 27)
        lblsubtitle.Name = "lblsubtitle"
        lblsubtitle.Size = New Size(210, 25)
        lblsubtitle.TabIndex = 0
        lblsubtitle.Text = "WELCOME BACK"
        lblsubtitle.TextAlign = ContentAlignment.TopCenter
        ' 
        ' frmlogin
        ' 
        AutoScaleDimensions = New SizeF(8F, 20F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.Black
        BackgroundImage = CType(resources.GetObject("$this.BackgroundImage"), Image)
        BackgroundImageLayout = ImageLayout.Stretch
        ClientSize = New Size(1404, 730)
        Controls.Add(pnlLogin)
        ForeColor = Color.White
        FormBorderStyle = FormBorderStyle.FixedSingle
        MinimizeBox = False
        Name = "frmlogin"
        StartPosition = FormStartPosition.CenterScreen
        Text = "Event Ticketing System"
        pnlLogin.ResumeLayout(False)
        pnlLogin.PerformLayout()
        ResumeLayout(False)
    End Sub

    Friend WithEvents pnlLogin As Panel
    Friend WithEvents lblsubtitle As Label
    Friend WithEvents kkk As Label
    Friend WithEvents lblusername As Label
    Friend WithEvents TextBox1 As TextBox
    Friend WithEvents lblpassword As Label
    Friend WithEvents txtpassword As TextBox
    Friend WithEvents btnlogin As Button
    Friend WithEvents btnClear As Button
    Friend WithEvents btnExit As Button

End Class
