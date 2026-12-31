Public Class NewJobForm
    Public IsEditMode As Boolean
    Public JobID As String

    Private existingStartDate As String
    Private existingCost As String = "0"
    Private existingPrice As String = "0"
    Private existingChanges As String = "0"

    Private Sub NewJobForm_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Ui.SetupSidebar(Me)
        Ui.DrawCard(pnlForm)
        Ui.DrawCard(pnlCustomer)
        Ui.DrawCard(pnlPlate)
        Ui.DrawCard(pnlContact)
        Ui.DrawCard(pnlVehicle)
        Ui.DrawCard(pnlReview)
        Ui.DrawCard(pnlDone)
        Ui.DrawCard(pnlNotes)
        Ui.DrawCard(pnlMechanic)
        cboMechanic.SelectedIndex = 0
        Ui.DrawCard(pnlStatus)
        cboStatus.SelectedIndex = 0
        Ui.RoundCorners(btnCancel, 7)
        Ui.RoundCorners(btnSave, 7)
        If IsEditMode Then LoadJob()
    End Sub

    Private Sub LoadJob()
        Try
            Dim row = DatabaseManager.GetRowByKey("Job", {"JobID", "CarPlate", "Preliminary", "PostMortem", "Status", "StartDate", "CustomerName", "Cost", "Price", "Changes"}, "JobID", JobID)
            If row Is Nothing OrElse row.Count = 0 Then
                MessageBox.Show("The selected job could not be found.", "Job Not Found", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Return
            End If
            Dim data = row.ToDictionary(Function(v) v.column, Function(v) v.value, StringComparer.OrdinalIgnoreCase)
            txtCustomer.Text = data("CustomerName")
            txtPlate.Text = data("CarPlate")
            txtReview.Text = data("Preliminary")
            txtDone.Text = data("PostMortem")
            Dim startDate As Date
            existingStartDate = If(Date.TryParse(data("StartDate"), startDate),
                                   startDate.ToString("yyyy-MM-dd", Globalization.CultureInfo.InvariantCulture),
                                   data("StartDate"))
            existingCost = If(String.IsNullOrWhiteSpace(data("Cost")), "0", data("Cost"))
            existingPrice = If(String.IsNullOrWhiteSpace(data("Price")), "0", data("Price"))
            existingChanges = If(String.IsNullOrWhiteSpace(data("Changes")), "0", data("Changes"))
            Dim status = data("Status")
            If status = "In-Progress" Then status = "In Progress"
            If status = "Completed" Then status = "Done"
            If cboStatus.Items.Contains(status) Then cboStatus.SelectedItem = status
        Catch ex As Exception
            MessageBox.Show("Unable to load job: " & ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub btnSave_Click(sender As Object, e As EventArgs) Handles btnSave.Click
        If String.IsNullOrWhiteSpace(txtCustomer.Text) OrElse String.IsNullOrWhiteSpace(txtPlate.Text) Then
            MessageBox.Show("Customer name and vehicle plate are required.", "Incomplete Information", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Try
            Dim jobId As String = If(IsEditMode, Me.JobID?.Trim(), DatabaseManager.GenerateNextPK("Job", "JobID", "JOB", 4))
            If IsEditMode AndAlso String.IsNullOrWhiteSpace(jobId) Then
                Throw New InvalidOperationException("The selected job has no valid Job ID.")
            End If
            Dim status = If(cboStatus.SelectedItem?.ToString(), "Pending")
            If status = "In Progress" Then status = "In-Progress"
            If status = "Done" Then status = "Completed"
            Dim values As New List(Of (column As String, value As String)) From {
                ("JobID", jobId), ("CarPlate", txtPlate.Text.Trim()),
                ("Preliminary", txtReview.Text.Trim()), ("PostMortem", txtDone.Text.Trim()),
                ("Status", status), ("StartDate", If(IsEditMode AndAlso Not String.IsNullOrWhiteSpace(existingStartDate), existingStartDate, Date.Today.ToString("yyyy-MM-dd"))),
                ("CustomerName", txtCustomer.Text.Trim()), ("Cost", existingCost), ("Price", existingPrice), ("Changes", existingChanges)}
            If IsEditMode Then DatabaseManager.UpdateData("Job", values, "JobID", jobId)
            If Not IsEditMode Then DatabaseManager.InsertData("Job", values)
            MessageBox.Show(If(IsEditMode, "Job updated successfully!", "Job added successfully!"), "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Ui.GoToPage(Me, New JobListForm())
        Catch ex As Exception
            MessageBox.Show("Unable to save job: " & ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub btnCancel_Click(sender As Object, e As EventArgs) Handles btnCancel.Click
        Ui.GoToPage(Me, New JobListForm())
    End Sub

End Class
