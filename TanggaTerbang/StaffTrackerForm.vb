Imports Microsoft.Data.SqlClient

Public Class StaffTrackerForm

    Private Const PageSize As Integer = 6
    Private currentPage As Integer

    Private Sub StaffTrackerForm_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Ui.SetupSidebar(Me)
        Ui.SetIcon(btnEdit, &HE8FA, Color.FromArgb(27, 36, 48))
        Ui.RoundCorners(btnNew, 7)
        Ui.DrawCard(pnlSearch)
        pic4.Image = Ui.Glyph(Me, &HE721, Color.FromArgb(95, 103, 117))
        Ui.SetIcon(btnRefresh, &HE72C, Color.FromArgb(27, 36, 48))
        Ui.DrawCard(pnlGrid)
        Ui.StyleGrid(dgvStaff, 53, 50, 4)
        Ui.RoundCorners(btnPrev, 7)
        Ui.RoundCorners(btnNext, 7)
        LoadStaff()
    End Sub

    Private Sub LoadStaff(Optional keyword As String = "")
        currentPage = 0
        dgvStaff.Rows.Clear()
        Try
            Using conn As New SqlConnection(DatabaseManager.ConnStr)
                conn.Open()
                Dim sql = "SELECT EmployeeID, EmployeeFName, EmployeeLName, EmployeeRole, EmployeeDepartment, EmployeeKPI, EmployeeStatus FROM dbo.Employee"
                If Not String.IsNullOrWhiteSpace(keyword) Then
                    sql &= " WHERE EmployeeID LIKE @keyword OR EmployeeFName LIKE @keyword OR EmployeeLName LIKE @keyword OR EmployeeRole LIKE @keyword"
                End If
                sql &= " ORDER BY EmployeeID"
                Using cmd As New SqlCommand(sql, conn)
                    cmd.Parameters.AddWithValue("@keyword", "%" & keyword.Replace("'", "''") & "%")
                    Using reader = cmd.ExecuteReader()
                        While reader.Read()
                            Dim rowIndex = dgvStaff.Rows.Add(reader("EmployeeID").ToString(),
                                              (reader("EmployeeFName").ToString() & " " & reader("EmployeeLName").ToString()).Trim(),
                                              reader("EmployeeRole").ToString(),
                                              If(String.IsNullOrWhiteSpace(reader("EmployeeKPI").ToString()), "-", reader("EmployeeKPI").ToString()),
                                              If(reader("EmployeeStatus").ToString() = "dismissed", "Inactive", "Active"))
                            dgvStaff.Rows(rowIndex).Tag = reader("EmployeeID").ToString()
                        End While
                    End Using
                End Using
            End Using
        Catch ex As Exception
            MessageBox.Show("Unable to load staff: " & ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
        Ui.UpdateGridPage(dgvStaff, lbl5, btnPrev, btnNext, currentPage, PageSize, "staff members")
    End Sub

    Private Sub btnPrev_Click(sender As Object, e As EventArgs) Handles btnPrev.Click
        currentPage -= 1
        Ui.UpdateGridPage(dgvStaff, lbl5, btnPrev, btnNext, currentPage, PageSize, "staff members")
    End Sub

    Private Sub btnNext_Click(sender As Object, e As EventArgs) Handles btnNext.Click
        currentPage += 1
        Ui.UpdateGridPage(dgvStaff, lbl5, btnPrev, btnNext, currentPage, PageSize, "staff members")
    End Sub

    Private Sub txtSearch_TextChanged(sender As Object, e As EventArgs) Handles txtSearch.TextChanged
        LoadStaff(txtSearch.Text.Trim())
    End Sub

    Private Sub btnRefresh_Click(sender As Object, e As EventArgs) Handles btnRefresh.Click
        txtSearch.Clear()
        LoadStaff()
    End Sub

    Private Sub btnEdit_Click(sender As Object, e As EventArgs) Handles btnEdit.Click
        If dgvStaff.SelectedRows.Count = 0 Then
            MessageBox.Show("Select a staff member to edit.", "No Staff Selected", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Return
        End If
        Ui.GoToPage(Me, New AddStaffForm With {.IsEditMode = True, .EmployeeID = CStr(dgvStaff.SelectedRows(0).Tag)})
    End Sub

    Private Sub dgvStaff_CellDoubleClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvStaff.CellDoubleClick
        If e.RowIndex >= 0 Then Ui.GoToPage(Me, New AddStaffForm With {.IsEditMode = True, .EmployeeID = CStr(dgvStaff.Rows(e.RowIndex).Tag)})
    End Sub

    Private Sub btnNew_Click(sender As Object, e As EventArgs) Handles btnNew.Click
        Ui.GoToPage(Me, New AddStaffForm())
    End Sub

End Class
