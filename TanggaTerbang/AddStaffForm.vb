Imports System.Security.Cryptography
Imports System.Text
Imports Microsoft.Data.SqlClient

Public Class AddStaffForm
    Public IsEditMode As Boolean
    Public EmployeeID As String

    Private Sub AddStaffForm_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Ui.SetupSidebar(Me)
        Ui.DrawCard(pnlForm)
        Ui.DrawCard(pnlEmployeeId)
        Ui.DrawCard(pnlFirstName)
        Ui.DrawCard(pnlLastName)
        Ui.DrawCard(pnlIC)
        Ui.DrawCard(pnlStatus)
        cboStatus.SelectedIndex = 0
        Ui.DrawCard(pnlRole)
        cboRole.SelectedIndex = 0
        Ui.DrawCard(pnlPhone)
        Ui.DrawCard(pnlEmail)
        Ui.DrawCard(pnlAddress)
        Ui.DrawCard(pnlKpi)
        Ui.DrawCard(pnlDepartment)
        cboDepartment.SelectedIndex = 0
        Ui.DrawCard(pnlUsername)
        Ui.DrawCard(pnlPassword)
        pic23.Image = Ui.Glyph(Me, &HED1A, Color.FromArgb(95, 103, 117))
        Ui.DrawCard(pnlShift)
        Ui.DrawCard(pnlNormalRate)
        Ui.DrawCard(pnlOvertimeRate)
        Ui.RoundCorners(btnCancel, 7)
        Ui.RoundCorners(btnSave, 7)
        If IsEditMode Then LoadStaff() Else txtEmployeeId.Text = DatabaseManager.GenerateNextPK("Employee", "EmployeeID", "EMP", 4)
    End Sub

    Private Sub LoadStaff()
        Try
            Dim row = DatabaseManager.GetSingularRowData("Employee", {"EmployeeID", "EmployeeRole", "EmployeeDepartment", "EmployeeIC", "EmployeeDOB", "EmployeeLName", "EmployeeFName", "EmployeeStartDate", "EmployeeKPI", "EmployeeAddress", "EmployeeStatus", "EmployeePhone", "EmployeeEmail"}, "EmployeeID='" & EmployeeID.Replace("'", "''") & "'")
            If row Is Nothing Then Return
            Dim data = row.ToDictionary(Function(v) v.column, Function(v) v.value, StringComparer.OrdinalIgnoreCase)
            txtEmployeeId.Text = data("EmployeeID")
            txtFirstName.Text = data("EmployeeFName")
            txtLastName.Text = data("EmployeeLName")
            txtIC.Text = data("EmployeeIC")
            txtPhone.Text = data("EmployeePhone")
            txtEmail.Text = data("EmployeeEmail")
            txtAddress.Text = data("EmployeeAddress")
            txtKpi.Text = data("EmployeeKPI")
            If cboRole.Items.Contains(data("EmployeeRole")) Then cboRole.SelectedItem = data("EmployeeRole")
            If cboDepartment.Items.Contains(data("EmployeeDepartment")) Then cboDepartment.SelectedItem = data("EmployeeDepartment")
            If cboStatus.Items.Contains(data("EmployeeStatus")) Then cboStatus.SelectedItem = data("EmployeeStatus")
            dtpBirth.Value = DateTime.Parse(data("EmployeeDOB"))
            dtpStart.Value = DateTime.Parse(data("EmployeeStartDate"))

            Dim compensation = DatabaseManager.GetSingularRowData("EmployeeCompensation", {"StartHour", "EndHour", "NormalRate", "OvertimeRate"}, "EmployeeID='" & EmployeeID.Replace("'", "''") & "'")
            If compensation IsNot Nothing Then
                Dim comp = compensation.ToDictionary(Function(v) v.column, Function(v) v.value, StringComparer.OrdinalIgnoreCase)
                txtNormalRate.Text = comp("NormalRate")
                txtOvertimeRate.Text = comp("OvertimeRate")
                dtpStartHour.Value = Date.Today.Add(TimeSpan.Parse(comp("StartHour")))
                dtpEndHour.Value = Date.Today.Add(TimeSpan.Parse(comp("EndHour")))
            End If
            pnlUsername.Visible = False
            pnlPassword.Visible = False
        Catch ex As Exception
            MessageBox.Show("Unable to load staff: " & ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub btnSave_Click(sender As Object, e As EventArgs) Handles btnSave.Click
        If String.IsNullOrWhiteSpace(txtFirstName.Text) OrElse String.IsNullOrWhiteSpace(txtLastName.Text) OrElse
           String.IsNullOrWhiteSpace(txtIC.Text) OrElse String.IsNullOrWhiteSpace(txtPhone.Text) OrElse
           (Not IsEditMode AndAlso (String.IsNullOrWhiteSpace(txtUsername.Text) OrElse String.IsNullOrWhiteSpace(txtPassword.Text))) OrElse
           String.IsNullOrWhiteSpace(txtNormalRate.Text) OrElse String.IsNullOrWhiteSpace(txtOvertimeRate.Text) Then
            MessageBox.Show("Complete the required staff, account and wage fields.", "Incomplete Information", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Try
            Dim normalRate As Decimal
            Dim overtimeRate As Decimal
            If Not Decimal.TryParse(txtNormalRate.Text, normalRate) OrElse Not Decimal.TryParse(txtOvertimeRate.Text, overtimeRate) Then
                MessageBox.Show("Enter valid wage amounts.", "Incomplete Information", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Return
            End If

            Dim employeeId = If(IsEditMode, txtEmployeeId.Text.Trim(), DatabaseManager.GenerateNextPK("Employee", "EmployeeID", "EMP", 4))
            Dim status = If(cboStatus.SelectedItem?.ToString().ToLowerInvariant(), "full-time")
            If status = "active" Then status = "full-time"
            Dim employeeValues As New List(Of (column As String, value As String)) From {
                ("EmployeeID", employeeId), ("EmployeeRole", If(cboRole.SelectedItem?.ToString(), "Staff")),
                ("EmployeeDepartment", If(cboDepartment.SelectedItem?.ToString(), "General")),
                ("EmployeeIC", txtIC.Text.Trim()), ("EmployeeDOB", dtpBirth.Value.ToString("yyyy-MM-dd")),
                ("EmployeeLName", txtLastName.Text.Trim()), ("EmployeeFName", txtFirstName.Text.Trim()),
                ("EmployeeStartDate", dtpStart.Value.ToString("yyyy-MM-dd")),
                ("EmployeeKPI", txtKpi.Text.Trim()), ("EmployeeAddress", txtAddress.Text.Trim()),
                ("EmployeeStatus", status), ("EmployeePhone", txtPhone.Text.Trim()),
                ("EmployeeEmail", txtEmail.Text.Trim())}
            Dim compensationValues As New List(Of (column As String, value As String)) From {
                ("EmployeeID", employeeId), ("StartHour", dtpStartHour.Value.ToString("HH:mm:ss", Globalization.CultureInfo.InvariantCulture)), ("EndHour", dtpEndHour.Value.ToString("HH:mm:ss", Globalization.CultureInfo.InvariantCulture)),
                ("NormalRate", normalRate.ToString("0.00", Globalization.CultureInfo.InvariantCulture)),
                ("NormalLength", (dtpEndHour.Value.TimeOfDay - dtpStartHour.Value.TimeOfDay).ToString("c", Globalization.CultureInfo.InvariantCulture)),
                ("OvertimeRate", overtimeRate.ToString("0.00", Globalization.CultureInfo.InvariantCulture))}
            Dim authValues As List(Of (column As String, value As String)) = Nothing
            If Not IsEditMode Then
                authValues = New List(Of (column As String, value As String)) From {
                    ("EmployeeID", employeeId), ("Username", txtUsername.Text.Trim()),
                    ("Password", HashPasswordSHA256(txtPassword.Text))}
            End If
            DatabaseManager.SaveStaff(employeeValues, compensationValues, authValues, employeeId, IsEditMode)
            MessageBox.Show("Staff added successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Ui.GoToPage(Me, New StaffTrackerForm())
        Catch ex As Exception
            MessageBox.Show("Unable to save staff: " & ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Shared Function HashPasswordSHA256(password As String) As String
        Using sha = SHA256.Create()
            Dim bytes = sha.ComputeHash(Encoding.UTF8.GetBytes(password))
            Return Convert.ToHexString(bytes)
        End Using
    End Function

    Private Sub btnCancel_Click(sender As Object, e As EventArgs) Handles btnCancel.Click
        Ui.GoToPage(Me, New StaffTrackerForm())
    End Sub

    Private Sub cboDepartment_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cboDepartment.SelectedIndexChanged

    End Sub
End Class
