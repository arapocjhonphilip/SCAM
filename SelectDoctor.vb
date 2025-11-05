Imports System.ComponentModel
Imports System.Drawing.Text
Imports MySql.Data.MySqlClient
Public Class SelectDoctor

    Dim db As New DbConn()

    Private Sub LoadData()
        Using conn As MySqlConnection = db.GetConnection()
            Try
                conn.Open()
                Dim query As String = "SELECT * FROM Doctor"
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
            .Columns(0).HeaderText = "License ID"
            .Columns(1).HeaderText = "Fullname"
            .Columns(2).HeaderText = "Specialization"
            .Columns(3).HeaderText = "Contact Number"
            .Columns(0).Width = 100
            .Columns(1).Width = 200
            .Columns(2).Width = 200
            .Columns(3).Width = 200
            .DefaultCellStyle.Font = New Font("Segoe UI", 10)
            .ColumnHeadersDefaultCellStyle.Font = New Font("Segoe UI", 10, FontStyle.Bold)
        End With
    End Sub

    Private Sub SelectDoctor(row As DataGridViewRow)
        ' ✅ Get only the needed fields
        Dim DoctorFullName As String = row.Cells("FullName").Value?.ToString()
        Dim LicenseID As String = row.Cells("LicenseID").Value?.ToString()
        Dim Specialization As String = row.Cells("Specialization").Value?.ToString()

        ' ✅ Transfer only FullName and Specialization to Form5 and DoctorSched
        With Appointment
            .txtLicenseID.Text = DoctorFullName
            .txtSpecialization.Text = Specialization

            .Show()
            .BringToFront()

        End With




        ' ✅ Close current form after selection
        Me.Close()
    End Sub


    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Dim selectedRow As DataGridViewRow = DataGridView1.CurrentRow
        If selectedRow IsNot Nothing Then
            SelectDoctor(selectedRow)
        Else
            MessageBox.Show("Please select a doctor from the list.", "Selection Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End If
    End Sub
    Private Sub SelectDoctor_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        LoadData()
    End Sub
End Class