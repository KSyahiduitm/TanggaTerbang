Imports System.Data

Public Class JobListForm

    Private Const PageSize As Integer = 6
    Private currentPage As Integer

    Private Sub JobListForm_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Ui.SetupSidebar(Me)
        Ui.SetIcon(btnEdit, &HE8FA, Color.FromArgb(27, 36, 48))
        Ui.RoundCorners(btnNew, 7)
        Ui.RoundCorners(btnEdit, 7)
        Ui.DrawCard(pnlSearch)
        pic4.Image = Ui.Glyph(Me, &HE721, Color.FromArgb(95, 103, 117))
        Ui.SetIcon(btnRefresh, &HE72C, Color.FromArgb(27, 36, 48))
        Ui.DrawCard(pnlGrid)
        Ui.StyleGrid(dgvJobs, 46, 46, 3)
        LoadJobs()
        Ui.RoundCorners(btnPrev, 7)
        Ui.RoundCorners(btnNext, 7)
    End Sub

    Private Sub LoadJobs(Optional keyword As String = "")
        currentPage = 0
        dgvJobs.Rows.Clear()
        Try
            For Each job As DataRow In DatabaseManager.GetJobList(keyword).Rows
                Dim status = job("Status").ToString().Replace("In-Progress", "In Progress").Replace("Completed", "Done")
                Dim rowIndex = dgvJobs.Rows.Add(job("JobID").ToString(),
                                 job("CustomerName").ToString() & " (" & job("CarPlate").ToString() & ")",
                                 If(job.IsNull("Preliminary"), "", job("Preliminary").ToString()), status)
                dgvJobs.Rows(rowIndex).Tag = job("JobID").ToString()
            Next
        Catch ex As Exception
            MessageBox.Show("Unable to load jobs: " & ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
        Ui.UpdateGridPage(dgvJobs, lbl5, btnPrev, btnNext, currentPage, PageSize, "jobs")
    End Sub

    Private Sub btnPrev_Click(sender As Object, e As EventArgs) Handles btnPrev.Click
        currentPage -= 1
        Ui.UpdateGridPage(dgvJobs, lbl5, btnPrev, btnNext, currentPage, PageSize, "jobs")
    End Sub

    Private Sub btnNext_Click(sender As Object, e As EventArgs) Handles btnNext.Click
        currentPage += 1
        Ui.UpdateGridPage(dgvJobs, lbl5, btnPrev, btnNext, currentPage, PageSize, "jobs")
    End Sub

    Private Sub txtSearch_TextChanged(sender As Object, e As EventArgs) Handles txtSearch.TextChanged
        LoadJobs(txtSearch.Text.Trim())
    End Sub

    Private Sub btnRefresh_Click(sender As Object, e As EventArgs) Handles btnRefresh.Click
        txtSearch.Clear()
        LoadJobs()
    End Sub

    Private Sub btnEdit_Click(sender As Object, e As EventArgs) Handles btnEdit.Click
        If dgvJobs.SelectedRows.Count = 0 Then
            MessageBox.Show("Select a job to edit.", "No Job Selected", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Return
        End If
        Ui.GoToPage(Me, New NewJobForm With {.IsEditMode = True, .JobID = CStr(dgvJobs.SelectedRows(0).Tag)})
    End Sub

    Private Sub dgvJobs_CellDoubleClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvJobs.CellDoubleClick
        If e.RowIndex < 0 Then Return
        Ui.GoToPage(Me, New NewJobForm With {.IsEditMode = True, .JobID = CStr(dgvJobs.Rows(e.RowIndex).Tag)})
    End Sub

    Private Sub btnNew_Click(sender As Object, e As EventArgs) Handles btnNew.Click
        Ui.GoToPage(Me, New NewJobForm())
    End Sub
End Class
