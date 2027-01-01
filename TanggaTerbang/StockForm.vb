Imports System.Data

Public Class StockForm

    Private Const PageSize As Integer = 6
    Private currentPage As Integer

    Private Sub StockForm_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Ui.SetupSidebar(Me)
        Ui.SetIcon(btnEdit, &HE8FA, Color.FromArgb(27, 36, 48))
        Ui.RoundCorners(btnEdit, 7)
        Ui.RoundCorners(btnNew, 7)
        Ui.DrawCard(pnlSearch)
        pic4.Image = Ui.Glyph(Me, &HE721, Color.FromArgb(95, 103, 117))
        Ui.SetIcon(btnRefresh, &HE72C, Color.FromArgb(27, 36, 48))
        Ui.DrawCard(pnlGrid)
        Ui.StyleGrid(dgvStock, 46, 35, 3)
        Ui.RoundCorners(btnPrev, 7)
        Ui.RoundCorners(btnNext, 7)
        LoadInventory()
    End Sub

    Private Sub LoadInventory(Optional keyword As String = "")
        currentPage = 0
        dgvStock.Rows.Clear()
        Try
            For Each item As DataRow In DatabaseManager.GetInventoryList(keyword).Rows
                Dim quantity = CInt(item("PartQuantity"))
                Dim partId = item("PartId").ToString()
                Dim status = If(quantity <= 10, "Low Stock", "In Stock")
                Dim rowIndex = dgvStock.Rows.Add(item("PartName").ToString(),
                                  "RM " & Convert.ToDecimal(item("PartCostUnit")).ToString("N2"),
                                  quantity & " units", status)
                dgvStock.Rows(rowIndex).Tag = partId
            Next
        Catch ex As Exception
            MessageBox.Show("Unable to load inventory: " & ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
        lbl6.Text = $"({dgvStock.Rows.Count} items)"
        Ui.UpdateGridPage(dgvStock, lblPageInfo, btnPrev, btnNext, currentPage, PageSize, "items")
    End Sub

    Private Sub btnPrev_Click(sender As Object, e As EventArgs) Handles btnPrev.Click
        currentPage -= 1
        Ui.UpdateGridPage(dgvStock, lblPageInfo, btnPrev, btnNext, currentPage, PageSize, "items")
    End Sub

    Private Sub btnNext_Click(sender As Object, e As EventArgs) Handles btnNext.Click
        currentPage += 1
        Ui.UpdateGridPage(dgvStock, lblPageInfo, btnPrev, btnNext, currentPage, PageSize, "items")
    End Sub

    Private Sub txtSearch_TextChanged(sender As Object, e As EventArgs) Handles txtSearch.TextChanged
        LoadInventory(txtSearch.Text.Trim())
    End Sub

    Private Sub btnRefresh_Click(sender As Object, e As EventArgs) Handles btnRefresh.Click
        txtSearch.Clear()
        LoadInventory()
    End Sub

    Private Sub btnEdit_Click(sender As Object, e As EventArgs) Handles btnEdit.Click
        If dgvStock.SelectedRows.Count = 0 Then
            MessageBox.Show("Select an item to edit.", "No Item Selected", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Return
        End If
        Ui.GoToPage(Me, New NewItemForm With {.IsEditMode = True, .ItemID = CStr(dgvStock.SelectedRows(0).Tag)})
    End Sub

    Private Sub dgvStock_CellDoubleClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvStock.CellDoubleClick
        If e.RowIndex < 0 Then Return
        Ui.GoToPage(Me, New NewItemForm With {.IsEditMode = True, .ItemID = CStr(dgvStock.Rows(e.RowIndex).Tag)})
    End Sub

    Private Sub btnNew_Click(sender As Object, e As EventArgs) Handles btnNew.Click
        Ui.GoToPage(Me, New NewItemForm())
    End Sub

End Class
