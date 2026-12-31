Imports Microsoft.Data.SqlClient

Public Class NewItemForm
    Public IsEditMode As Boolean
    Public ItemID As String

    Private Sub NewItemForm_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Ui.SetupSidebar(Me)
        Ui.DrawCard(pnlForm)
        Ui.DrawCard(pnlPartId)
        pic6.Image = Ui.Glyph(Me, &HE8EC, Color.FromArgb(95, 103, 117))
        Ui.DrawCard(pnlPartName)
        Ui.DrawCard(pnlDescription)
        Ui.DrawCard(pnlQuantity)
        Ui.DrawCard(pnlCost)
        Ui.DrawCard(pnlPrice)
        Ui.DrawCard(pnlSupplier)
        cboSupplier.SelectedIndex = 0
        Ui.DrawCard(pnlCategory)
        cboCategory.SelectedIndex = 0
        Ui.RoundCorners(btnCancel, 7)
        Ui.RoundCorners(btnSave, 7)

        If IsEditMode Then
            LoadItem()
        Else
            txtPartId.Text = DatabaseManager.GenerateNextPK("Inventory", "PartId", "PRT", 3)
        End If
    End Sub

    Private Sub LoadItem()
        Try
            Dim row = DatabaseManager.GetSingularRowData("Inventory", {"PartId", "PartName", "PartDescription", "PartQuantity", "PartCostUnit", "PartPriceUnit", "Supplier"}, "PartId='" & ItemID.Replace("'", "''") & "'")
            If row Is Nothing Then Return
            Dim data = row.ToDictionary(Function(v) v.column, Function(v) v.value, StringComparer.OrdinalIgnoreCase)
            txtPartId.Text = data("PartId")
            txtPartName.Text = data("PartName")
            txtDescription.Text = data("PartDescription")
            txtQuantity.Text = data("PartQuantity")
            txtCost.Text = data("PartCostUnit")
            txtPrice.Text = data("PartPriceUnit")
            If cboSupplier.Items.Contains(data("Supplier")) Then cboSupplier.SelectedItem = data("Supplier")
        Catch ex As Exception
            MessageBox.Show("Unable to load item: " & ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub btnSave_Click(sender As Object, e As EventArgs) Handles btnSave.Click
        Dim quantity As Integer
        Dim cost As Decimal
        Dim price As Decimal
        If String.IsNullOrWhiteSpace(txtPartName.Text) OrElse
           Not Integer.TryParse(txtQuantity.Text, quantity) OrElse quantity < 0 OrElse
           Not Decimal.TryParse(txtCost.Text, cost) OrElse cost < 0 OrElse
           Not Decimal.TryParse(txtPrice.Text, price) OrElse price < 0 Then
            MessageBox.Show("Enter a valid name, quantity, cost and price.", "Incomplete Information", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Try
            Dim itemId = If(IsEditMode, txtPartId.Text.Trim(), DatabaseManager.GenerateNextPK("Inventory", "PartId", "PRT", 3))
            Dim values As New List(Of (column As String, value As String)) From {
                ("PartId", itemId), ("PartName", txtPartName.Text.Trim()),
                ("PartDescription", txtDescription.Text.Trim()), ("PartQuantity", quantity.ToString()),
                ("PartCostUnit", cost.ToString("0.00", Globalization.CultureInfo.InvariantCulture)),
                ("PartPriceUnit", price.ToString("0.00", Globalization.CultureInfo.InvariantCulture)),
                ("Supplier", If(cboSupplier.SelectedItem?.ToString(), String.Empty))}
            If IsEditMode Then
                DatabaseManager.UpdateData("Inventory", values, "PartId", itemId)
            Else
                DatabaseManager.InsertData("Inventory", values)
            End If
            MessageBox.Show(If(IsEditMode, "Item updated successfully!", "Item added successfully!"), "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Ui.GoToPage(Me, New StockForm())
        Catch ex As Exception
            MessageBox.Show("Unable to save item: " & ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub btnCancel_Click(sender As Object, e As EventArgs) Handles btnCancel.Click
        Ui.GoToPage(Me, New StockForm())
    End Sub

End Class
