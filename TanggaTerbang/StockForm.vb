Imports Microsoft.Data.SqlClient

Public Class StockForm

    Private Sub StockForm_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Ui.SetupSidebar(Me)
        Ui.RoundCorners(btnNew, 7)
        Ui.DrawCard(pnlSearch)
        pic4.Image = Ui.Glyph(Me, &HE721, Color.FromArgb(95, 103, 117))
        Ui.SetIcon(btnRefresh, &HE72C, Color.FromArgb(27, 36, 48))
        Ui.DrawCard(pnlGrid)
        Ui.StyleGrid(dgvStock, 46, 54, 3)
        LoadInventory()
    End Sub

    Private Sub LoadInventory(Optional keyword As String = "")
        dgvStock.Rows.Clear()
        Try
            Using conn As New SqlConnection(DatabaseManager.ConnStr)
                conn.Open()
                Dim sql = "SELECT PartId, PartName, PartCostUnit, PartQuantity FROM dbo.Inventory"
                If Not String.IsNullOrWhiteSpace(keyword) Then sql &= " WHERE PartName LIKE @keyword OR PartId LIKE @keyword"
                sql &= " ORDER BY PartName"
                Using cmd As New SqlCommand(sql, conn)
                    cmd.Parameters.AddWithValue("@keyword", "%" & keyword.Replace("'", "''") & "%")
                    Using reader = cmd.ExecuteReader()
                        While reader.Read()
                            Dim quantity = CInt(reader("PartQuantity"))
                            Dim partId = reader("PartId").ToString()
                            Dim status = If(quantity <= 10, "Low Stock", "In Stock")
                            Dim rowIndex = dgvStock.Rows.Add(reader("PartName").ToString(),
                                              "RM " & Convert.ToDecimal(reader("PartCostUnit")).ToString("N2"),
                                              quantity & " units", status)
                            dgvStock.Rows(rowIndex).Tag = partId
                        End While
                    End Using
                End Using
            End Using
        Catch ex As Exception
            MessageBox.Show("Unable to load inventory: " & ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
        dgvStock.ClearSelection()
    End Sub

    Private Sub txtSearch_TextChanged(sender As Object, e As EventArgs) Handles txtSearch.TextChanged
        LoadInventory(txtSearch.Text.Trim())
    End Sub

    Private Sub btnRefresh_Click(sender As Object, e As EventArgs) Handles btnRefresh.Click
        txtSearch.Clear()
        LoadInventory()
    End Sub

    Private Sub dgvStock_CellDoubleClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvStock.CellDoubleClick
        If e.RowIndex < 0 Then Return
        Ui.GoToPage(Me, New NewItemForm With {.IsEditMode = True, .ItemID = CStr(dgvStock.Rows(e.RowIndex).Tag)})
    End Sub

    Private Sub btnNew_Click(sender As Object, e As EventArgs) Handles btnNew.Click
        Ui.GoToPage(Me, New NewItemForm())
    End Sub

End Class
