<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmDashboard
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmDashboard))
        pnlSidebar = New Panel()
        lblAppName = New Label()
        btnDashboard = New Button()
        btnevents = New Button()
        btnCustomers = New Button()
        btnBookings = New Button()
        btnPayment = New Button()
        btnVerify = New Button()
        btnReports = New Button()
        btnSettings = New Button()
        Button5 = New Button()
        pnlSidebar.SuspendLayout()
        SuspendLayout()
        ' 
        ' pnlSidebar
        ' 
        pnlSidebar.BackColor = Color.Transparent
        pnlSidebar.Controls.Add(Button5)
        pnlSidebar.Controls.Add(btnBookings)
        pnlSidebar.Controls.Add(btnSettings)
        pnlSidebar.Controls.Add(btnCustomers)
        pnlSidebar.Controls.Add(btnReports)
        pnlSidebar.Controls.Add(btnevents)
        pnlSidebar.Controls.Add(btnVerify)
        pnlSidebar.Controls.Add(btnDashboard)
        pnlSidebar.Controls.Add(btnPayment)
        pnlSidebar.Controls.Add(lblAppName)
        pnlSidebar.Location = New Point(0, 78)
        pnlSidebar.Name = "pnlSidebar"
        pnlSidebar.Size = New Size(205, 448)
        pnlSidebar.TabIndex = 0
        ' 
        ' lblAppName
        ' 
        lblAppName.AutoSize = True
        lblAppName.BackColor = Color.Black
        lblAppName.Font = New Font("Stencil", 12F, FontStyle.Bold Or FontStyle.Italic Or FontStyle.Underline, GraphicsUnit.Point, CByte(0))
        lblAppName.ForeColor = Color.Gold
        lblAppName.Location = New Point(0, 15)
        lblAppName.Name = "lblAppName"
        lblAppName.Size = New Size(195, 24)
        lblAppName.TabIndex = 1
        lblAppName.Text = "EVENT TICKETING"
        ' 
        ' btnDashboard
        ' 
        btnDashboard.BackColor = Color.Black
        btnDashboard.FlatStyle = FlatStyle.Popup
        btnDashboard.Font = New Font("Modern No. 20", 9F, FontStyle.Bold Or FontStyle.Italic, GraphicsUnit.Point, CByte(0))
        btnDashboard.ForeColor = Color.Transparent
        btnDashboard.Location = New Point(0, 57)
        btnDashboard.Name = "btnDashboard"
        btnDashboard.Size = New Size(167, 33)
        btnDashboard.TabIndex = 1
        btnDashboard.Text = "DASHBOARD"
        btnDashboard.TextAlign = ContentAlignment.MiddleLeft
        btnDashboard.UseVisualStyleBackColor = False
        ' 
        ' btnevents
        ' 
        btnevents.BackColor = Color.Black
        btnevents.FlatStyle = FlatStyle.Popup
        btnevents.Font = New Font("Modern No. 20", 9F, FontStyle.Bold Or FontStyle.Italic, GraphicsUnit.Point, CByte(0))
        btnevents.ForeColor = Color.White
        btnevents.Location = New Point(3, 107)
        btnevents.Name = "btnevents"
        btnevents.Size = New Size(164, 29)
        btnevents.TabIndex = 1
        btnevents.Text = "MANAGE EVENTS"
        btnevents.UseVisualStyleBackColor = False
        ' 
        ' btnCustomers
        ' 
        btnCustomers.BackColor = Color.Black
        btnCustomers.FlatStyle = FlatStyle.Popup
        btnCustomers.Font = New Font("Modern No. 20", 9F, FontStyle.Bold Or FontStyle.Italic, GraphicsUnit.Point, CByte(0))
        btnCustomers.ForeColor = Color.Snow
        btnCustomers.Location = New Point(3, 155)
        btnCustomers.Name = "btnCustomers"
        btnCustomers.Size = New Size(164, 29)
        btnCustomers.TabIndex = 1
        btnCustomers.Text = "CUSTOMERS"
        btnCustomers.TextAlign = ContentAlignment.MiddleLeft
        btnCustomers.UseVisualStyleBackColor = False
        ' 
        ' btnBookings
        ' 
        btnBookings.BackColor = Color.Black
        btnBookings.FlatStyle = FlatStyle.Popup
        btnBookings.Font = New Font("Modern No. 20", 9F, FontStyle.Bold Or FontStyle.Italic, GraphicsUnit.Point, CByte(0))
        btnBookings.ForeColor = SystemColors.ControlLightLight
        btnBookings.Location = New Point(3, 202)
        btnBookings.Name = "btnBookings"
        btnBookings.Size = New Size(164, 29)
        btnBookings.TabIndex = 1
        btnBookings.Text = "TICKET BOOKINGS"
        btnBookings.TextAlign = ContentAlignment.MiddleLeft
        btnBookings.UseVisualStyleBackColor = False
        ' 
        ' btnPayment
        ' 
        btnPayment.BackColor = Color.Black
        btnPayment.FlatStyle = FlatStyle.Popup
        btnPayment.Font = New Font("Modern No. 20", 9F, FontStyle.Bold Or FontStyle.Italic, GraphicsUnit.Point, CByte(0))
        btnPayment.ForeColor = SystemColors.ControlLightLight
        btnPayment.Location = New Point(3, 249)
        btnPayment.Name = "btnPayment"
        btnPayment.Size = New Size(167, 29)
        btnPayment.TabIndex = 1
        btnPayment.Text = "PAYMENTS"
        btnPayment.TextAlign = ContentAlignment.MiddleLeft
        btnPayment.UseVisualStyleBackColor = False
        ' 
        ' btnVerify
        ' 
        btnVerify.BackColor = Color.Black
        btnVerify.FlatStyle = FlatStyle.Popup
        btnVerify.Font = New Font("Modern No. 20", 9F, FontStyle.Bold Or FontStyle.Italic, GraphicsUnit.Point, CByte(0))
        btnVerify.ForeColor = SystemColors.ControlLightLight
        btnVerify.Location = New Point(3, 301)
        btnVerify.Name = "btnVerify"
        btnVerify.Size = New Size(167, 29)
        btnVerify.TabIndex = 2
        btnVerify.Text = "VERIFY TICKETS"
        btnVerify.TextAlign = ContentAlignment.MiddleLeft
        btnVerify.UseVisualStyleBackColor = False
        ' 
        ' btnReports
        ' 
        btnReports.BackColor = Color.Black
        btnReports.FlatStyle = FlatStyle.Popup
        btnReports.Font = New Font("Modern No. 20", 9F, FontStyle.Bold Or FontStyle.Italic, GraphicsUnit.Point, CByte(0))
        btnReports.ForeColor = SystemColors.ControlLightLight
        btnReports.Location = New Point(3, 352)
        btnReports.Name = "btnReports"
        btnReports.Size = New Size(167, 29)
        btnReports.TabIndex = 3
        btnReports.Text = "REPORTS"
        btnReports.TextAlign = ContentAlignment.MiddleLeft
        btnReports.UseVisualStyleBackColor = False
        ' 
        ' btnSettings
        ' 
        btnSettings.BackColor = Color.Black
        btnSettings.FlatStyle = FlatStyle.Popup
        btnSettings.Font = New Font("Modern No. 20", 9F, FontStyle.Bold Or FontStyle.Italic, GraphicsUnit.Point, CByte(0))
        btnSettings.ForeColor = SystemColors.ControlLightLight
        btnSettings.Location = New Point(0, 406)
        btnSettings.Name = "btnSettings"
        btnSettings.Size = New Size(170, 29)
        btnSettings.TabIndex = 4
        btnSettings.Text = "SETTINGS"
        btnSettings.TextAlign = ContentAlignment.MiddleLeft
        btnSettings.UseVisualStyleBackColor = False
        ' 
        ' Button5
        ' 
        Button5.BackColor = Color.Black
        Button5.FlatStyle = FlatStyle.Popup
        Button5.Font = New Font("Modern No. 20", 9F, FontStyle.Bold Or FontStyle.Italic, GraphicsUnit.Point, CByte(0))
        Button5.ForeColor = SystemColors.ControlLightLight
        Button5.Location = New Point(3, 468)
        Button5.Name = "Button5"
        Button5.Size = New Size(167, 29)
        Button5.TabIndex = 5
        Button5.Text = "LOGOUT"
        Button5.TextAlign = ContentAlignment.MiddleLeft
        Button5.UseVisualStyleBackColor = False
        ' 
        ' frmDashboard
        ' 
        AutoScaleDimensions = New SizeF(8F, 20F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.FromArgb(CByte(11), CByte(11), CByte(11))
        BackgroundImage = CType(resources.GetObject("$this.BackgroundImage"), Image)
        ClientSize = New Size(1358, 772)
        Controls.Add(pnlSidebar)
        FormBorderStyle = FormBorderStyle.FixedSingle
        Name = "frmDashboard"
        StartPosition = FormStartPosition.CenterScreen
        Text = "Event Ticketing Dashboard"
        pnlSidebar.ResumeLayout(False)
        pnlSidebar.PerformLayout()
        ResumeLayout(False)
    End Sub

    Friend WithEvents pnlSidebar As Panel
    Friend WithEvents lblAppName As Label
    Friend WithEvents btnDashboard As Button
    Friend WithEvents btnevents As Button
    Friend WithEvents btnCustomers As Button
    Friend WithEvents btnBookings As Button
    Friend WithEvents btnPayment As Button
    Friend WithEvents btnVerify As Button
    Friend WithEvents btnReports As Button
    Friend WithEvents btnSettings As Button
    Friend WithEvents Button5 As Button
End Class
