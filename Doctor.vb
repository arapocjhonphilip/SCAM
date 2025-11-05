Imports System.ComponentModel
Imports MySql.Data.MySqlClient
Imports Mysqlx.Crud
Public Class Doctor

    Dim db As New DbConn()
    Private Sub Doctor_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ' ✅ Keep your original DataGridView column setup
        dgv1Doctorsection.Columns.Add("colLicenseID", "License ID")
        dgv1Doctorsection.Columns.Add("colFullname", "Full Name")
        dgv1Doctorsection.Columns.Add("colSpecialization", "Specialization")
        dgv1Doctorsection.Columns.Add("colContact", "Contact Number")

        dgvSchedule.Columns.Add("colLicenseID", "License ID")
        dgvSchedule.Columns.Add("colDoctorname", "Doctor Name")
        dgvSchedule.Columns.Add("colDay", "Day")
        dgvSchedule.Columns.Add("colStart", "Start Time")
        dgvSchedule.Columns.Add("colEnd", "End Time")

        ' ✅ Load doctor data from the database
        LoadDoctorData()
        LoadDoctorSchedule()
    End Sub

    Private Sub LoadDoctorSchedule()
        LoadDoctorData()
        LoadDoctorSchedule("", "")
    End Sub

    Private Sub LoadDoctorData()
        Dim conn As MySqlConnection = db.GetConnection()
        Try
            Dim query As String = "SELECT LicenseID, FullName, Specialization, ContactNumber FROM Doctor"
            Dim cmd As New MySqlCommand(query, conn)

            conn.Open()
            Dim reader As MySqlDataReader = cmd.ExecuteReader()

            dgv1Doctorsection.Rows.Clear()
            While reader.Read()
                dgv1Doctorsection.Rows.Add(reader("LicenseID").ToString(),
                                           reader("FullName").ToString(),
                                           reader("Specialization").ToString(),
                                           reader("ContactNumber").ToString())
            End While
            reader.Close()
        Catch ex As Exception
            MessageBox.Show("❌ Error loading doctor data: " & ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Finally
            If conn.State = ConnectionState.Open Then conn.Close()
        End Try
    End Sub

    Private Sub LoadDoctorSchedule(v As String, v1 As String)
        Dim conn As MySqlConnection = db.GetConnection()
        Try
            Dim query As String = "SELECT LicenseID, Doctorname , Day, StartTime, EndTime FROM DoctorSchedule"
            Dim cmd As New MySqlCommand(query, conn)

            conn.Open()
            Dim reader As MySqlDataReader = cmd.ExecuteReader()

            dgvSchedule.Rows.Clear()
            While reader.Read()
                dgvSchedule.Rows.Add(reader("LicenseID").ToString(),
                                     reader("Doctorname").ToString(),
                                     reader("Day").ToString(),
                                     reader("StartTime").ToString(),
                                     reader("EndTime").ToString())
            End While
            reader.Close()
        Catch ex As Exception
            MessageBox.Show("❌ Error loading schedule data: " & ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Finally
            If conn.State = ConnectionState.Open Then conn.Close()
        End Try
    End Sub

    Private Sub btnAdd_Click(sender As Object, e As EventArgs) Handles btnAdd.Click
        Dim conn As MySqlConnection = db.GetConnection()
        Dim selectedLicenseID As String = txtLicense.Text.Trim()
        Dim doctorName As String = txtDoctorName.Text.Trim()
        Dim day As String = cmbDay.Text.Trim()
        Dim startTime As TimeSpan = DateTimePicker1.Value.TimeOfDay
        Dim endTime As TimeSpan = DateTimePicker2.Value.TimeOfDay

        Try
            ' ✅ Basic Validation
            If String.IsNullOrWhiteSpace(selectedLicenseID) OrElse
               String.IsNullOrWhiteSpace(doctorName) OrElse
               String.IsNullOrWhiteSpace(day) Then
                MessageBox.Show("⚠ Please fill in all required fields.", "Missing Information", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Exit Sub
            End If

            ' ✅ Check for duplicate/overlapping schedule
            Dim checkQuery As String = "
        SELECT COUNT(*) 
        FROM DoctorSchedule
        WHERE LicenseID = @LicenseID
          AND Day = @Day
          AND (
                (StartTime < @EndTime) AND 
                (EndTime > @StartTime)
              )"

            Using checkCmd As New MySqlCommand(checkQuery, conn)
                checkCmd.Parameters.AddWithValue("@LicenseID", selectedLicenseID)
                checkCmd.Parameters.AddWithValue("@DoctorName", doctorName)
                checkCmd.Parameters.AddWithValue("@Day", day)
                checkCmd.Parameters.AddWithValue("@StartTime", startTime.ToString()) ' ✅ Convert to string
                checkCmd.Parameters.AddWithValue("@EndTime", endTime.ToString())     ' ✅ Convert to string

                If conn.State = ConnectionState.Open Then conn.Close()
                conn.Open()

                Dim count As Integer = Convert.ToInt32(checkCmd.ExecuteScalar())

                If count > 0 Then
                    MessageBox.Show("⚠ This schedule already exists or overlaps with an existing schedule.", "Duplicate Schedule Found", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                    conn.Close()
                    Exit Sub
                End If

                conn.Close()
            End Using

            ' ✅ Insert new schedule
            Dim insertQuery As String = "
        INSERT INTO DoctorSchedule (LicenseID, DoctorName, Day, StartTime, EndTime)
        VALUES (@LicenseID, @DoctorName, @Day, @StartTime, @EndTime)"

            Using insertCmd As New MySqlCommand(insertQuery, conn)
                insertCmd.Parameters.AddWithValue("@LicenseID", selectedLicenseID)
                insertCmd.Parameters.AddWithValue("@DoctorName", doctorName)
                insertCmd.Parameters.AddWithValue("@Day", day)
                insertCmd.Parameters.AddWithValue("@StartTime", startTime.ToString())
                insertCmd.Parameters.AddWithValue("@EndTime", endTime.ToString())

                If conn.State = ConnectionState.Closed Then conn.Open()
                insertCmd.ExecuteNonQuery()
                conn.Close()
            End Using

            MessageBox.Show("✅ Schedule successfully added!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)
            LoadDoctorSchedule()

        Catch ex As Exception
            MessageBox.Show("❌ An error occurred: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Finally
            If conn.State = ConnectionState.Open Then conn.Close()
        End Try





    End Sub


    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Dim conn As MySqlConnection = db.GetConnection()
        Try
            ' ✅ Step 1: Validate input fields
            If String.IsNullOrWhiteSpace(txtFullname.Text) OrElse
               String.IsNullOrWhiteSpace(txtLicenseID.Text) OrElse
               String.IsNullOrWhiteSpace(txtSpecialization.Text) Then

                MessageBox.Show("⚠ Please fill in all required fields (Full Name, License ID, and Specialization).", "Missing Information", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Exit Sub
            End If

            ' ✅ Step 2: Check for duplicate doctor
            Dim checkQuery As String = "SELECT COUNT(*) FROM Doctor WHERE LicenseID = @LicenseID OR FullName = @FullName"
            Using checkCmd As New MySqlCommand(checkQuery, conn)
                checkCmd.Parameters.AddWithValue("@LicenseID", txtLicenseID.Text.Trim())
                checkCmd.Parameters.AddWithValue("@FullName", txtFullname.Text.Trim())

                conn.Open()
                Dim count As Integer = Convert.ToInt32(checkCmd.ExecuteScalar())

                If count > 0 Then
                    conn.Close()
                    MessageBox.Show("⚠ This doctor already exists. Please check the Doctor Schedule tab to view or edit their schedule.", "Duplicate Doctor Found", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                    Exit Sub
                End If
            End Using

            ' ✅ Step 3: Insert new doctor
            Dim insertQuery As String = "INSERT INTO Doctor (FullName, LicenseID, Specialization, ContactNumber) VALUES (@FullName, @LicenseID, @Specialization, @ContactNumber)"
            Using insertCmd As New MySqlCommand(insertQuery, conn)
                insertCmd.Parameters.AddWithValue("@FullName", txtFullname.Text.Trim())
                insertCmd.Parameters.AddWithValue("@LicenseID", txtLicenseID.Text.Trim())
                insertCmd.Parameters.AddWithValue("@Specialization", txtSpecialization.Text.Trim())
                insertCmd.Parameters.AddWithValue("@ContactNumber", txtContact.Text.Trim())

                If conn.State = ConnectionState.Closed Then conn.Open()
                insertCmd.ExecuteNonQuery()
            End Using

            conn.Close()
            MessageBox.Show("✅ Doctor successfully added!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)

            ' ✅ Step 4: Auto refresh doctor list
            LoadDoctorData()

            ' ✅ Step 5: Ask if user wants to add a schedule for this doctor
            Dim result As DialogResult = MessageBox.Show(
                "Would you like to add a schedule for this doctor now?",
                "Add Schedule",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            )

            If result = DialogResult.Yes Then
                ' ✅ Go to the Doctor Schedule tab
                Tabcontrol1.SelectedTab = TabPage2  ' ⬅️ Change "TabControl1" to your TabControl name
                ' ⬅️ Change "TabPage2" to your actual Doctor Schedule tab name

                ' (Optional) Prefill doctor info on schedule tab if you have these textboxes
                txtFullname.Text = txtFullname.Text
                txtLicenseID.Text = txtLicenseID.Text
            End If

        Catch ex As Exception
            MessageBox.Show("❌ An error occurred: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Finally
            If conn.State = ConnectionState.Open Then conn.Close()
        End Try




    End Sub




    Private Sub TextBox1_TextChanged(sender As Object, e As EventArgs) Handles TextBox1.TextChanged
        Dim filterText As String = TextBox1.Text.Trim().ToLower()

        For Each row As DataGridViewRow In dgv1Doctorsection.Rows
            If row.IsNewRow Then Continue For

            ' Safely get each cell value and convert to lowercase
            Dim licenseID As String = If(row.Cells("colLicenseID").Value, "").ToString().ToLower()
            Dim fullName As String = If(row.Cells("colFullname").Value, "").ToString().ToLower()
            Dim specialization As String = If(row.Cells("colSpecialization").Value, "").ToString().ToLower()

            ' ✅ Show row if it matches ANY of the 3 columns
            If licenseID.Contains(filterText) OrElse
               fullName.Contains(filterText) OrElse
               specialization.Contains(filterText) Then
                row.Visible = True
            Else
                row.Visible = False
            End If
        Next

    End Sub

    Private Sub Button3_Click(sender As Object, e As EventArgs)
        SelectDoctor.Show()
        Me.Hide()
    End Sub
    Private Sub LoadDoctorSchedule(licenseID As String)
        LoadDoctorData()
    End Sub

    Private Sub dgv1Doctorsection_CellContentDoubleClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgv1Doctorsection.CellContentDoubleClick
        ' Make sure a valid row is clicked
        'If e.RowIndex < 0 Then Exit Sub

        ' Ask for confirmation
        Dim result As DialogResult = MessageBox.Show("Do you want to schedule this doctor?", "Confirm Selection", MessageBoxButtons.YesNo, MessageBoxIcon.Question)

        If result = DialogResult.Yes Then
            ' Get the selected row
            Dim selectedRow As DataGridViewRow = dgv1Doctorsection.Rows(e.RowIndex)

            ' Fill the schedule form textboxes
            txtLicense.Text = selectedRow.Cells("colLicenseID").Value.ToString()  ' License ID
            txtDoctorName.Text = selectedRow.Cells("colFullname").Value.ToString() ' Doctor full name

            ' Optional: store LicenseID in a variable if you want
            ' selectedLicenseID = txtLicense.Text.Trim()

            ' Clear existing schedule in dgvSchedule
            dgvSchedule.Rows.Clear()

            ' Load the doctor's existing schedule (if any)
            LoadDoctorSchedule() ' You should have a function to load schedule for this doctor

            ' Switch to TabPage2 (doctor schedule tab)
            Tabcontrol1.SelectedTab = TabPage2


        End If
    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        Form2.Show()
        Me.Hide()
    End Sub

    Private Sub Button3_Click_1(sender As Object, e As EventArgs) Handles Button3.Click
        Form2.Show()
        Me.Hide()
    End Sub
End Class

