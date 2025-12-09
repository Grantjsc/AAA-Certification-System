Public Class Form1
    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Bounds = Screen.PrimaryScreen.WorkingArea
        'WindowState = FormWindowState.Maximized
        Load_Login()
        'Load_MainForm()
        'SettingsToolStripMenuItem.Visible = False'
    End Sub

    Private Sub SettingsToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles SettingsToolStripMenuItem.Click
        PassEditPath_Form.ShowDialog()
    End Sub

    Private Sub ListOfExamRetaToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles ListOfExamRetaToolStripMenuItem.Click
        Load_ExamRetaker()
    End Sub

    Private Sub Form1_FormClosing(sender As Object, e As FormClosingEventArgs) Handles MyBase.FormClosing
        PreventUserClosing(e)
    End Sub
End Class
