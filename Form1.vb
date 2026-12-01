Public Class frmlogin

    Private lblResult As Label

    Private Sub frmlogin_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        lblResult = New Label()
        lblResult.AutoSize = False
        lblResult.Location = New Point(60, 328)
        lblResult.Size = New Size(300, 52)
        lblResult.ForeColor = Color.White
        lblResult.Font = New Font("Segoe UI", 9.0F, FontStyle.Regular)
        pnlLogin.Controls.Add(lblResult)

        txtpassword.PasswordChar = "*"c

        DataStore.Initialize()
        lblResult.Text = "Try organizer / admin123 or scanner / scan123"
    End Sub

    Private Sub btnlogin_Click(sender As Object, e As EventArgs) Handles btnlogin.Click
        Dim user As String = TextBox1.Text.Trim()
        Dim pass As String = txtpassword.Text

        If user = "" Then
            lblResult.Text = "ERROR - enter your username."
            TextBox1.Focus()
            Return
        End If

        If pass = "" Then
            lblResult.Text = "ERROR - enter your password."
            txtpassword.Focus()
            Return
        End If

        Dim row As Data.DataRow = DataStore.Login(user, pass)

        If row Is Nothing Then
            lblResult.Text = "ERROR - invalid username or password."
            txtpassword.Clear()
            txtpassword.Focus()
            Return
        End If

        frmDashboard.CurrentUserName = row("full_name").ToString()
        frmDashboard.CurrentUserRole = row("role").ToString()

        Dim dashboard As New frmDashboard()
        dashboard.Show()
        Me.Hide()
    End Sub

    Private Sub btnClear_Click(sender As Object, e As EventArgs) Handles btnClear.Click
        TextBox1.Clear()
        txtpassword.Clear()
        lblResult.Text = ""
        TextBox1.Focus()
    End Sub

    Private Sub btnExit_Click(sender As Object, e As EventArgs) Handles btnExit.Click
        Application.Exit()
    End Sub

    Private Sub pnlLogin_Paint(sender As Object, e As PaintEventArgs) Handles pnlLogin.Paint
    End Sub

End Class
