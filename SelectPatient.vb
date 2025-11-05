Imports MySql.Data.MySqlClient

Public Class SelectPatient
    Dim db As New DbConn()

    Private Sub LoadData()
        Using conn As MySqlConnection = db.GetConnection()
            Try
                conn.Open()
                Dim query As String = "Select * From Patient"
                Dim cmd As New MySqlCommand(query, conn)
                Dim adapter As New MySqlDataAdapter(cmd)
                Dim table As New DataTable()
                adapter.Fill(table)
                DataGridView1.DataSource = table

            Catch ex As Exception
                MessageBox.Show("An error occurred: " & ex.Message)

            End Try
        End Using
        With DataGridView1
            .SelectionMode = DataGridViewSelectionMode.FullRowSelect
            .Columns(0).HeaderText = "Patient ID"
            .Columns(1).HeaderText = "PatientName"
            .Columns(2).HeaderText = "Contact Number"
            .Columns(3).HeaderText = "Address"

            .Columns(0).Width = 100
            .Columns(1).Width = 200
            .Columns(2).Width = 150
            .Columns(3).Width = 150
            .DefaultCellStyle.Font = New Font("Segoe UI", 10)
            .ColumnHeadersDefaultCellStyle.Font = New Font("Segoe UI", 10, FontStyle.Bold)
        End With


    End Sub

    Private Sub SelectPatient(row As DataGridViewRow)
        Dim PatientID As String = row.Cells("PatientID").Value.ToString()
        Dim PatientName As String = row.Cells("FullName").Value.ToString()
        Dim ContactNumber As String = row.Cells("Contact Number").Value.ToString()
        Dim Address As String = row.Cells("Address").Value.ToString()

        ' Transfer values to Reschedule form
        Appointment.txtPatientID.Text = PatientID.ToString()
        Appointment.txtPatientName.Text = PatientName.ToString()

        ' Close this form after selection
        Me.Close()
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        If DataGridView1.SelectedRows.Count > 0 Then
            Dim selectedRow As DataGridViewRow = DataGridView1.SelectedRows(0)
            SelectPatient(selectedRow)
            Appointment.Show()
            Me.Hide() ' Optional: hides current form
            ' Optional: hides current form
        Else
            MessageBox.Show("Please select a patient first.")
        End If
    End Sub
    Private Sub SelectPatient_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        LoadData()
    End Sub
End Class