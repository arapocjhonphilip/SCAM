Imports MySql.Data.MySqlClient
Public Class Patient
    Dim db As New DbConn()
    Private Sub loadData()
        Using conn As MySqlConnection = db.GetConnection()
            Try
                conn.Open()
                Dim query As String = "SELECT * FROM Patient"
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
            .Columns(0).HeaderText = "PatientID"
            .Columns(1).HeaderText = "PatientName"
            .Columns(2).HeaderText = "Address"
            .Columns(3).HeaderText = "Contact Number"

            .Columns(0).Width = 100
            .Columns(1).Width = 200
            .Columns(2).Width = 200
            .Columns(3).Width = 200
            .DefaultCellStyle.Font = New Font("Segoe UI", 10)
            .ColumnHeadersDefaultCellStyle.Font = New Font("Segoe UI", 10, FontStyle.Bold)
        End With
    End Sub
    Private Sub DataGridView1_CellDoubleClick(sender As Object, e As DataGridViewCellEventArgs) Handles DataGridView1.CellDoubleClick
        Form7.Show()
    End Sub

    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click
        Form2.Show()
        Me.Hide()
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Dim conn As MySqlConnection = db.GetConnection()

        Try
            ' ✅ Step 1: Validate Inputs
            If String.IsNullOrWhiteSpace(txtPatientName.Text) OrElse
               String.IsNullOrWhiteSpace(txtADDRESS.Text) OrElse
               String.IsNullOrWhiteSpace(txtContactNumber.Text) Then

                MessageBox.Show("Please fill in all fields.", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Return
            End If

            conn.Open()

            ' ✅ Step 2: Duplication Check (Patient with same FullName + ContactNumber)
            Dim checkQuery As String = "SELECT COUNT(*) FROM Patient WHERE LOWER(FullName) = LOWER(@FullName)"
            Using checkCmd As New MySqlCommand(checkQuery, conn)
                checkCmd.Parameters.AddWithValue("@FullName", txtPatientName.Text.Trim())

                Dim exist As Integer = Convert.ToInt32(checkCmd.ExecuteScalar())

                If exist > 0 Then
                    MessageBox.Show("⚠ This patient already exists.", "Duplicate Entry", MessageBoxButtons.OK, MessageBoxIcon.Error)
                    Exit Sub ' ✅ stop here (no confirmation will show)
                End If
            End Using

            ' ✅ Step 3: Insert new patient record (only runs if not duplicate)
            Dim insertQuery As String = "INSERT INTO Patient (FullName, Address, ContactNumber) VALUES (@FullName, @Address, @ContactNumber)"
            Using cmd As New MySqlCommand(insertQuery, conn)
                cmd.Parameters.AddWithValue("@FullName", txtPatientName.Text.Trim())
                cmd.Parameters.AddWithValue("@Address", txtADDRESS.Text.Trim())
                cmd.Parameters.AddWithValue("@ContactNumber", txtContactNumber.Text.Trim())

                Dim rowsAffected As Integer = cmd.ExecuteNonQuery()

                If rowsAffected > 0 Then
                    ' ✅ Get the newly inserted PatientID
                    Dim newPatientID As Integer = CInt(cmd.LastInsertedId)

                    ' ✅ Ask user if they want to book appointment only AFTER successful insert
                    Dim result As DialogResult = MessageBox.Show(
                        "✅ Patient added successfully!" & vbCrLf &
                        "Would you like to book an appointment for this patient: " & txtPatientName.Text & "?",
                        "Patient Added",
                        MessageBoxButtons.YesNo,
                        MessageBoxIcon.Question
                    )

                    If result = DialogResult.Yes Then
                        Appointment.txtPatientID.Text = newPatientID.ToString()
                        Appointment.txtPatientName.Text = txtPatientName.Text
                        Me.Hide()
                        Appointment.Show()
                    End If

                    loadData()
                Else
                    MessageBox.Show("❌ Failed to add patient.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                End If
            End Using

        Catch ex As Exception
            MessageBox.Show("An error occurred: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Finally
            conn.Close()
        End Try


    End Sub

    Private Sub Form4_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        loadData()
    End Sub

    Private Sub TextBox1_TextChanged(sender As Object, e As EventArgs) Handles TextBox1.TextChanged
        Dim conn As MySqlConnection = db.GetConnection()

        Try
            conn.Open()
            Dim query As String = "SELECT * FROM Patient WHERE PatientName LIKE @search OR PatientID LIKE @search OR ContactNumber LIKE @search"
            Dim cmd As New MySqlCommand(query, conn)
            cmd.Parameters.AddWithValue("@search", "%" & TextBox1.Text & "%")
            Dim adapter As New MySqlDataAdapter(cmd)
            Dim table As New DataTable()
            adapter.Fill(table)
            DataGridView1.DataSource = table
        Catch ex As Exception
            MessageBox.Show("An error occurred: " & ex.Message)
        Finally
            conn.Close()
        End Try
    End Sub
End Class