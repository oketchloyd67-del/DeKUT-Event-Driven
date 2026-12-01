Partial Class frmDashboard

    Public Shared CurrentUserName As String = ""
    Public Shared CurrentUserRole As String = ""

    Private dgvData As DataGridView
    Private lblTitle As Label
    Private lblUser As Label
    Private lblSummary As Label
    Private lblStatus As Label
    Private lblVerifyResult As Label
    Private lblCode As Label
    Private txtCode As TextBox
    Private btnVerifyNow As Button
    Private btnRefresh As Button
    Private currentSection As String = "Dashboard"
    Private uiBuilt As Boolean = False

    Private Sub frmDashboard_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        BuildUi()
        ShowSection("Dashboard")
    End Sub

    Private Sub BuildUi()
        If uiBuilt Then Return
        uiBuilt = True

        lblUser = New Label()
        lblUser.AutoSize = False
        lblUser.Location = New Point(700, 92)
        lblUser.Size = New Size(620, 24)
        lblUser.TextAlign = ContentAlignment.MiddleRight
        lblUser.Text = "Signed in as " & CurrentUserName & " (" & CurrentUserRole & ")"
        Controls.Add(lblUser)

        lblTitle = New Label()
        lblTitle.AutoSize = False
        lblTitle.Location = New Point(235, 90)
        lblTitle.Size = New Size(450, 30)
        lblTitle.Font = New Font("Segoe UI", 14.0F, FontStyle.Bold)
        lblTitle.Text = "Dashboard"
        Controls.Add(lblTitle)

        lblSummary = New Label()
        lblSummary.AutoSize = False
        lblSummary.Location = New Point(235, 126)
        lblSummary.Size = New Size(1085, 44)
        lblSummary.Font = New Font("Segoe UI", 9.5F, FontStyle.Bold)
        Controls.Add(lblSummary)

        lblCode = New Label()
        lblCode.AutoSize = False
        lblCode.Location = New Point(235, 176)
        lblCode.Size = New Size(95, 26)
        lblCode.Text = "Ticket code"
        Controls.Add(lblCode)

        txtCode = New TextBox()
        txtCode.Location = New Point(332, 173)
        txtCode.Size = New Size(300, 28)
        Controls.Add(txtCode)

        btnVerifyNow = New Button()
        btnVerifyNow.Location = New Point(644, 172)
        btnVerifyNow.Size = New Size(120, 30)
        btnVerifyNow.Text = "VERIFY"
        AddHandler btnVerifyNow.Click, AddressOf btnVerifyNow_Click
        Controls.Add(btnVerifyNow)

        lblVerifyResult = New Label()
        lblVerifyResult.AutoSize = False
        lblVerifyResult.Location = New Point(235, 208)
        lblVerifyResult.Size = New Size(1085, 24)
        lblVerifyResult.Font = New Font("Segoe UI", 9.5F, FontStyle.Bold)
        Controls.Add(lblVerifyResult)

        dgvData = New DataGridView()
        dgvData.Location = New Point(235, 240)
        dgvData.Size = New Size(1085, 470)
        dgvData.ReadOnly = True
        dgvData.AllowUserToAddRows = False
        dgvData.AllowUserToDeleteRows = False
        dgvData.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        dgvData.Anchor = AnchorStyles.Top Or AnchorStyles.Left Or AnchorStyles.Right Or AnchorStyles.Bottom
        Controls.Add(dgvData)

        lblStatus = New Label()
        lblStatus.AutoSize = False
        lblStatus.Location = New Point(235, 726)
        lblStatus.Size = New Size(800, 24)
        Controls.Add(lblStatus)

        btnRefresh = New Button()
        btnRefresh.Location = New Point(1200, 722)
        btnRefresh.Size = New Size(120, 30)
        btnRefresh.Text = "REFRESH"
        btnRefresh.Anchor = AnchorStyles.Bottom Or AnchorStyles.Right
        AddHandler btnRefresh.Click, AddressOf btnRefresh_Click
        Controls.Add(btnRefresh)
    End Sub

    Private Sub ShowSection(section As String)
        currentSection = section

        lblTitle.Text = section
        lblSummary.Text = ""
        lblVerifyResult.Text = ""
        lblStatus.Text = ""
        txtCode.Clear()
        dgvData.DataSource = Nothing

        Dim isVerify As Boolean = (section = "Verify Tickets")

        lblCode.Visible = isVerify
        txtCode.Visible = isVerify
        btnVerifyNow.Visible = isVerify
        lblVerifyResult.Visible = isVerify
        dgvData.Visible = (section <> "Settings")

        Select Case section
            Case "Dashboard"
                LoadDashboard()
            Case "Manage Events"
                LoadEvents()
            Case "Customers"
                LoadCustomers()
            Case "Ticket Bookings"
                LoadBookings()
            Case "Payments"
                LoadPayments()
            Case "Verify Tickets"
                LoadVerify()
            Case "Reports"
                LoadReports()
            Case "Settings"
                LoadSettings()
        End Select

        If isVerify Then txtCode.Focus()
    End Sub

    Private Sub LoadDashboard()
        Dim totals As Data.DataTable = DataStore.Query(
            "SELECT (SELECT COUNT(*) FROM events) AS events, " &
            "(SELECT COUNT(*) FROM tickets WHERE status <> 'REFUNDED') AS sold, " &
            "(SELECT COUNT(*) FROM tickets WHERE status = 'USED') AS checked_in, " &
            "(SELECT COALESCE(SUM(amount_cents), 0) FROM orders WHERE status = 'PAID') AS revenue_cents")

        Dim row As Data.DataRow = totals.Rows(0)

        lblSummary.Text = "Events: " & row("events") & "     Tickets sold: " & row("sold") &
            "     Checked in: " & row("checked_in") & "     Revenue: " & DataStore.Money(row("revenue_cents"))

        dgvData.DataSource = DataStore.Query(
            "SELECT e.id AS ID, e.name AS ""Event"", e.event_date AS ""Date"", e.venue AS ""Venue"", " &
            "e.capacity AS Capacity, " &
            "(SELECT COUNT(*) FROM tickets t WHERE t.event_id = e.id AND t.status <> 'REFUNDED') AS Sold, " &
            "e.capacity - (SELECT COUNT(*) FROM tickets t WHERE t.event_id = e.id AND t.status <> 'REFUNDED') AS Remaining " &
            "FROM events e ORDER BY e.event_date")
    End Sub

    Private Sub LoadEvents()
        lblSummary.Text = "Every event in the database, with seats sold."

        dgvData.DataSource = DataStore.Query(
            "SELECT e.id AS ID, e.name AS ""Event"", e.event_date AS ""Date"", e.venue AS ""Venue"", " &
            "e.capacity AS Capacity, " &
            "(SELECT COUNT(*) FROM tickets t WHERE t.event_id = e.id AND t.status <> 'REFUNDED') AS Sold, " &
            "printf('%.2f', e.price_cents / 100.0) AS Price " &
            "FROM events e ORDER BY e.event_date")
    End Sub

    Private Sub LoadCustomers()
        lblSummary.Text = "Registered users and their role."

        dgvData.DataSource = DataStore.Query(
            "SELECT id AS ID, username AS Username, full_name AS ""Full name"", role AS Role FROM users ORDER BY id")
    End Sub

    Private Sub LoadBookings()
        lblSummary.Text = "Tickets issued, newest first."

        dgvData.DataSource = DataStore.Query(
            "SELECT t.code AS Code, e.name AS ""Event"", t.buyer_name AS Buyer, t.status AS Status, " &
            "t.issued_at AS ""Issued at"" " &
            "FROM tickets t LEFT JOIN events e ON e.id = t.event_id ORDER BY t.id DESC LIMIT 200")
    End Sub

    Private Sub LoadPayments()
        lblSummary.Text = "Money collected per event. Refunded tickets are excluded."

        dgvData.DataSource = DataStore.Query(
            "SELECT e.name AS ""Event"", " &
            "(SELECT COUNT(*) FROM tickets t WHERE t.event_id = e.id AND t.status <> 'REFUNDED') AS Sold, " &
            "printf('%.2f', (SELECT COALESCE(SUM(amount_cents), 0) FROM orders o WHERE o.event_id = e.id AND o.status = 'PAID') / 100.0) AS Revenue " &
            "FROM events e ORDER BY e.id")
    End Sub

    Private Sub LoadVerify()
        lblSummary.Text = "Type a ticket code and press VERIFY. A valid ticket is admitted once."

        dgvData.DataSource = DataStore.Query(
            "SELECT t.code AS Code, e.name AS ""Event"", t.buyer_name AS Buyer, " &
            "COALESCE(t.gate, '') AS Gate, COALESCE(t.checked_in_at, '') AS ""Admitted at"" " &
            "FROM tickets t LEFT JOIN events e ON e.id = t.event_id " &
            "WHERE t.status = 'USED' ORDER BY t.checked_in_at DESC LIMIT 15")
    End Sub

    Private Sub LoadReports()
        lblSummary.Text = "Per-event statistics."

        dgvData.DataSource = DataStore.Query(
            "SELECT e.name AS ""Event"", e.capacity AS Capacity, " &
            "(SELECT COUNT(*) FROM tickets t WHERE t.event_id = e.id AND t.status <> 'REFUNDED') AS Sold, " &
            "(SELECT COUNT(*) FROM tickets t WHERE t.event_id = e.id AND t.status = 'USED') AS ""Checked in"", " &
            "printf('%.1f', 100.0 * (SELECT COUNT(*) FROM tickets t WHERE t.event_id = e.id AND t.status = 'USED') / e.capacity) AS ""Fill %"", " &
            "printf('%.2f', (SELECT COALESCE(SUM(amount_cents), 0) FROM orders o WHERE o.event_id = e.id AND o.status = 'PAID') / 100.0) AS Revenue " &
            "FROM events e ORDER BY e.event_date")
    End Sub

    Private Sub LoadSettings()
        lblSummary.Text = "Application version: 1.0" & Environment.NewLine &
            "Database file: " & DataStore.DbPath & Environment.NewLine &
            "Signed in as: " & CurrentUserName & " (" & CurrentUserRole & ")"
    End Sub

    Private Sub btnVerifyNow_Click(sender As Object, e As EventArgs)
        If txtCode.Text.Trim() = "" Then
            lblVerifyResult.Text = "ERROR - enter a ticket code."
            Return
        End If

        Dim result As String = DataStore.CheckIn(txtCode.Text.Trim(), "Gate A")
        Dim parts As String() = result.Split(New Char() {"|"c}, 2)

        If parts(0) = "OK" Then
            lblVerifyResult.Text = "OK - " & parts(1)
            lblStatus.Text = "Admitted: " & txtCode.Text.Trim()
            txtCode.Clear()
            LoadVerify()
        Else
            lblVerifyResult.Text = "ERROR - " & parts(1)
            lblStatus.Text = "Rejected: " & txtCode.Text.Trim()
        End If

        txtCode.Focus()
    End Sub

    Private Sub btnRefresh_Click(sender As Object, e As EventArgs)
        ShowSection(currentSection)
    End Sub

    Private Sub btnDashboard_Click(sender As Object, e As EventArgs) Handles btnDashboard.Click
        ShowSection("Dashboard")
    End Sub

    Private Sub btnEvents_Click(sender As Object, e As EventArgs) Handles btnevents.Click
        ShowSection("Manage Events")
    End Sub

    Private Sub btnCustomers_Click(sender As Object, e As EventArgs) Handles btnCustomers.Click
        ShowSection("Customers")
    End Sub

    Private Sub btnBookings_Click(sender As Object, e As EventArgs) Handles btnBookings.Click
        ShowSection("Ticket Bookings")
    End Sub

    Private Sub btnPayments_Click(sender As Object, e As EventArgs) Handles btnPayment.Click
        ShowSection("Payments")
    End Sub

    Private Sub btnVerify_Click(sender As Object, e As EventArgs) Handles btnVerify.Click
        ShowSection("Verify Tickets")
    End Sub

    Private Sub btnReports_Click(sender As Object, e As EventArgs) Handles btnReports.Click
        ShowSection("Reports")
    End Sub

    Private Sub btnSettings_Click(sender As Object, e As EventArgs) Handles btnSettings.Click
        ShowSection("Settings")
    End Sub

    Private Sub btnLogout_Click(sender As Object, e As EventArgs) Handles Button5.Click
        Dim login As New frmlogin()
        login.Show()
        Me.Close()
    End Sub

End Class
