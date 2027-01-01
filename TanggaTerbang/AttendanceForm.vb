Imports System.Data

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
        RefreshClockButton()
    End Sub

    Private Function GetClockEmployeeId() As String
        Dim employee = Session.CurrentEmployee
        If employee Is Nothing Then Throw New InvalidOperationException("No employee is signed in.")
        If cboEmployee IsNot Nothing AndAlso cboEmployee.SelectedItem IsNot Nothing Then Return cboEmployee.SelectedItem.ToString()
        Return employee.EmployeeID
    End Function

    Private Sub RefreshClockButton()
        Try
            Select Case DatabaseManager.GetAttendanceClockStatus(GetClockEmployeeId(), Date.Today)
                Case AttendanceClockStatus.NotClockedIn
                    btnClock.Text = " Clock In"
                    btnClock.Enabled = True
                Case AttendanceClockStatus.ClockedIn
                    btnClock.Text = " Clock Out"
                    btnClock.Enabled = True
                Case AttendanceClockStatus.ClockedOut
                    btnClock.Text = " Clocked Out"
                    btnClock.Enabled = False
            End Select
        Catch ex As Exception
            btnClock.Enabled = False
            MessageBox.Show("Unable to check clock status: " & ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Function IsAttendanceManager(role As String) As Boolean
        Return String.Equals(role, "Administrator", StringComparison.OrdinalIgnoreCase) OrElse
               String.Equals(role, "Supervisor", StringComparison.OrdinalIgnoreCase) OrElse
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
            For Each employeeId In DatabaseManager.GetAttendanceEmployeeIds()
                cboEmployee.Items.Add(employeeId)
            Next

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
            Dim attendance = DatabaseManager.GetAttendanceData(employeeId, Date.Today, canViewAllEmployees)
            Dim summaryRows = attendance.Tables(0)
            Dim totalCount = 0
            Dim presentCount = 0
            Dim lateCount = 0
            Dim latestLateMinutes = -1
            Dim latestLateEmployee = String.Empty

            For Each summary As DataRow In summaryRows.Rows
                If Not DatabaseManager.IsScheduledWorkday(Date.Today, summary("EmployeeDepartment").ToString(), summary("EmployeeRole").ToString()) Then Continue For
                totalCount += 1
                If summary.IsNull("AttendanceEmployeeID") Then Continue For

                presentCount += 1
                If Not summary.IsNull("HourStart") AndAlso Not summary.IsNull("StartHour") Then
                    Dim hourStart = DirectCast(summary("HourStart"), TimeSpan)
                    Dim scheduledStart = DirectCast(summary("StartHour"), TimeSpan)
                    If hourStart > scheduledStart Then
                        lateCount += 1
                        Dim lateMinutes = CInt((hourStart - scheduledStart).TotalMinutes)
                        If lateMinutes > latestLateMinutes Then
                            latestLateMinutes = lateMinutes
                            latestLateEmployee = (summary("EmployeeFName").ToString() & " " & summary("EmployeeLName").ToString()).Trim()
                        End If
                    End If
                End If
            Next

            Dim attendancePercentage = If(totalCount = 0, 0, CInt(Math.Round(presentCount * 100.0 / totalCount, MidpointRounding.AwayFromZero)))
            lblPresentValue.Text = presentCount.ToString() & " / " & totalCount.ToString()
            lbl6.Text = attendancePercentage.ToString() & "% Attendance"
            lblLateValue.Text = lateCount.ToString()
            lbl9.Text = If(latestLateMinutes < 0, "No late arrivals", latestLateEmployee & " (" & latestLateMinutes.ToString() & "m)")

            For Each record As DataRow In attendance.Tables(1).Rows
                Dim totalHours = Convert.ToDecimal(record("TotalHour"))
                Dim normalLength = DirectCast(record("NormalLength"), TimeSpan).TotalHours
                Dim normalHours = Math.Min(totalHours, CDec(normalLength))
                Dim overtimeHours = Math.Max(0D, totalHours - normalHours)
                Dim hourStart = DirectCast(record("HourStart"), TimeSpan)
                Dim hourEnd = DirectCast(record("HourEnd"), TimeSpan)
                Dim scheduledStart = DirectCast(record("StartHour"), TimeSpan)
                Dim status = If(hourStart > scheduledStart, "Late", "Present")

                dgvAttendance.Rows.Add(
                    record("EmployeeID").ToString(),
                    Convert.ToDateTime(record("AttendanceDate")).ToString("yyyy-MM-dd"),
                    (record("EmployeeFName").ToString() & " " & record("EmployeeLName").ToString()).Trim(),
                    record("EmployeeDepartment").ToString(),
                    hourStart.ToString("hh\:mm"),
                    hourEnd.ToString("hh\:mm"),
                    normalHours.ToString("0.##"),
                    overtimeHours.ToString("0.##"),
                    status,
                    String.Empty)
            Next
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
        RefreshClockButton()
    End Sub

    Private Sub btnRefresh_Click(sender As Object, e As EventArgs) Handles btnRefresh.Click
        LoadAttendance()
        RefreshClockButton()
    End Sub

    Private Sub btnClock_Click(sender As Object, e As EventArgs) Handles btnClock.Click
        If Session.CurrentEmployee Is Nothing Then Return

        Try
            Dim employeeId = GetClockEmployeeId()
            Dim result = DatabaseManager.RecordAttendancePunch(employeeId, Date.Today, DateTime.Now.TimeOfDay)
            Select Case result.CurrentStatus
                Case AttendanceClockStatus.ClockedIn
                    MessageBox.Show("Clock-in recorded successfully for " & employeeId & ".", "Attendance", MessageBoxButtons.OK, MessageBoxIcon.Information)
                Case AttendanceClockStatus.ClockedOut
                    If result.PreviousStatus = AttendanceClockStatus.ClockedIn Then
                        MessageBox.Show("Clock-out recorded successfully for " & employeeId & ".", "Attendance", MessageBoxButtons.OK, MessageBoxIcon.Information)
                    Else
                        MessageBox.Show("Employee " & employeeId & " has already clocked out today.", "Attendance", MessageBoxButtons.OK, MessageBoxIcon.Information)
                    End If
            End Select
            LoadAttendance()
            RefreshClockButton()
        Catch ex As InvalidOperationException
            MessageBox.Show(ex.Message, "Clock In / Out", MessageBoxButtons.OK, MessageBoxIcon.Warning)
        Catch ex As Exception
            MessageBox.Show("Unable to record attendance: " & ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub
End Class
