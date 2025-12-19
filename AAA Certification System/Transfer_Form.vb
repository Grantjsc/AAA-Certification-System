Public Class Transfer_Form
    Private Sub Transfer_Form_Load(sender As Object, e As EventArgs) Handles Me.Load
        Loading_Form.Show()
        Loading_Form.Refresh()

        Show_ReCertification()
        Count_Transfer_Employee()

        Loading_Form.Close()
        MsgBox("Please click on the employee name to enable it to take Re-Certification", MsgBoxStyle.Information)


        For Each col As DataGridViewColumn In DataGridView1.Columns
            col.SortMode = DataGridViewColumnSortMode.NotSortable
        Next
    End Sub

    Private Sub cboValueStream_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cboValueStream.SelectedIndexChanged
        If cboValueStream.Text = "ALL" Then
            Loading_Form.Show()
            Loading_Form.Refresh()

            Show_ReCertification()
            Count_Transfer_Employee()

            Loading_Form.Close()
        Else
            Loading_Form.Show()
            Loading_Form.Refresh()

            Show_ReCertification_ValueStream()
            Count_Transfer_Employee_Dept()

            Loading_Form.Close()
        End If
    End Sub

    Private Sub DataGridView1_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles DataGridView1.CellClick
        Get_ReCertification_Data()
    End Sub

End Class