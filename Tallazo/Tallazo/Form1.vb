Public Class Form1
    Private Sub CheckBox1_CheckedChanged(sender As Object, e As EventArgs) Handles CheckBox1.CheckedChanged
        ComboBox1.Enabled = (Not CheckBox1.Checked)
    End Sub

    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles Me.Load
        ComboBox1.Items.AddRange(ResolutionHelper.GetResolutionsList(ResolutionHelper.GetBiggestScreenResolution()))

    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        EnumerarVentanas()
    End Sub
    Public Sub EnumerarVentanas()
        ComboBox2.Items.Clear()
        Dim ventanas = New GetWindowsOpened().EnumerarVentanas().ToArray()
        ComboBox2.Items.AddRange(ventanas)
        Clipboard.SetText(String.Join(Environment.NewLine, ventanas))
    End Sub

    Private Sub TabControl1_SelectedIndexChanged(sender As Object, e As EventArgs) Handles TabControl1.SelectedIndexChanged
        If TabControl1.SelectedIndex = 1 Then
            EnumerarVentanas()
        End If
    End Sub
End Class
