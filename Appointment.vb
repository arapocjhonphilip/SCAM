Imports System.CodeDom
Imports System.Diagnostics.Eventing.Reader
Imports System.Drawing.Text
Imports System.Linq.Expressions
Imports MySql.Data.MySqlClient
Imports Org.BouncyCastle.Asn1.Cms
Imports Org.BouncyCastle.Asn1.Utilities

Public Class Appointment
    Dim db As New DbConn()
    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Dim conn As MySqlConnection = db.GetConnection()

        Try
            conn.Open()

            ' ✅ Step 1: Look up the doctor's LicenseID using their FullName
            Dim getDoctorIdQuery As String = "SELECT LicenseID FROM Doctor WHERE FullName = @FullName LIMIT 1"
            Dim doctorId As Integer = -1

            Using getCmd As New MySqlCommand(getDoctorIdQuery, conn)
                ' ⚠ FIXED: Should reference the textbox for FullName, not LicenseID
                getCmd.Parameters.AddWithValue("@FullName", txtLicenseID.Text.Trim())  ' Corrected parameter name to @FullName

                Dim result = getCmd.ExecuteScalar()
                If result IsNot Nothing AndAlso Not IsDBNull(result) Then
                    doctorId = Convert.ToInt32(result)
                Else
                    MessageBox.Show("⚠ Doctor not found. Please ensure the full name is correct.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                    Exit Sub
                End If
            End Using

            ' ✅ Step 1.5: Validate required fields
            If String.IsNullOrWhiteSpace(txtPatientID.Text) OrElse
               String.IsNullOrWhiteSpace(txtReasonforvisit.Text) Then
                MessageBox.Show("⚠ Please complete all required fields.", "Missing Data", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Exit Sub
            End If

            ' ✅ Step 2: Check for duplicate appointment (same doctor and same patient only)
            Dim checkQuery As String =
                "SELECT COUNT(*) 
         FROM Appointment 
         WHERE LicenseID = @LicenseID 
           AND PatientID = @PatientID"

            Using checkCmd As New MySqlCommand(checkQuery, conn)
                checkCmd.Parameters.AddWithValue("@LicenseID", doctorId)
                checkCmd.Parameters.AddWithValue("@PatientID", Convert.ToInt32(txtPatientID.Text.Trim()))

                Dim exists As Integer = Convert.ToInt32(checkCmd.ExecuteScalar())
                If exists > 0 Then
                    MessageBox.Show("⚠ This doctor and patient already have an appointment.", "Duplicate Appointment", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                    Exit Sub
                End If
            End Using

            ' ✅ Step 3: Perform the INNER JOIN insert (now we have LicenseID)
            Dim query As String =
                "INSERT INTO Appointment (LicenseID, PatientID, Date, Time, ReasonForVisit)
         SELECT d.LicenseID, p.PatientID, @Date, @Time, @ReasonForVisit
         FROM Doctor d
         INNER JOIN Patient p ON p.PatientID = @PatientID
         WHERE d.LicenseID = @LicenseID"

            Using cmd As New MySqlCommand(query, conn)
                cmd.Parameters.AddWithValue("@LicenseID", doctorId)
                cmd.Parameters.AddWithValue("@PatientID", Convert.ToInt32(txtPatientID.Text.Trim()))
                cmd.Parameters.AddWithValue("@Date", DateTimePicker1.Value.ToString("yyyy-MM-dd"))
                cmd.Parameters.AddWithValue("@Time", DateTimePicker1.Value.ToString("HH:mm:ss"))
                cmd.Parameters.AddWithValue("@ReasonForVisit", txtReasonforvisit.Text.Trim())

                Dim rowsAffected As Integer = cmd.ExecuteNonQuery()

                If rowsAffected > 0 Then
                    MessageBox.Show("✅ Appointment scheduled successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)
                    loadData() ' Refresh DataGridView
                Else
                    MessageBox.Show("⚠ Failed to schedule appointment. Please ensure doctor and patient exist.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                End If
            End Using

        Catch ex As Exception
            ' Show the full exception details for easier debugging
            MessageBox.Show("❌ Error while scheduling appointment: " & ex.ToString(), "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Finally
            If conn.State = ConnectionState.Open Then conn.Close()
        End Try








    End Sub



    Private Sub Button4_Click(sender As Object, e As EventArgs) Handles Button4.Click
        ' Load Appointment data into DataGridView
        Dim conn As MySqlConnection = db.GetConnection()
        Try
            conn.Open()
            Dim query As String = "SELECT PatientID, PatientName, Date, Time, ReasonForVisit FROM Patient"
            Using cmd As New MySqlCommand(query, conn)
                Using adapter As New MySqlDataAdapter(cmd)
                    Dim dt As New DataTable()
                    adapter.Fill(dt)
                    DataGridView1.DataSource = dt ' Show data in DataGridView
                End Using
            End Using

        Catch ex As Exception

        End Try
        SelectPatient.Show()
    End Sub

    Private Sub Form5_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        loadData()
    End Sub

    Private Sub loadData()
        Dim conn As MySqlConnection = db.GetConnection()
        Try
            conn.Open()

            ' ✅ Enhanced query: show Doctor + Patient names for better readability
            Dim query As String = "
        SELECT
            p.PatientID,
            p.FullName AS PatientName,
            d.licenseID,
            d.FullName AS DoctorName,
            a.appDate,
            a.apptime,
            a.ReasonForVisit
        FROM Appointment a
        INNER JOIN Doctor d ON a.LicenseID = d.LicenseID
        INNER JOIN Patient p ON a.PatientID = p.PatientID
        "

            Using cmd As New MySqlCommand(query, conn)
                Using adapter As New MySqlDataAdapter(cmd)
                    Dim dt As New DataTable()
                    adapter.Fill(dt)

                    ' ✅ Convert the Date and Time fields to DateTime
                    For Each row As DataRow In dt.Rows
                        ' Convert Date and Time to DateTime
                        If Not IsDBNull(row("Date")) AndAlso Not IsDBNull(row("Time")) Then
                            Dim appointmentDate As DateTime = Convert.ToDateTime(row("Date"))
                            Dim appointmentTime As DateTime = Convert.ToDateTime(row("Time"))

                            ' Combine Date and Time into one DateTime column (optional, if needed)
                            row("DateTime") = appointmentDate.Add(appointmentTime.TimeOfDay)
                        End If
                    Next

                    ' ✅ Display data in DataGridView
                    DataGridView1.DataSource = dt

                    ' ✅ Optional: auto-size columns for better readability
                    DataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
                End Using
            End Using

        Catch ex As Exception
            MessageBox.Show("An error occurred while loading appointment data: " & ex.Message,
                        "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Finally
            If conn.State = ConnectionState.Open Then
                conn.Close()
            End If
        End Try
    End Sub



    Private Sub Button5_Click(sender As Object, e As EventArgs) Handles Button5.Click
        Form2.Show()
        Me.Hide()
    End Sub

    Private Sub TextBox1_TextChanged(sender As Object, e As EventArgs) Handles TextBox1.TextChanged
        Dim conn As MySqlConnection = db.GetConnection()

        Try
            conn.Open()

            ' ✅ Enhanced query: show Doctor + Patient names and allow searching across all relevant fields
            Dim query As String = "
        SELECT 
          
            p.FullName AS PatientName,
            d.FullName AS DoctorName,
            d.Specialization,
            a.Date,
            a.Time,
            a.ReasonForVisit
        FROM Appointment a
        INNER JOIN Doctor d ON a.LicenseID = d.LicenseID
        INNER JOIN Patient p ON a.PatientID = p.PatientID
        WHERE 
            p.FullName LIKE @search
            OR d.FullName LIKE @search
            OR d.Specialization LIKE @search
            OR a.ReasonForVisit LIKE @search
            OR DATE_FORMAT(a.Date, '%Y-%m-%d') LIKE @search
            OR TIME_FORMAT(a.Time, '%H:%i:%s') LIKE @search
            OR CAST(a.PatientID AS CHAR) LIKE @search
            OR CAST(a.LicenseID AS CHAR) LIKE @search
    "

            Using cmd As New MySqlCommand(query, conn)
                cmd.Parameters.AddWithValue("@search", "%" & TextBox1.Text.Trim() & "%")

                Using adapter As New MySqlDataAdapter(cmd)
                    Dim table As New DataTable()
                    adapter.Fill(table)

                    ' ✅ Display readable columns
                    DataGridView1.DataSource = table
                End Using
            End Using

        Catch ex As Exception
            MessageBox.Show("❌ An error occurred while searching: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Finally
            If conn.State = ConnectionState.Open Then conn.Close()
        End Try


    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) 

    End Sub

    Private Sub cmdLicenseID_SelectedIndexChanged(sender As Object, e As EventArgs)
        ' When a doctor is selected, you can add code here if needed
        Dim conn As MySqlConnection = db.GetConnection()
        Try

            conn.Open()
            Dim query As String = "SELECT FullName FROM Doctor WHERE LicenseID = @LicenseID"
            Using cmd As New MySqlCommand(query, conn)
                cmd.Parameters.AddWithValue("@LicenseID", txtSpecialization.Text)
                Dim doctorName As Object = cmd.ExecuteScalar()
                If doctorName IsNot Nothing Then
                    txtSpecialization.Text = doctorName.ToString()
                Else
                    txtSpecialization.Text = ""
                End If
            End Using
        Catch ex As Exception
            MessageBox.Show("An error occurred: " & ex.Message)
        End Try
    End Sub

    Private Sub txtPatientName_TextChanged(sender As Object, e As EventArgs) Handles txtPatientName.TextChanged
        ' When a patient is selected, you can add code here if needed
        Dim conn As MySqlConnection = db.GetConnection()
        Try
            conn.Open()
            Dim query As String = "SELECT FullName FROM Patient WHERE PatientID = @PatientID"
            Using cmd As New MySqlCommand(query, conn)
                cmd.Parameters.AddWithValue("@PatientID", txtPatientID.Text)
                Dim patientName As Object = cmd.ExecuteScalar()
                If patientName IsNot Nothing Then
                    txtPatientName.Text = patientName.ToString()
                Else
                    txtPatientName.Text = ""
                End If
            End Using
        Catch ex As Exception
            MessageBox.Show("An error occurred: " & ex.Message)
        End Try
    End Sub

    Private Sub Button6_Click(sender As Object, e As EventArgs) Handles Button6.Click
        ' Load Doctor data into DataGridView
        Dim conn As MySqlConnection = db.GetConnection()
        Try
            conn.Open()
            conn.Open()
            Dim query As String = "SELECT licenseID, FullName, Specialization, ContactNumber FROM Doctor"
            Using cmd As New MySqlCommand(query, conn)
                Using adapter As New MySqlDataAdapter(cmd)
                    Dim dt As New DataTable()
                    adapter.Fill(dt)
                    DataGridView1.DataSource = dt ' Show data in DataGridView
                End Using
            End Using
        Catch ex As Exception

        End Try
        SelectDoctor.Show()
    End Sub

    Private Sub Button3_Click(sender As Object, e As EventArgs) 
        Dim result As DialogResult = MessageBox.Show(
         "Are you sure you want to reschedule?",
         "Confirm Reschedule",
         MessageBoxButtons.YesNo,
         MessageBoxIcon.Question
     )
    End Sub
End Class
