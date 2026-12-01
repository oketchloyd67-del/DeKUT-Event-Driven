Imports Microsoft.Data.Sqlite

Module DataStore

    Private initialized As Boolean = False

    Public ReadOnly Property DbPath As String
        Get
            Return IO.Path.Combine(Application.StartupPath, "ticketing.db")
        End Get
    End Property

    Private Function Connect() As SqliteConnection
        Dim conn As New SqliteConnection("Data Source=" & DbPath)
        conn.Open()
        Return conn
    End Function

    Public Sub Initialize()
        If initialized Then Return

        Using conn As SqliteConnection = Connect()
            Using cmd As SqliteCommand = conn.CreateCommand()
                cmd.CommandText =
                    "CREATE TABLE IF NOT EXISTS users (" &
                    "id INTEGER PRIMARY KEY AUTOINCREMENT, " &
                    "username TEXT NOT NULL UNIQUE, " &
                    "password TEXT NOT NULL, " &
                    "full_name TEXT NOT NULL, " &
                    "role TEXT NOT NULL, " &
                    "created_at TEXT NOT NULL);" &
                    "CREATE TABLE IF NOT EXISTS events (" &
                    "id INTEGER PRIMARY KEY AUTOINCREMENT, " &
                    "name TEXT NOT NULL, " &
                    "venue TEXT NOT NULL, " &
                    "event_date TEXT NOT NULL, " &
                    "capacity INTEGER NOT NULL, " &
                    "price_cents INTEGER NOT NULL, " &
                    "status TEXT NOT NULL, " &
                    "created_at TEXT NOT NULL);" &
                    "CREATE TABLE IF NOT EXISTS orders (" &
                    "id INTEGER PRIMARY KEY AUTOINCREMENT, " &
                    "event_id INTEGER NOT NULL, " &
                    "buyer_name TEXT NOT NULL, " &
                    "buyer_email TEXT, " &
                    "quantity INTEGER NOT NULL, " &
                    "amount_cents INTEGER NOT NULL, " &
                    "status TEXT NOT NULL, " &
                    "created_at TEXT NOT NULL);" &
                    "CREATE TABLE IF NOT EXISTS tickets (" &
                    "id INTEGER PRIMARY KEY AUTOINCREMENT, " &
                    "order_id INTEGER NOT NULL, " &
                    "event_id INTEGER NOT NULL, " &
                    "code TEXT NOT NULL UNIQUE, " &
                    "buyer_name TEXT NOT NULL, " &
                    "seat_no INTEGER NOT NULL, " &
                    "status TEXT NOT NULL, " &
                    "gate TEXT, " &
                    "issued_at TEXT NOT NULL, " &
                    "checked_in_at TEXT);"
                cmd.ExecuteNonQuery()
            End Using
        End Using

        SeedData()
        initialized = True
    End Sub

    Private Sub SeedData()
        If CInt(Scalar("SELECT COUNT(*) FROM users")) = 0 Then
            Execute("INSERT INTO users (username, password, full_name, role, created_at) VALUES " &
                    "('organizer', 'admin123', 'Event Organizer', 'ORGANIZER', '" & Stamp() & "')")
            Execute("INSERT INTO users (username, password, full_name, role, created_at) VALUES " &
                    "('scanner', 'scan123', 'Gate Scanner', 'SCANNER', '" & Stamp() & "')")
        End If

        If CInt(Scalar("SELECT COUNT(*) FROM events")) = 0 Then
            Execute("INSERT INTO events (name, venue, event_date, capacity, price_cents, status, created_at) VALUES " &
                    "('Demo Tech Meetup', 'Kali Community Hall', '2027-12-31 19:00', 50, 2500, 'PUBLISHED', '" & Stamp() & "')")
        End If
    End Sub

    Public Function Stamp() As String
        Return DateTime.Now.ToString("yyyy-MM-dd HH:mm")
    End Function

    Public Function Money(cents As Object) As String
        Return (CDec(cents) / 100D).ToString("N2")
    End Function

    Public Function Scalar(sql As String) As Object
        Using conn As SqliteConnection = Connect()
            Using cmd As SqliteCommand = conn.CreateCommand()
                cmd.CommandText = sql
                Return cmd.ExecuteScalar()
            End Using
        End Using
    End Function

    Public Function Execute(sql As String) As Integer
        Using conn As SqliteConnection = Connect()
            Using cmd As SqliteCommand = conn.CreateCommand()
                cmd.CommandText = sql
                Return cmd.ExecuteNonQuery()
            End Using
        End Using
    End Function

    Public Function Query(sql As String) As Data.DataTable
        Dim dt As New Data.DataTable()

        Using conn As SqliteConnection = Connect()
            Using cmd As SqliteCommand = conn.CreateCommand()
                cmd.CommandText = sql
                Using reader As SqliteDataReader = cmd.ExecuteReader()
                    dt.Load(reader)
                End Using
            End Using
        End Using

        Return dt
    End Function

    Public Function Login(username As String, password As String) As Data.DataRow
        Using conn As SqliteConnection = Connect()
            Using cmd As SqliteCommand = conn.CreateCommand()
                cmd.CommandText = "SELECT id, username, full_name, role FROM users WHERE username = @user AND password = @pass"
                cmd.Parameters.AddWithValue("@user", username)
                cmd.Parameters.AddWithValue("@pass", password)

                Using reader As SqliteDataReader = cmd.ExecuteReader()
                    Dim dt As New Data.DataTable()
                    dt.Load(reader)
                    If dt.Rows.Count = 0 Then Return Nothing
                    Return dt.Rows(0)
                End Using
            End Using
        End Using
    End Function

    Public Function CheckIn(code As String, gate As String) As String
        Using conn As SqliteConnection = Connect()
            Using cmd As SqliteCommand = conn.CreateCommand()
                cmd.CommandText = "SELECT status, buyer_name FROM tickets WHERE code = @code"
                cmd.Parameters.AddWithValue("@code", code)

                Dim status As String = ""
                Dim buyer As String = ""

                Using reader As SqliteDataReader = cmd.ExecuteReader()
                    If Not reader.Read() Then Return "ERROR|Ticket code not found."
                    status = reader.GetString(0)
                    buyer = reader.GetString(1)
                End Using

                If status = "USED" Then Return "ERROR|Ticket already used."
                If status = "REFUNDED" Then Return "ERROR|Ticket was refunded."

                cmd.Parameters.Clear()
                cmd.CommandText = "UPDATE tickets SET status = 'USED', gate = @gate, checked_in_at = @time WHERE code = @code"
                cmd.Parameters.AddWithValue("@gate", gate)
                cmd.Parameters.AddWithValue("@time", Stamp())
                cmd.Parameters.AddWithValue("@code", code)
                cmd.ExecuteNonQuery()

                Return "OK|" & buyer & " admitted at " & gate & "."
            End Using
        End Using
    End Function

End Module
