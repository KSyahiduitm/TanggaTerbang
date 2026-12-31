Imports System.Data
Imports Microsoft.Data.SqlClient

Public Class AttendanceForm
    Private Const PageSize As Integer = 6
    Private currentPage As Integer
    Private cboEmployee As ComboBox
    Private canViewAllEmployees As Boolean

    Private Sub AttendanceForm_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Ui.SetupSidebar(Me)
        Ui.SetIcon(btnClock, &HE928, Color.FromArgb(27, 36, 48))
        Ui.RoundCorners(btnClock, 7)
        Ui.DrawCard(pnlPresent)
        pic5.Image = Ui.Glyph(Me, &HE930, Color.FromArgb(30, 142, 78))
        Ui.DrawCard(pnlLate)
        pic8.Image = Ui.Glyph(Me, &HE7BA, Color.FromArgb(212, 136, 6))
        Ui.SetIcon(btnRefresh, &HE72C, Color.FromArgb(27, 36, 48))
        Ui.DrawCard(pnlGrid)
        Ui.StyleGrid(dgvAttendance, 35, 35, 7)
        Ui.RoundCorners(btnPrev, 7)
        Ui.RoundCorners(btnNext, 7)
        dgvAttendance.Columns.Insert(1, New DataGridViewTextBoxColumn With {
            .Name = "colAttendanceDate",
            .HeaderText = "Date",
            .SortMode = DataGridViewColumnSortMode.NotSortable,
            .FillWeight = 90
        })
        dgvAttendance.ClearSelection()
        dgvAttendance.DefaultCellStyle.Padding = New Padding(0)

        Dim employee = Session.CurrentEmployee
        If employee Is Nothing Then
            MessageBox.Show("No employee is signed in. Please log in again.", "Session Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Close()
            Return
        End If

        canViewAllEmployees = IsAttendanceManager(employee.EmployeeRole)
        CreateEmployeeSelector(employee.EmployeeID)
        LoadEmployeeIds(employee.EmployeeID)
        AddHandler cboEmployee.SelectedIndexChanged, AddressOf cboEmployee_SelectedIndexChanged
        LoadAttendance()
    End Sub

    Private Function IsAttendanceManager(role As String) As Boolean
        Return String.Equals(role, "Supervisor", StringComparison.OrdinalIgnoreCase) OrElse
               String.Equals(role, "Assistant Supervisor", StringComparison.OrdinalIgnoreCase) OrElse
               (role IsNot Nothing AndAlso role.IndexOf("HR", StringComparison.OrdinalIgnoreCase) >= 0)
    End Function

    Private Function Scale(value As Integer) As Integer
        Return CInt(value * DeviceDpi / 96.0)
    End Function

    Private Sub CreateEmployeeSelector(employeeId As String)
        Dim lblEmployee As New Label With {
            .Name = "lblEmployeeFilter",
            .Text = "Employee ID",
            .Font = New Font("Bahnschrift SemiCondensed", 11.0F),
            .ForeColor = Color.FromArgb(27, 36, 48),
            .AutoSize = False,
            .TextAlign = ContentAlignment.MiddleRight,
            .Location = New Point(Scale(748), Scale(254)),
            .Size = New Size(Scale(88), Scale(39))
        }
        cboEmployee = New ComboBox With {
            .Name = "cboEmployeeFilter",
            .DropDownStyle = ComboBoxStyle.DropDownList,
            .Font = New Font("Bahnschrift SemiCondensed", 11.0F),
            .Location = New Point(Scale(843), Scale(254)),
            .Size = New Size(Scale(250), Scale(39)),
            .Enabled = canViewAllEmployees
        }
        Controls.Add(lblEmployee)
        Controls.Add(cboEmployee)
        cboEmployee.BringToFront()
        lblEmployee.BringToFront()
    End Sub

    Private Sub LoadEmployeeIds(currentEmployeeId As String)
        Try
            Using conn As New SqlConnection(DatabaseManager.ConnStr)
                conn.Open()
                Using cmd As New SqlCommand("SELECT EmployeeID FROM dbo.Employee ORDER BY EmployeeID", conn)
                    Using reader = cmd.ExecuteReader()
                        While reader.Read()
                            cboEmployee.Items.Add(reader("EmployeeID").ToString())
                        End While
                    End Using
                End Using
            End Using

            If Not cboEmployee.Items.Contains(currentEmployeeId) Then
                cboEmployee.Items.Add(currentEmployeeId)
            End If
            cboEmployee.SelectedItem = currentEmployeeId
        Catch ex As Exception
            cboEmployee.Items.Clear()
            cboEmployee.Items.Add(currentEmployeeId)
            cboEmployee.SelectedIndex = 0
            cboEmployee.Enabled = False
            MessageBox.Show("Unable to load employee IDs: " & ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub LoadAttendance()
        If cboEmployee.SelectedItem Is Nothing Then Return
        currentPage = 0
        Dim employeeId = If(canViewAllEmployees, cboEmployee.SelectedItem.ToString(), Session.CurrentEmployee.EmployeeID)

        Try
            dgvAttendance.Rows.Clear()
            Using conn As New SqlConnection(DatabaseManager.ConnStr)
                conn.Open()
                Dim summaryFilter = If(canViewAllEmployees, String.Empty, " AND e.EmployeeID = @SummaryEmployeeID")
                Dim sql = "SELECT e.EmployeeID, e.EmployeeDepartment, e.EmployeeRole, e.EmployeeFName, e.EmployeeLName, " &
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
                          "WHERE a.EmployeeID = @EmployeeID " &
                          "ORDER BY a.AttendanceDate DESC;"
                Using cmd As New SqlCommand(sql, conn)
                    cmd.Parameters.Add("@AttendanceDate", SqlDbType.Date).Value = Date.Today
                    If Not canViewAllEmployees Then cmd.Parameters.AddWithValue("@SummaryEmployeeID", employeeId)
                    cmd.Parameters.AddWithValue("@EmployeeID", employeeId)
                    Using reader = cmd.ExecuteReader()
                        Dim totalCount = 0
                        Dim presentCount = 0
                        Dim lateCount = 0
                        Dim latestLateMinutes = -1
                        Dim latestLateEmployee = String.Empty

                        While reader.Read()
                            If Not DatabaseManager.IsScheduledWorkday(Date.Today, reader("EmployeeDepartment").ToString(), reader("EmployeeRole").ToString()) Then Continue While
                            totalCount += 1
                            If Convert.IsDBNull(reader("AttendanceEmployeeID")) Then Continue While

                            presentCount += 1
                            If Not Convert.IsDBNull(reader("HourStart")) AndAlso Not Convert.IsDBNull(reader("StartHour")) Then
                                Dim hourStart = DirectCast(reader("HourStart"), TimeSpan)
                                Dim scheduledStart = DirectCast(reader("StartHour"), TimeSpan)
                                If hourStart > scheduledStart Then
                                    lateCount += 1
                                    Dim lateMinutes = CInt((hourStart - scheduledStart).TotalMinutes)
                                    If lateMinutes > latestLateMinutes Then
                                        latestLateMinutes = lateMinutes
                                        latestLateEmployee = (reader("EmployeeFName").ToString() & " " & reader("EmployeeLName").ToString()).Trim()
                                    End If
                                End If
                            End If
                        End While

                        Dim attendancePercentage = If(totalCount = 0, 0, CInt(Math.Round(presentCount * 100.0 / totalCount, MidpointRounding.AwayFromZero)))
                        lblPresentValue.Text = presentCount.ToString() & " / " & totalCount.ToString()
                        lbl6.Text = attendancePercentage.ToString() & "% Attendance"
                        lblLateValue.Text = lateCount.ToString()
                        lbl9.Text = If(latestLateMinutes < 0, "No late arrivals", latestLateEmployee & " (" & latestLateMinutes.ToString() & "m)")

                        If reader.NextResult() Then
                            While reader.Read()
                                Dim totalHours = Convert.ToDecimal(reader("TotalHour"))
                                Dim normalLength = DirectCast(reader("NormalLength"), TimeSpan).TotalHours
                                Dim normalHours = Math.Min(totalHours, CDec(normalLength))
                                Dim overtimeHours = Math.Max(0D, totalHours - normalHours)
                                Dim hourStart = DirectCast(reader("HourStart"), TimeSpan)
                                Dim hourEnd = DirectCast(reader("HourEnd"), TimeSpan)
                                Dim scheduledStart = DirectCast(reader("StartHour"), TimeSpan)
                                Dim status = If(hourStart > scheduledStart, "Late", "Present")

                                dgvAttendance.Rows.Add(
                                    reader("EmployeeID").ToString(),
                                    Convert.ToDateTime(reader("AttendanceDate")).ToString("yyyy-MM-dd"),
                                    (reader("EmployeeFName").ToString() & " " & reader("EmployeeLName").ToString()).Trim(),
                                    reader("EmployeeDepartment").ToString(),
                                    hourStart.ToString("hh\:mm"),
                                    hourEnd.ToString("hh\:mm"),
                                    normalHours.ToString("0.##"),
                                    overtimeHours.ToString("0.##"),
                                    status,
                                    String.Empty)
                            End While
                        End If
                    End Using
                End Using
            End Using
        Catch ex As Exception
            MessageBox.Show("Unable to load attendance: " & ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
        Ui.UpdateGridPage(dgvAttendance, lbl5, btnPrev, btnNext, currentPage, PageSize, "attendance records")
    End Sub

    Private Sub btnPrev_Click(sender As Object, e As EventArgs) Handles btnPrev.Click
        currentPage -= 1
        Ui.UpdateGridPage(dgvAttendance, lbl5, btnPrev, btnNext, currentPage, PageSize, "attendance records")
    End Sub

    Private Sub btnNext_Click(sender As Object, e As EventArgs) Handles btnNext.Click
        currentPage += 1
        Ui.UpdateGridPage(dgvAttendance, lbl5, btnPrev, btnNext, currentPage, PageSize, "attendance records")
    End Sub

    Private Sub cboEmployee_SelectedIndexChanged(sender As Object, e As EventArgs)
        LoadAttendance()
    End Sub

    Private Sub btnRefresh_Click(sender As Object, e As EventArgs) Handles btnRefresh.Click
        LoadAttendance()
    End Sub

    Private Sub dgvAttendance_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvAttendance.CellContentClick

    End Sub
End Class
