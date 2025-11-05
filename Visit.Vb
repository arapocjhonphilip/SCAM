Imports MySql.Data.MySqlClient

Public Class Visit
    Dim db As New DbConn()
    Private Sub LoadData()
        Try
            Dim conn As MySqlConnection = db.GetConnection()
            If conn.State = ConnectionState.Open Then conn.Close()
            conn.Open()
            Dim query As String = "SELECT PatientName, Date, Time FROM `visit`"
            Using cmd As New MySqlCommand(query, conn)
                Using adapter As New MySqlDataAdapter(cmd)
                    Dim table As New DataTable()
                    adapter.Fill(table)
                    DataGridView1.DataSource = table
                End Using
            End Using

            With DataGridView1
                .SelectionMode = DataGridViewSelectionMode.FullRowSelect
                .Columns(0).HeaderText = "Patient Name"
                .Columns(1).HeaderText = "Date"
                .Columns(2).HeaderText = "Time"

                .Columns(0).Width = 200
                .Columns(1).Width = 150
                .Columns(2).Width = 150
            End With
        Catch ex As Exception
            MessageBox.Show("❌ Failed to load data: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)

        End Try
    End Sub
    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Dim conn As MySqlConnection = db.GetConnection()
        Try
            If conn.State = ConnectionState.Open Then conn.Close()
            conn.Open()

            ' ✅ Step 1: Validate inputs
            If String.IsNullOrWhiteSpace(txtPatientName.Text) Then
                MessageBox.Show("⚠ Please enter the patient's name.", "Missing Data", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Exit Sub
            End If

            ' ✅ Step 2: Check if record already exists (duplicate)
            Dim checkQuery As String = "SELECT COUNT(*) FROM `visit`
                                WHERE PatientName = @PatientName AND Date = @Date AND Time = @Time"

            Using checkCmd As New MySqlCommand(checkQuery, conn)
                checkCmd.Parameters.AddWithValue("@PatientName", txtPatientName.Text.Trim())
                checkCmd.Parameters.AddWithValue("@Date", DateTimePicker1.Value.ToString("yyyy-MM-dd"))
                checkCmd.Parameters.AddWithValue("@Time", DateTimePicker2.Value.ToString("HH:mm:ss"))

                Dim exists As Integer = Convert.ToInt32(checkCmd.ExecuteScalar())
                If exists > 0 Then
                    MessageBox.Show("⚠ This visit record already exists.", "Duplicate Record", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                    Exit Sub
                End If
            End Using

            ' ✅ Step 3: Insert the new visit record
            Dim insertQuery As String = "INSERT INTO `visit` (PatientName, Date, Time) 
                                 VALUES (@PatientName, @Date, @Time)"

            Using cmd As New MySqlCommand(insertQuery, conn)
                cmd.Parameters.AddWithValue("@PatientName", txtPatientName.Text.Trim())
                cmd.Parameters.AddWithValue("@Date", DateTimePicker1.Value.ToString("yyyy-MM-dd"))
                cmd.Parameters.AddWithValue("@Time", DateTimePicker2.Value.ToString("HH:mm:ss"))
                cmd.ExecuteNonQuery()
            End Using

            MessageBox.Show("✅ Visit saved successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)

            ' ✅ Step 4: Refresh DataGridView
            LoadData()

        Catch ex As Exception
            MessageBox.Show("❌ An error occurred: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Finally
            If conn.State = ConnectionState.Open Then conn.Close()
        End Try
    End Sub
    Private Sub LoadVisitData()
        Dim conn As MySqlConnection = db.GetConnection()
        Try
            If conn.State = ConnectionState.Open Then conn.Close()
            conn.Open()

            Dim query As String = "SELECT  PatientName, Date, Time FROM visit"
            Using cmd As New MySqlCommand(query, conn)
                Using adapter As New MySqlDataAdapter(cmd)
                    Dim table As New DataTable()
                    adapter.Fill(table)
                    DataGridView1.DataSource = table ' Make sure your DataGridView name is dgvVisit
                End Using
            End Using

        Catch ex As Exception
            MessageBox.Show("❌ Failed to load visit data: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Finally
            conn.Close()
        End Try
    End Sub

    Private Sub Visit_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        LoadData()
    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        Form2.Show()
        Me.Hide()
    End Sub

    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click
        SelectPatient.Show()
        Me.Hide()
    End Sub
End Class