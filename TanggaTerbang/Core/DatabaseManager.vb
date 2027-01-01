Imports DbUp
Imports Microsoft.Data.SqlClient
Imports System.Data
Imports System.IO
Imports System.Security.Cryptography
Imports System.Text

Public Enum DatabaseFilterComparison
    Exact
    Contains
    OnOrAfter
End Enum

Public Enum AttendanceClockStatus
    NotClockedIn
    ClockedIn
    ClockedOut
End Enum

Public Class DatabaseFilter
    Public Property Column As String
    Public Property Value As String
    Public Property Comparison As DatabaseFilterComparison
End Class

Module DatabaseManager
    Private ConnStr As String

    Public Sub StartDatabase()
        Dim appDataFolder As String = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
            "TanggaTerbang"
        )
        Directory.CreateDirectory(appDataFolder)

        Dim dbFilePath As String = Path.Combine(appDataFolder, "TanggaTerbang.mdf")

        Dim logFilePath As String = Path.Combine(appDataFolder, "TanggaTerbang_log.ldf")

        Dim masterBuilder As New SqlConnectionStringBuilder() With {
            .DataSource = "(LocalDB)\MSSQLLocalDB",
            .InitialCatalog = "master",
            .IntegratedSecurity = True
        }

        Using masterConnection As New SqlConnection(masterBuilder.ConnectionString)
            masterConnection.Open()
            Using checkCommand As New SqlCommand("SELECT COUNT(*) FROM sys.databases WHERE name = @name", masterConnection)
                checkCommand.Parameters.AddWithValue("@name", "TanggaTerbang")
                Dim databaseExists = Convert.ToInt32(checkCommand.ExecuteScalar()) > 0
                Dim databaseFilesExist = databaseExists

                If databaseExists Then
                    Using filesCommand As New SqlCommand(
                        "SELECT physical_name FROM sys.master_files WHERE database_id = DB_ID(@name) AND type IN (0, 1)",
                        masterConnection)
                        filesCommand.Parameters.AddWithValue("@name", "TanggaTerbang")
                        Using reader = filesCommand.ExecuteReader()
                            While reader.Read()
                                If Not File.Exists(reader("physical_name").ToString()) Then
                                    databaseFilesExist = False
                                    Exit While
                                End If
                            End While
                        End Using
                    End Using
                End If

                If databaseExists AndAlso Not databaseFilesExist Then
                    Using dropCommand As New SqlCommand(
                        "ALTER DATABASE [TanggaTerbang] SET SINGLE_USER WITH ROLLBACK IMMEDIATE; DROP DATABASE [TanggaTerbang];",
                        masterConnection)
                        dropCommand.ExecuteNonQuery()
                    End Using
                    databaseExists = False
                End If

                If Not databaseExists Then
                    Dim quotedMdfPath = "N'" & dbFilePath.Replace("'", "''") & "'"
                    Dim quotedLdfPath = "N'" & logFilePath.Replace("'", "''") & "'"
                    Dim createSql As String = "CREATE DATABASE [TanggaTerbang] ON PRIMARY " &
                        $"(NAME = N'TanggaTerbang', FILENAME = {quotedMdfPath}) " &
                        $"LOG ON (NAME = N'TanggaTerbang_log', FILENAME = {quotedLdfPath});"
                    Using createCommand As New SqlCommand(createSql, masterConnection)
                        createCommand.ExecuteNonQuery()
                    End Using
                End If
            End Using
        End Using

        Dim builder As New SqlConnectionStringBuilder() With {
            .DataSource = "(LocalDB)\MSSQLLocalDB",
            .InitialCatalog = "TanggaTerbang",
            .IntegratedSecurity = True
        }
        ConnStr = builder.ConnectionString

        EnsureDatabase.For.SqlDatabase(ConnStr)

        Dim upgrader = DeployChanges.To.SqlDatabase(ConnStr) _
            .WithScriptsEmbeddedInAssembly(GetType(DatabaseManager).Assembly) _
            .Build()
        Dim result = upgrader.PerformUpgrade()

        If Not result.Successful Then
            Throw New InvalidOperationException($"Database initialization failed while applying migrations: {result.Error.Message}", result.Error)
        End If

        SeedAttendanceData()
    End Sub

    Friend Function IsScheduledWorkday(workDate As Date, department As String, role As String) As Boolean
        If workDate.DayOfWeek = DayOfWeek.Sunday Then Return False
        If workDate.DayOfWeek <> DayOfWeek.Saturday Then Return True

        Return String.Equals(If(department, String.Empty).Trim(), "Workshop", StringComparison.OrdinalIgnoreCase) OrElse
               String.Equals(If(role, String.Empty).Trim(), "Supervisor", StringComparison.OrdinalIgnoreCase) OrElse
               String.Equals(If(role, String.Empty).Trim(), "Assistant Supervisor", StringComparison.OrdinalIgnoreCase)
    End Function

    Private Sub SeedAttendanceData()
        Dim seedStart = New Date(2026, 6, 30)
        Dim seedEnd = New Date(2026, 12, 30)
        Dim employees As New List(Of (EmployeeID As String, Department As String, Role As String, StartDate As Date,
                                      StartHour As TimeSpan, EndHour As TimeSpan, NormalRate As Decimal, OvertimeRate As Decimal))

        Using conn As New SqlConnection(ConnStr)
            conn.Open()
            Using cmd As New SqlCommand(
                "SELECT e.EmployeeID, e.EmployeeDepartment, e.EmployeeRole, e.EmployeeStartDate, " &
                "c.StartHour, c.EndHour, c.NormalRate, c.OvertimeRate " &
                "FROM dbo.Employee AS e INNER JOIN dbo.EmployeeCompensation AS c ON c.EmployeeID = e.EmployeeID", conn)
                Using reader = cmd.ExecuteReader()
                    While reader.Read()
                        employees.Add((reader("EmployeeID").ToString(), reader("EmployeeDepartment").ToString(),
                                       reader("EmployeeRole").ToString(), Convert.ToDateTime(reader("EmployeeStartDate")),
                                       DirectCast(reader("StartHour"), TimeSpan), DirectCast(reader("EndHour"), TimeSpan),
                                       Convert.ToDecimal(reader("NormalRate")), Convert.ToDecimal(reader("OvertimeRate"))))
                    End While
                End Using
            End Using

            Dim existing As New HashSet(Of String)(StringComparer.OrdinalIgnoreCase)
            Using cmd As New SqlCommand(
                "SELECT EmployeeID, AttendanceDate FROM dbo.EmployeeAttendance WHERE AttendanceDate >= @SeedStart AND AttendanceDate <= @SeedEnd", conn)
                cmd.Parameters.Add("@SeedStart", SqlDbType.Date).Value = seedStart
                cmd.Parameters.Add("@SeedEnd", SqlDbType.Date).Value = seedEnd
                Using reader = cmd.ExecuteReader()
                    While reader.Read()
                        existing.Add(reader("EmployeeID").ToString() & ChrW(0) & Convert.ToDateTime(reader("AttendanceDate")).ToString("yyyyMMdd", Globalization.CultureInfo.InvariantCulture))
                    End While
                End Using
            End Using

            Using transaction = conn.BeginTransaction()
                Using cmd As New SqlCommand(
                    "INSERT INTO dbo.EmployeeAttendance (EmployeeID, AttendanceDate, HourStart, HourEnd, TotalHour, TotalPay) " &
                    "VALUES (@EmployeeID, @AttendanceDate, @HourStart, @HourEnd, @TotalHour, @TotalPay)", conn, transaction)
                    cmd.Parameters.Add("@EmployeeID", SqlDbType.VarChar, 50)
                    cmd.Parameters.Add("@AttendanceDate", SqlDbType.Date)
                    cmd.Parameters.Add("@HourStart", SqlDbType.Time)
                    cmd.Parameters.Add("@HourEnd", SqlDbType.Time)
                    Dim totalHoursParameter = cmd.Parameters.Add("@TotalHour", SqlDbType.Decimal)
                    totalHoursParameter.Precision = 5
                    totalHoursParameter.Scale = 2
                    Dim totalPayParameter = cmd.Parameters.Add("@TotalPay", SqlDbType.Decimal)
                    totalPayParameter.Precision = 10
                    totalPayParameter.Scale = 2

                    For Each employee In employees
                        Dim attendanceDate = seedStart
                        While attendanceDate <= seedEnd
                            If attendanceDate >= employee.StartDate AndAlso
                               IsScheduledWorkday(attendanceDate, employee.Department, employee.Role) Then
                                Dim key = employee.EmployeeID & ChrW(0) & attendanceDate.ToString("yyyyMMdd", Globalization.CultureInfo.InvariantCulture)
                                If Not existing.Contains(key) Then
                                    Dim overtimeHours = (attendanceDate.DayOfYear + employee.EmployeeID.Sum(Function(character) AscW(character))) Mod 4
                                    Dim totalHours = 8D + overtimeHours
                                    cmd.Parameters("@EmployeeID").Value = employee.EmployeeID
                                    cmd.Parameters("@AttendanceDate").Value = attendanceDate
                                    cmd.Parameters("@HourStart").Value = employee.StartHour
                                    cmd.Parameters("@HourEnd").Value = employee.EndHour.Add(TimeSpan.FromHours(overtimeHours))
                                    cmd.Parameters("@TotalHour").Value = totalHours
                                    cmd.Parameters("@TotalPay").Value = (8D * employee.NormalRate) + (overtimeHours * employee.OvertimeRate)
                                    If cmd.ExecuteNonQuery() <> 1 Then Throw New InvalidOperationException($"Attendance seed insert failed for employee {employee.EmployeeID} on {attendanceDate:yyyy-MM-dd}.")
                                    existing.Add(key)
                                End If
                            End If
                            attendanceDate = attendanceDate.AddDays(1)
                        End While
                    Next

                    transaction.Commit()
                End Using
            End Using
        End Using
    End Sub

    Public Function GetJobList(Optional keyword As String = "") As DataTable
        Dim query = "SELECT JobID, CustomerName, CarPlate, Preliminary, Status FROM dbo.Job"
        If Not String.IsNullOrWhiteSpace(keyword) Then
            query &= " WHERE JobID LIKE @Keyword OR CustomerName LIKE @Keyword OR CarPlate LIKE @Keyword"
        End If
        query &= " ORDER BY StartDate DESC, JobID DESC"

        Dim configure As Action(Of SqlCommand) = Nothing
        If Not String.IsNullOrWhiteSpace(keyword) Then
            configure = Sub(cmd) cmd.Parameters.Add("@Keyword", SqlDbType.VarChar, keyword.Length + 2).Value = "%" & keyword & "%"
        End If
        Return ExecuteDataTable(query, configure)
    End Function

    Public Function GetStaffList(Optional keyword As String = "") As DataTable
        Dim query = "SELECT EmployeeID, EmployeeFName, EmployeeLName, EmployeeRole, EmployeeDepartment, EmployeeKPI, EmployeeStatus FROM dbo.Employee"
        If Not String.IsNullOrWhiteSpace(keyword) Then
            query &= " WHERE EmployeeID LIKE @Keyword OR EmployeeFName LIKE @Keyword OR EmployeeLName LIKE @Keyword OR EmployeeRole LIKE @Keyword"
        End If
        query &= " ORDER BY EmployeeID"

        Dim configure As Action(Of SqlCommand) = Nothing
        If Not String.IsNullOrWhiteSpace(keyword) Then
            configure = Sub(cmd) cmd.Parameters.Add("@Keyword", SqlDbType.VarChar, keyword.Length + 2).Value = "%" & keyword & "%"
        End If
        Return ExecuteDataTable(query, configure)
    End Function

    Public Function GetInventoryList(Optional keyword As String = "") As DataTable
        Dim query = "SELECT PartId, PartName, PartCostUnit, PartQuantity FROM dbo.Inventory"
        If Not String.IsNullOrWhiteSpace(keyword) Then query &= " WHERE PartName LIKE @Keyword OR PartId LIKE @Keyword"
        query &= " ORDER BY PartName"

        Dim configure As Action(Of SqlCommand) = Nothing
        If Not String.IsNullOrWhiteSpace(keyword) Then
            configure = Sub(cmd) cmd.Parameters.Add("@Keyword", SqlDbType.VarChar, keyword.Length + 2).Value = "%" & keyword & "%"
        End If
        Return ExecuteDataTable(query, configure)
    End Function

    Public Function GetDashboardData() As DataSet
        Dim query = "SELECT COUNT(*) AS TodayCount FROM dbo.Job WHERE CAST(StartDate AS date) = CAST(GETDATE() AS date);" &
                    "SELECT COUNT(*) AS ProgressCount FROM dbo.Job WHERE Status = 'In-Progress';" &
                    "SELECT COUNT(*) AS DoneCount FROM dbo.Job WHERE Status = 'Completed';" &
                    "SELECT JobID, CustomerName, Status FROM dbo.Job ORDER BY StartDate DESC, JobID DESC;"
        Return ExecuteDataSet(query, Nothing)
    End Function

    Public Function GetFinanceData(monthStart As Date) As DataSet
        Dim query = "SELECT COUNT(*) AS JobCount, ISNULL(SUM(Price),0) AS Sales, ISNULL(SUM(Cost),0) AS Cost " &
                    "FROM dbo.Job WHERE Status='Completed' AND EndDate >= @MonthStart AND EndDate < @MonthEnd; " &
                    "SELECT TOP 8 JobID, CustomerName, Price FROM dbo.Job " &
                    "WHERE Status='Completed' AND EndDate >= @MonthStart AND EndDate < @MonthEnd " &
                    "ORDER BY EndDate DESC, JobID DESC; " &
                    "SELECT ISNULL(DAY(EndDate),0) AS JobDay, ISNULL(SUM(Price),0) AS Sales FROM dbo.Job " &
                    "WHERE Status='Completed' AND EndDate >= @MonthStart AND EndDate < @MonthEnd GROUP BY DAY(EndDate); " &
                    "SELECT ISNULL(SUM(Price),0) AS PreviousSales FROM dbo.Job " &
                    "WHERE Status='Completed' AND EndDate >= @PreviousMonthStart AND EndDate < @MonthStart;"
        Return ExecuteDataSet(query,
            Sub(cmd)
                cmd.Parameters.Add("@MonthStart", SqlDbType.Date).Value = monthStart
                cmd.Parameters.Add("@MonthEnd", SqlDbType.Date).Value = monthStart.AddMonths(1)
                cmd.Parameters.Add("@PreviousMonthStart", SqlDbType.Date).Value = monthStart.AddMonths(-1)
            End Sub)
    End Function

    Public Function GetAttendanceEmployeeIds() As List(Of String)
        Dim ids As New List(Of String)
        For Each row As DataRow In ExecuteDataTable("SELECT EmployeeID FROM dbo.Employee ORDER BY EmployeeID", Nothing).Rows
            ids.Add(row("EmployeeID").ToString())
        Next
        Return ids
    End Function

    Public Function GetAttendanceClockStatus(employeeId As String, attendanceDate As Date) As AttendanceClockStatus
        If String.IsNullOrWhiteSpace(employeeId) Then Throw New ArgumentException("Employee ID is required.", NameOf(employeeId))

        Const query As String = "SELECT HourStart, HourEnd, TotalHour FROM dbo.EmployeeAttendance WHERE EmployeeID = @EmployeeID AND AttendanceDate = @AttendanceDate;"
        Using conn As New SqlConnection(ConnStr)
            conn.Open()
            Using cmd As New SqlCommand(query, conn)
                cmd.Parameters.Add("@EmployeeID", SqlDbType.VarChar, 50).Value = employeeId
                cmd.Parameters.Add("@AttendanceDate", SqlDbType.Date).Value = attendanceDate
                Using reader = cmd.ExecuteReader()
                    If Not reader.Read() Then Return AttendanceClockStatus.NotClockedIn
                    Return GetAttendanceClockStatus(DirectCast(reader("HourStart"), TimeSpan),
                                                    DirectCast(reader("HourEnd"), TimeSpan),
                                                    Convert.ToDecimal(reader("TotalHour")))
                End Using
            End Using
        End Using
    End Function

    Public Function RecordAttendancePunch(employeeId As String, attendanceDate As Date, clockTime As TimeSpan) As (PreviousStatus As AttendanceClockStatus, CurrentStatus As AttendanceClockStatus)
        If String.IsNullOrWhiteSpace(employeeId) Then Throw New ArgumentException("Employee ID is required.", NameOf(employeeId))
        If clockTime < TimeSpan.Zero OrElse clockTime >= TimeSpan.FromDays(1) Then Throw New ArgumentOutOfRangeException(NameOf(clockTime))

        Using conn As New SqlConnection(ConnStr)
            conn.Open()
            Using transaction = conn.BeginTransaction(IsolationLevel.Serializable)
                Dim hasAttendance As Boolean
                Dim startTime As TimeSpan = TimeSpan.Zero
                Dim endTime As TimeSpan = TimeSpan.Zero
                Dim totalHours As Decimal = 0D
                Dim normalLength As TimeSpan = TimeSpan.Zero
                Dim normalRate As Decimal = 0D
                Dim overtimeRate As Decimal = 0D
                Dim hasCompensation As Boolean
                Const selectQuery As String = "SELECT a.HourStart, a.HourEnd, a.TotalHour, c.NormalLength, c.NormalRate, c.OvertimeRate " &
                                              "FROM dbo.EmployeeAttendance AS a WITH (UPDLOCK, HOLDLOCK) " &
                                              "LEFT JOIN dbo.EmployeeCompensation AS c ON c.EmployeeID = a.EmployeeID " &
                                              "WHERE a.EmployeeID = @EmployeeID AND a.AttendanceDate = @AttendanceDate;"
                Using cmd As New SqlCommand(selectQuery, conn, transaction)
                    cmd.Parameters.Add("@EmployeeID", SqlDbType.VarChar, 50).Value = employeeId
                    cmd.Parameters.Add("@AttendanceDate", SqlDbType.Date).Value = attendanceDate
                    Using reader = cmd.ExecuteReader()
                        hasAttendance = reader.Read()
                        If hasAttendance Then
                            startTime = DirectCast(reader("HourStart"), TimeSpan)
                            endTime = DirectCast(reader("HourEnd"), TimeSpan)
                            totalHours = Convert.ToDecimal(reader("TotalHour"))
                            hasCompensation = Not reader.IsDBNull(reader.GetOrdinal("NormalLength")) AndAlso
                                              Not reader.IsDBNull(reader.GetOrdinal("NormalRate")) AndAlso
                                              Not reader.IsDBNull(reader.GetOrdinal("OvertimeRate"))
                            If hasCompensation Then
                                normalLength = DirectCast(reader("NormalLength"), TimeSpan)
                                normalRate = Convert.ToDecimal(reader("NormalRate"))
                                overtimeRate = Convert.ToDecimal(reader("OvertimeRate"))
                            End If
                        End If
                    End Using
                End Using

                If Not hasAttendance Then
                    Const insertQuery As String = "INSERT INTO dbo.EmployeeAttendance (EmployeeID, AttendanceDate, HourStart, HourEnd, TotalHour, TotalPay) " &
                                                  "VALUES (@EmployeeID, @AttendanceDate, @ClockTime, @ClockTime, 0, 0);"
                    Using cmd As New SqlCommand(insertQuery, conn, transaction)
                        cmd.Parameters.Add("@EmployeeID", SqlDbType.VarChar, 50).Value = employeeId
                        cmd.Parameters.Add("@AttendanceDate", SqlDbType.Date).Value = attendanceDate
                        Dim clockParameter = cmd.Parameters.Add("@ClockTime", SqlDbType.Time)
                        clockParameter.Scale = 7
                        clockParameter.Value = clockTime
                        If cmd.ExecuteNonQuery() <> 1 Then Throw New InvalidOperationException("Clock-in did not create an attendance record.")
                    End Using
                    transaction.Commit()
                    Return (AttendanceClockStatus.NotClockedIn, AttendanceClockStatus.ClockedIn)
                End If

                Dim previousStatus = GetAttendanceClockStatus(startTime, endTime, totalHours)
                If previousStatus = AttendanceClockStatus.ClockedOut Then
                    transaction.Commit()
                    Return (previousStatus, previousStatus)
                End If
                If clockTime <= startTime Then Throw New InvalidOperationException("Clock-out time must be after clock-in time.")
                If Not hasCompensation Then Throw New InvalidOperationException("Compensation details are missing for this employee.")
                If normalLength <= TimeSpan.Zero Then Throw New InvalidOperationException("The employee's normal work duration is not valid.")

                Dim workedHours = CDec(Math.Round((clockTime - startTime).TotalHours, 2, MidpointRounding.AwayFromZero))
                Dim normalHours = Math.Min(workedHours, CDec(normalLength.TotalHours))
                Dim overtimeHours = Math.Max(0D, workedHours - normalHours)
                Dim totalPay = Decimal.Round(normalHours * normalRate + overtimeHours * overtimeRate, 2, MidpointRounding.AwayFromZero)
                Const updateQuery As String = "UPDATE dbo.EmployeeAttendance SET HourEnd = @HourEnd, TotalHour = @TotalHour, TotalPay = @TotalPay " &
                                              "WHERE EmployeeID = @EmployeeID AND AttendanceDate = @AttendanceDate;"
                Using cmd As New SqlCommand(updateQuery, conn, transaction)
                    Dim endParameter = cmd.Parameters.Add("@HourEnd", SqlDbType.Time)
                    endParameter.Scale = 7
                    endParameter.Value = clockTime
                    Dim hoursParameter = cmd.Parameters.Add("@TotalHour", SqlDbType.Decimal)
                    hoursParameter.Precision = 5
                    hoursParameter.Scale = 2
                    hoursParameter.Value = workedHours
                    Dim payParameter = cmd.Parameters.Add("@TotalPay", SqlDbType.Decimal)
                    payParameter.Precision = 10
                    payParameter.Scale = 2
                    payParameter.Value = totalPay
                    cmd.Parameters.Add("@EmployeeID", SqlDbType.VarChar, 50).Value = employeeId
                    cmd.Parameters.Add("@AttendanceDate", SqlDbType.Date).Value = attendanceDate
                    If cmd.ExecuteNonQuery() <> 1 Then Throw New InvalidOperationException("Clock-out did not update exactly one attendance record.")
                End Using
                transaction.Commit()
                Return (previousStatus, AttendanceClockStatus.ClockedOut)
            End Using
        End Using
    End Function

    Private Function GetAttendanceClockStatus(startTime As TimeSpan, endTime As TimeSpan, totalHours As Decimal) As AttendanceClockStatus
        If totalHours = 0D AndAlso startTime = endTime Then Return AttendanceClockStatus.ClockedIn
        Return AttendanceClockStatus.ClockedOut
    End Function

    Public Function GetAttendanceData(employeeId As String, attendanceDate As Date, canViewAllEmployees As Boolean) As DataSet
        Dim summaryFilter = If(canViewAllEmployees, String.Empty, " AND e.EmployeeID = @SummaryEmployeeID")
        Dim query = "SELECT e.EmployeeID, e.EmployeeDepartment, e.EmployeeRole, e.EmployeeFName, e.EmployeeLName, " &
                    "a.EmployeeID AS AttendanceEmployeeID, a.HourStart, c.StartHour " &
                    "FROM dbo.Employee AS e " &
                    "LEFT JOIN dbo.EmployeeAttendance AS a ON a.EmployeeID = e.EmployeeID AND a.AttendanceDate = @AttendanceDate " &
                    "LEFT JOIN dbo.EmployeeCompensation AS c ON c.EmployeeID = e.EmployeeID " &
                    "WHERE e.EmployeeStatus <> 'dismissed'" & summaryFilter & "; " &
                    "SELECT a.EmployeeID, a.AttendanceDate, e.EmployeeFName, e.EmployeeLName, " &
                    "e.EmployeeDepartment, a.HourStart, a.HourEnd, a.TotalHour, c.NormalLength, c.StartHour " &
                    "FROM dbo.EmployeeAttendance AS a " &
                    "INNER JOIN dbo.Employee AS e ON e.EmployeeID = a.EmployeeID " &
                    "INNER JOIN dbo.EmployeeCompensation AS c ON c.EmployeeID = a.EmployeeID " &
                    "WHERE a.EmployeeID = @EmployeeID ORDER BY a.AttendanceDate DESC;"
        Return ExecuteDataSet(query,
            Sub(cmd)
                cmd.Parameters.Add("@AttendanceDate", SqlDbType.Date).Value = attendanceDate
                If Not canViewAllEmployees Then cmd.Parameters.Add("@SummaryEmployeeID", SqlDbType.VarChar, 50).Value = employeeId
                cmd.Parameters.Add("@EmployeeID", SqlDbType.VarChar, 50).Value = employeeId
            End Sub)
    End Function

    Public Function GetTableData(entity As String, columnNames As IEnumerable(Of String), Optional filters As IEnumerable(Of DatabaseFilter) = Nothing) As DataTable
        If String.IsNullOrWhiteSpace(entity) Then Throw New ArgumentException("Table name is required.", NameOf(entity))
        If columnNames Is Nothing Then Throw New ArgumentNullException(NameOf(columnNames))

        Dim columns = columnNames.ToArray()
        If columns.Length = 0 Then Throw New ArgumentException("At least one column is required.", NameOf(columnNames))
        Dim query = "SELECT " & String.Join(", ", columns.Select(Function(column) QuoteIdentifier(column))) & " FROM dbo." & QuoteIdentifier(entity)
        Dim filterList = If(filters, Enumerable.Empty(Of DatabaseFilter)()).ToList()
        If filterList.Count > 0 Then
            If filterList.Any(Function(filter) filter Is Nothing OrElse String.IsNullOrWhiteSpace(filter.Column)) Then
                Throw New ArgumentException("Each filter must have a column.", NameOf(filters))
            End If
            query &= " WHERE " & String.Join(" AND ", filterList.Select(Function(filter, index)
                                                                            Dim column = QuoteIdentifier(filter.Column)
                                                                            Select Case filter.Comparison
                                                                                Case DatabaseFilterComparison.Contains
                                                                                    Return column & " LIKE @Filter" & index.ToString(Globalization.CultureInfo.InvariantCulture)
                                                                                Case DatabaseFilterComparison.OnOrAfter
                                                                                    Return column & " >= @Filter" & index.ToString(Globalization.CultureInfo.InvariantCulture)
                                                                                Case Else
                                                                                    Return column & " = @Filter" & index.ToString(Globalization.CultureInfo.InvariantCulture)
                                                                            End Select
                                                                        End Function))
        End If

        Return ExecuteDataTable(query,
            Sub(cmd)
                For index = 0 To filterList.Count - 1
                    Dim filter = filterList(index)
                    Dim value As Object = filter.Value
                    If filter.Comparison = DatabaseFilterComparison.Contains Then value = "%" & filter.Value & "%"
                    cmd.Parameters.AddWithValue("@Filter" & index.ToString(Globalization.CultureInfo.InvariantCulture), If(value Is Nothing, DBNull.Value, value))
                Next
            End Sub)
    End Function

    Private Function ExecuteDataTable(query As String, configureParameters As Action(Of SqlCommand)) As DataTable
        Dim table As New DataTable()
        Using conn As New SqlConnection(ConnStr)
            conn.Open()
            Using cmd As New SqlCommand(query, conn)
                If configureParameters IsNot Nothing Then configureParameters(cmd)
                Using adapter As New SqlDataAdapter(cmd)
                    adapter.Fill(table)
                End Using
            End Using
        End Using
        Return table
    End Function

    Private Function ExecuteDataSet(query As String, configureParameters As Action(Of SqlCommand)) As DataSet
        Dim data As New DataSet()
        Using conn As New SqlConnection(ConnStr)
            conn.Open()
            Using cmd As New SqlCommand(query, conn)
                If configureParameters IsNot Nothing Then configureParameters(cmd)
                Using adapter As New SqlDataAdapter(cmd)
                    adapter.Fill(data)
                End Using
            End Using
        End Using
        Return data
    End Function

    Public Function GetRowByKey(entity As String, columnNames As String(), keyColumn As String, keyValue As String) As List(Of (column As String, value As String))
        If columnNames Is Nothing OrElse columnNames.Length = 0 Then Return Nothing
        If String.IsNullOrWhiteSpace(keyColumn) Then Throw New ArgumentException("Key column is required.", NameOf(keyColumn))

        Dim columns = String.Join(", ", columnNames.Select(Function(column) QuoteIdentifier(column)))
        Dim query = "SELECT TOP 1 " & columns & " FROM dbo." & QuoteIdentifier(entity) & " WHERE " & QuoteIdentifier(keyColumn) & " = @KeyValue;"
        Using conn As New SqlConnection(ConnStr)
            conn.Open()
            Using cmd As New SqlCommand(query, conn)
                cmd.Parameters.Add("@KeyValue", SqlDbType.VarChar, 255).Value = If(keyValue Is Nothing, CType(DBNull.Value, Object), keyValue)
                Using reader = cmd.ExecuteReader()
                    If reader.Read() Then
                        Dim result As New List(Of (column As String, value As String))
                        For Each column In columnNames
                            Dim value = If(reader.IsDBNull(reader.GetOrdinal(column)), String.Empty, reader(column).ToString())
                            result.Add((column, value))
                        Next
                        Return result
                    End If
                End Using
            End Using
        End Using
        Return Nothing
    End Function

    Public Sub InsertData(ByVal entity As String, ByVal values As List(Of (column As String, value As String)))
        If values Is Nothing OrElse values.Count = 0 Then Exit Sub
        If String.IsNullOrWhiteSpace(entity) Then Throw New ArgumentException("Entity name is required.", NameOf(entity))

        For Each item In values
            If String.IsNullOrWhiteSpace(item.column) Then
                Throw New ArgumentException("Column name is required.", NameOf(values))
            End If
        Next

        Dim safeEntity As String = $"[{entity.Replace("]", "]]")}]"
        Dim columns As String = String.Join(", ", values.Select(Function(v) $"[{v.column.Replace("]", "]]")}]"))
        Dim paramNames As String = String.Join(", ", values.Select(Function(v, i) $"@p{i}"))

        Dim query As String = $"INSERT INTO {safeEntity} ({columns}) VALUES ({paramNames})"

        Using conn As New SqlConnection(ConnStr)
            conn.Open()
            Using cmd As New SqlCommand(query, conn)
                For i As Integer = 0 To values.Count - 1
                    Dim rawVal As Object = values(i).value
                    Dim param As New SqlParameter($"@p{i}", If(rawVal Is Nothing, DBNull.Value, rawVal))
                    cmd.Parameters.Add(param)
                Next

                If cmd.ExecuteNonQuery() <> 1 Then Throw New InvalidOperationException($"Insert into {entity} did not write exactly one row.")
            End Using
        End Using
    End Sub

    Public Sub UpdateData(ByVal entity As String, ByVal values As List(Of (column As String, value As String)), ByVal whereColumn As String, ByVal whereValue As String)
        If values Is Nothing OrElse values.Count = 0 Then Exit Sub
        If String.IsNullOrWhiteSpace(entity) Then Throw New ArgumentException("Entity name is required.", NameOf(entity))
        If String.IsNullOrWhiteSpace(whereColumn) Then Throw New ArgumentException("WHERE column name is required.", NameOf(whereColumn))

        For Each item In values
            If String.IsNullOrWhiteSpace(item.column) Then
                Throw New ArgumentException("Column name is required.", NameOf(values))
            End If
        Next

        Dim safeEntity As String = $"[{entity.Replace("]", "]]")}]"
        Dim updateValues = values.Where(Function(v) Not String.Equals(v.column, whereColumn, StringComparison.OrdinalIgnoreCase)).ToList()
        If updateValues.Count = 0 Then Throw New InvalidOperationException($"Update of {entity} has no columns other than the key.")

        Dim setClauses As String = String.Join(", ", updateValues.Select(Function(v, i) $"[{v.column.Replace("]", "]]")}] = @p{i}"))
        Dim safeWhereCol As String = $"[{whereColumn.Replace("]", "]]")}]"

        Dim query As String = $"UPDATE {safeEntity} SET {setClauses} WHERE {safeWhereCol} = @w0"

        Using conn As New SqlConnection(ConnStr)
            conn.Open()
            Using cmd As New SqlCommand(query, conn)
                For i As Integer = 0 To updateValues.Count - 1
                    Dim rawVal As Object = updateValues(i).value
                    cmd.Parameters.Add(New SqlParameter($"@p{i}", If(rawVal Is Nothing, DBNull.Value, rawVal)))
                Next

                Dim keyParameter As New SqlParameter("@w0", SqlDbType.VarChar, 255)
                keyParameter.Value = If(whereValue Is Nothing, CType(DBNull.Value, Object), whereValue)
                cmd.Parameters.Add(keyParameter)

                If cmd.ExecuteNonQuery() <> 1 Then Throw New InvalidOperationException($"Update of {entity} did not affect exactly one row.")
            End Using
        End Using
    End Sub

    Public Sub SaveStaff(employeeValues As List(Of (column As String, value As String)), compensationValues As List(Of (column As String, value As String)), username As String, plaintextPassword As String, employeeId As String, isEditMode As Boolean)
        If employeeValues Is Nothing OrElse employeeValues.Count = 0 Then Throw New ArgumentException("Employee values are required.", NameOf(employeeValues))
        If compensationValues Is Nothing OrElse compensationValues.Count = 0 Then Throw New ArgumentException("Compensation values are required.", NameOf(compensationValues))
        If String.IsNullOrWhiteSpace(employeeId) Then Throw New ArgumentException("Employee ID is required.", NameOf(employeeId))
        If Not isEditMode AndAlso (String.IsNullOrWhiteSpace(username) OrElse String.IsNullOrEmpty(plaintextPassword)) Then Throw New ArgumentException("Username and password are required for new staff.")

        Using conn As New SqlConnection(ConnStr)
            conn.Open()
            Using transaction As SqlTransaction = conn.BeginTransaction()
                If isEditMode Then
                    ExecuteStaffUpdate(conn, transaction, "Employee", employeeValues, employeeId)
                    ExecuteStaffUpdate(conn, transaction, "EmployeeCompensation", compensationValues, employeeId)
                Else
                    ExecuteStaffInsert(conn, transaction, "Employee", employeeValues)
                    ExecuteStaffInsert(conn, transaction, "EmployeeCompensation", compensationValues)
                    Dim authValues As New List(Of (column As String, value As String)) From {
                        ("EmployeeID", employeeId), ("Username", username), ("Password", HashPasswordSHA256(plaintextPassword))}
                    ExecuteStaffInsert(conn, transaction, "EmployeeAuth", authValues)
                End If
                transaction.Commit()
            End Using
        End Using
    End Sub

    Private Sub ExecuteStaffInsert(conn As SqlConnection, transaction As SqlTransaction, tableName As String, values As List(Of (column As String, value As String)))
        Dim columnList As String = String.Join(", ", values.Select(Function(item) QuoteIdentifier(item.column)))
        Dim parameterList As String = String.Join(", ", values.Select(Function(item, index) $"@p{index}"))
        Dim query As String = $"INSERT INTO {QuoteIdentifier(tableName)} ({columnList}) VALUES ({parameterList})"

        Using cmd As New SqlCommand(query, conn, transaction)
            AddStaffParameters(cmd, values)
            If cmd.ExecuteNonQuery() <> 1 Then Throw New InvalidOperationException($"Insert into {tableName} did not write exactly one row.")
        End Using
    End Sub

    Private Sub ExecuteStaffUpdate(conn As SqlConnection, transaction As SqlTransaction, tableName As String, values As List(Of (column As String, value As String)), employeeId As String)
        Dim setClauses As String = String.Join(", ", values.Select(Function(item, index) $"{QuoteIdentifier(item.column)} = @p{index}"))
        Dim query As String = $"UPDATE {QuoteIdentifier(tableName)} SET {setClauses} WHERE {QuoteIdentifier("EmployeeID")} = @employeeId"

        Using cmd As New SqlCommand(query, conn, transaction)
            AddStaffParameters(cmd, values)
            cmd.Parameters.AddWithValue("@employeeId", employeeId)
            If cmd.ExecuteNonQuery() <> 1 Then Throw New InvalidOperationException($"Update of {tableName} for employee {employeeId} did not affect exactly one row.")
        End Using
    End Sub

    Private Sub AddStaffParameters(cmd As SqlCommand, values As List(Of (column As String, value As String)))
        For index As Integer = 0 To values.Count - 1
            Dim value As Object = values(index).value
            cmd.Parameters.Add(New SqlParameter($"@p{index}", If(value Is Nothing, DBNull.Value, value)))
        Next
    End Sub

    Private Function HashPasswordSHA256(password As String) As String
        Return Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(password)))
    End Function

    Private Function QuoteIdentifier(identifier As String) As String
        If String.IsNullOrWhiteSpace(identifier) Then Throw New ArgumentException("Database identifier is required.", NameOf(identifier))
        Return $"[{identifier.Replace("]", "]]")}]"
    End Function

    Public Function GenerateNextPK(tableName As String, pkColumn As String, prefix As String, Optional padLength As Integer = 4) As String
        ' Extracts the numeric part after the prefix, gets the max, and adds 1
        Dim query As String = $"
        SELECT ISNULL(MAX(TRY_CAST(SUBSTRING([{pkColumn}], @prefixLen + 1, LEN([{pkColumn}])) AS INT)), 0) + 1
        FROM [{tableName}]
        WHERE [{pkColumn}] LIKE @prefixPattern"

        Dim nextNum As Integer = 1

        Using conn As New SqlConnection(ConnStr)
            conn.Open()
            Using cmd As New SqlCommand(query, conn)
                cmd.Parameters.AddWithValue("@prefixLen", prefix.Length)
                cmd.Parameters.AddWithValue("@prefixPattern", prefix & "%")

                Dim result = cmd.ExecuteScalar()
                If result IsNot Nothing AndAlso Not IsDBNull(result) Then
                    nextNum = Convert.ToInt32(result)
                End If
            End Using
        End Using

        ' Format with leading zeros, e.g., F0001
        Return prefix & nextNum.ToString().PadLeft(padLength, "0"c)
    End Function

    ' get singular column, and the rows of values
    Public Function ValidateUser(username As String, plaintextPassword As String) As Employee
        Dim employeeId As String = Nothing ' Or String, depending on your EmployeeID column type

        Using conn As New SqlConnection(ConnStr)
            conn.Open()

            Dim query As String = "SELECT EmployeeID FROM EmployeeAuth " &
                          "WHERE Password = CONVERT(VARCHAR(64), HASHBYTES('SHA2_256', @Password), 2) " &
                          "AND (Username = @Username OR EmployeeID = @Username);"

            Using cmd As New SqlCommand(query, conn)
                ' Explicitly define parameter types to avoid HASHBYTES type-mismatch issues
                cmd.Parameters.Add("@Password", SqlDbType.VarChar, 64).Value = plaintextPassword
                cmd.Parameters.Add("@Username", SqlDbType.VarChar, 50).Value = username

                Dim result As Object = cmd.ExecuteScalar()

                If result IsNot Nothing AndAlso Not IsDBNull(result) Then
                    employeeId = Convert.ToString(result) ' Use result.ToString() if EmployeeID is text
                End If
            End Using
        End Using

        Dim emp As Employee = Nothing

        If Not String.IsNullOrEmpty(employeeId) Then
            Using conn As New SqlConnection(ConnStr)
                conn.Open()

                Dim query As String = "SELECT * FROM Employee WHERE EmployeeID = @Id;"

                Using cmd As New SqlCommand(query, conn)
                    cmd.Parameters.Add("@Id", SqlDbType.VarChar, 50).Value = employeeId

                    Using reader As SqlDataReader = cmd.ExecuteReader()
                        If reader.Read() Then
                            emp = New Employee With {
                        .EmployeeID = reader("EmployeeID").ToString(),
                        .EmployeeRole = reader("EmployeeRole").ToString(),
                        .EmployeeDepartment = reader("EmployeeDepartment").ToString(),
                        .EmployeeIC = reader("EmployeeIC").ToString(),
                        .EmployeeDOB = Convert.ToDateTime(reader("EmployeeDOB")),
                        .EmployeeLName = reader("EmployeeLName").ToString(),
                        .EmployeeFName = reader("EmployeeFName").ToString(),
                        .EmployeeStartDate = Convert.ToDateTime(reader("EmployeeStartDate")),
                        .EmployeeKPI = If(IsDBNull(reader("EmployeeKPI")), Nothing, reader("EmployeeKPI").ToString()),
                        .EmployeeAddress = If(IsDBNull(reader("EmployeeAddress")), Nothing, reader("EmployeeAddress").ToString()),
                        .EmployeeStatus = reader("EmployeeStatus").ToString(),
                        .EmployeePhone = reader("EmployeePhone").ToString(),
                        .EmployeeEmail = If(IsDBNull(reader("EmployeeEmail")), Nothing, reader("EmployeeEmail").ToString())
                    }

                            Return emp
                        End If
                    End Using
                End Using
            End Using
        Else
            Return Nothing
        End If
        Return Nothing 'this code should never execute because it's impossible, just to make intellisense happy
    End Function

End Module
