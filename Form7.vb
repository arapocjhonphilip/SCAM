Public Class Form7
    Public Property SelectedRow As DataGridViewRow

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        If RdnDoctorAvailable.Checked Then
            Doctor.Show()
            Me.Hide()
        End If

        If RadioButton3.Checked Then
            Appointment.Show()
            Me.Hide()
        End If

        ' Show the DoctorSched form


        ' Optional: Hide this form so only DoctorSched is visible
        Me.Hide()

    End Sub

    Private Sub RadioButton1_CheckedChanged(sender As Object, e As EventArgs) Handles RdnDoctorAvailable.CheckedChanged

    End Sub
End Class