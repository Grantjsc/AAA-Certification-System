Public Class ExamRetaker_Form
    Private Sub ExamRetaker_Form_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Show_All_ExamRetaker()
        Count_All_ExamRetaker()
        For Each col As DataGridViewColumn In DataGridView1.Columns
            col.SortMode = DataGridViewColumnSortMode.NotSortable
        Next
    End Sub

    Private Sub cboVaLStream_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cboVaLStream.SelectedIndexChanged
        If cboVaLStream.Text = "ALL" Then
            Show_All_ExamRetaker()
            Count_All_ExamRetaker()
        Else
            Show_ExamRetaker_Via_ValueStream()
            Count_ExamRetaker_Dept()
        End If
    End Sub

    Private Sub btnClose_Click(sender As Object, e As EventArgs) Handles btnClose.Click
        Me.Close()
    End Sub
End Class