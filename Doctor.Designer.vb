<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Doctor
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Me.Tabcontrol1 = New System.Windows.Forms.TabControl()
        Me.TabControl = New System.Windows.Forms.TabPage()
        Me.TextBox1 = New System.Windows.Forms.TextBox()
        Me.Label10 = New System.Windows.Forms.Label()
        Me.Button2 = New System.Windows.Forms.Button()
        Me.Button1 = New System.Windows.Forms.Button()
        Me.DateTimePicker2 = New System.Windows.Forms.DateTimePicker()
        Me.txtContact = New System.Windows.Forms.TextBox()
        Me.txtSpecialization = New System.Windows.Forms.TextBox()
        Me.DateTimePicker1 = New System.Windows.Forms.DateTimePicker()
        Me.txtFullname = New System.Windows.Forms.TextBox()
        Me.txtLicenseID = New System.Windows.Forms.TextBox()
        Me.dgv1Doctorsection = New System.Windows.Forms.DataGridView()
        Me.Label6 = New System.Windows.Forms.Label()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.TabPage2 = New System.Windows.Forms.TabPage()
        Me.txtDoctorName = New System.Windows.Forms.TextBox()
        Me.txtLicense = New System.Windows.Forms.TextBox()
        Me.DoctorName = New System.Windows.Forms.Label()
        Me.License = New System.Windows.Forms.Label()
        Me.Label9 = New System.Windows.Forms.Label()
        Me.Label8 = New System.Windows.Forms.Label()
        Me.Label7 = New System.Windows.Forms.Label()
        Me.dtpStart = New System.Windows.Forms.DateTimePicker()
        Me.btnAdd = New System.Windows.Forms.Button()
        Me.dtpEnd = New System.Windows.Forms.DateTimePicker()
        Me.cmbDay = New System.Windows.Forms.ComboBox()
        Me.dgvSchedule = New System.Windows.Forms.DataGridView()
        Me.Button3 = New System.Windows.Forms.Button()
        Me.Tabcontrol1.SuspendLayout()
        Me.TabControl.SuspendLayout()
        CType(Me.dgv1Doctorsection, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.TabPage2.SuspendLayout()
        CType(Me.dgvSchedule, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'Tabcontrol1
        '
        Me.Tabcontrol1.Controls.Add(Me.TabControl)
        Me.Tabcontrol1.Controls.Add(Me.TabPage2)
        Me.Tabcontrol1.Font = New System.Drawing.Font("Stencil", 7.8!, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Tabcontrol1.Location = New System.Drawing.Point(25, 24)
        Me.Tabcontrol1.Name = "Tabcontrol1"
        Me.Tabcontrol1.SelectedIndex = 0
        Me.Tabcontrol1.Size = New System.Drawing.Size(988, 577)
        Me.Tabcontrol1.TabIndex = 0
        '
        'TabControl
        '
        Me.TabControl.Controls.Add(Me.TextBox1)
        Me.TabControl.Controls.Add(Me.Label10)
        Me.TabControl.Controls.Add(Me.Button2)
        Me.TabControl.Controls.Add(Me.Button1)
        Me.TabControl.Controls.Add(Me.DateTimePicker2)
        Me.TabControl.Controls.Add(Me.txtContact)
        Me.TabControl.Controls.Add(Me.txtSpecialization)
        Me.TabControl.Controls.Add(Me.DateTimePicker1)
        Me.TabControl.Controls.Add(Me.txtFullname)
        Me.TabControl.Controls.Add(Me.txtLicenseID)
        Me.TabControl.Controls.Add(Me.dgv1Doctorsection)
        Me.TabControl.Controls.Add(Me.Label6)
        Me.TabControl.Controls.Add(Me.Label5)
        Me.TabControl.Controls.Add(Me.Label4)
        Me.TabControl.Controls.Add(Me.Label3)
        Me.TabControl.Controls.Add(Me.Label2)
        Me.TabControl.Controls.Add(Me.Label1)
        Me.TabControl.Location = New System.Drawing.Point(4, 25)
        Me.TabControl.Name = "TabControl"
        Me.TabControl.Padding = New System.Windows.Forms.Padding(3)
        Me.TabControl.Size = New System.Drawing.Size(980, 548)
        Me.TabControl.TabIndex = 0
        Me.TabControl.Text = "DOCTOR SECTION"
        Me.TabControl.UseVisualStyleBackColor = True
        '
        'TextBox1
        '
        Me.TextBox1.Location = New System.Drawing.Point(106, 229)
        Me.TextBox1.Name = "TextBox1"
        Me.TextBox1.Size = New System.Drawing.Size(122, 23)
        Me.TextBox1.TabIndex = 16
        '
        'Label10
        '
        Me.Label10.AutoSize = True
        Me.Label10.Location = New System.Drawing.Point(28, 229)
        Me.Label10.Name = "Label10"
        Me.Label10.Size = New System.Drawing.Size(61, 16)
        Me.Label10.TabIndex = 15
        Me.Label10.Text = "SEARCH:"
        '
        'Button2
        '
        Me.Button2.Location = New System.Drawing.Point(534, 495)
        Me.Button2.Name = "Button2"
        Me.Button2.Size = New System.Drawing.Size(100, 46)
        Me.Button2.TabIndex = 14
        Me.Button2.Text = "BACK"
        Me.Button2.UseVisualStyleBackColor = True
        '
        'Button1
        '
        Me.Button1.Location = New System.Drawing.Point(228, 495)
        Me.Button1.Name = "Button1"
        Me.Button1.Size = New System.Drawing.Size(106, 47)
        Me.Button1.TabIndex = 13
        Me.Button1.Text = "ADD"
        Me.Button1.UseVisualStyleBackColor = True
        '
        'DateTimePicker2
        '
        Me.DateTimePicker2.Font = New System.Drawing.Font("Stencil", 10.2!, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.DateTimePicker2.Format = System.Windows.Forms.DateTimePickerFormat.Time
        Me.DateTimePicker2.Location = New System.Drawing.Point(711, 160)
        Me.DateTimePicker2.Name = "DateTimePicker2"
        Me.DateTimePicker2.Size = New System.Drawing.Size(237, 28)
        Me.DateTimePicker2.TabIndex = 12
        '
        'txtContact
        '
        Me.txtContact.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtContact.Font = New System.Drawing.Font("Stencil", 10.2!, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtContact.Location = New System.Drawing.Point(711, 84)
        Me.txtContact.Multiline = True
        Me.txtContact.Name = "txtContact"
        Me.txtContact.Size = New System.Drawing.Size(240, 35)
        Me.txtContact.TabIndex = 11
        '
        'txtSpecialization
        '
        Me.txtSpecialization.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtSpecialization.Font = New System.Drawing.Font("Stencil", 10.2!, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtSpecialization.Location = New System.Drawing.Point(711, 24)
        Me.txtSpecialization.Multiline = True
        Me.txtSpecialization.Name = "txtSpecialization"
        Me.txtSpecialization.Size = New System.Drawing.Size(240, 39)
        Me.txtSpecialization.TabIndex = 10
        '
        'DateTimePicker1
        '
        Me.DateTimePicker1.Font = New System.Drawing.Font("Stencil", 10.2!, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.DateTimePicker1.Location = New System.Drawing.Point(179, 162)
        Me.DateTimePicker1.Name = "DateTimePicker1"
        Me.DateTimePicker1.Size = New System.Drawing.Size(314, 28)
        Me.DateTimePicker1.TabIndex = 9
        '
        'txtFullname
        '
        Me.txtFullname.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtFullname.Font = New System.Drawing.Font("Stencil", 10.2!, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtFullname.Location = New System.Drawing.Point(179, 84)
        Me.txtFullname.Multiline = True
        Me.txtFullname.Name = "txtFullname"
        Me.txtFullname.Size = New System.Drawing.Size(314, 35)
        Me.txtFullname.TabIndex = 8
        '
        'txtLicenseID
        '
        Me.txtLicenseID.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtLicenseID.Font = New System.Drawing.Font("Stencil", 10.2!, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtLicenseID.Location = New System.Drawing.Point(179, 24)
        Me.txtLicenseID.Multiline = True
        Me.txtLicenseID.Name = "txtLicenseID"
        Me.txtLicenseID.Size = New System.Drawing.Size(314, 39)
        Me.txtLicenseID.TabIndex = 7
        '
        'dgv1Doctorsection
        '
        Me.dgv1Doctorsection.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgv1Doctorsection.Location = New System.Drawing.Point(31, 273)
        Me.dgv1Doctorsection.MultiSelect = False
        Me.dgv1Doctorsection.Name = "dgv1Doctorsection"
        Me.dgv1Doctorsection.ReadOnly = True
        Me.dgv1Doctorsection.RowHeadersVisible = False
        Me.dgv1Doctorsection.RowHeadersWidth = 51
        Me.dgv1Doctorsection.RowTemplate.Height = 24
        Me.dgv1Doctorsection.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.dgv1Doctorsection.Size = New System.Drawing.Size(917, 216)
        Me.dgv1Doctorsection.TabIndex = 6
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.Font = New System.Drawing.Font("Stencil", 10.2!, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label6.Location = New System.Drawing.Point(530, 168)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(54, 20)
        Me.Label6.TabIndex = 5
        Me.Label6.Text = "TIME:"
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Font = New System.Drawing.Font("Stencil", 10.2!, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label5.Location = New System.Drawing.Point(530, 99)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(160, 20)
        Me.Label5.TabIndex = 4
        Me.Label5.Text = "CONTACT NUMBER:"
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Font = New System.Drawing.Font("Stencil", 10.2!, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label4.Location = New System.Drawing.Point(530, 29)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(148, 20)
        Me.Label4.TabIndex = 3
        Me.Label4.Text = "SPECIALIZATION:"
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Font = New System.Drawing.Font("Stencil", 10.2!, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label3.Location = New System.Drawing.Point(27, 170)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(135, 20)
        Me.Label3.TabIndex = 2
        Me.Label3.Text = "SCHEDULE DAY:"
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Font = New System.Drawing.Font("Stencil", 10.2!, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label2.Location = New System.Drawing.Point(27, 99)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(103, 20)
        Me.Label2.TabIndex = 1
        Me.Label2.Text = "FULL NAME:"
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Stencil", 10.2!, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.Location = New System.Drawing.Point(27, 29)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(103, 20)
        Me.Label1.TabIndex = 0
        Me.Label1.Text = "LICENSE ID:"
        '
        'TabPage2
        '
        Me.TabPage2.Controls.Add(Me.Button3)
        Me.TabPage2.Controls.Add(Me.txtDoctorName)
        Me.TabPage2.Controls.Add(Me.txtLicense)
        Me.TabPage2.Controls.Add(Me.DoctorName)
        Me.TabPage2.Controls.Add(Me.License)
        Me.TabPage2.Controls.Add(Me.Label9)
        Me.TabPage2.Controls.Add(Me.Label8)
        Me.TabPage2.Controls.Add(Me.Label7)
        Me.TabPage2.Controls.Add(Me.dtpStart)
        Me.TabPage2.Controls.Add(Me.btnAdd)
        Me.TabPage2.Controls.Add(Me.dtpEnd)
        Me.TabPage2.Controls.Add(Me.cmbDay)
        Me.TabPage2.Controls.Add(Me.dgvSchedule)
        Me.TabPage2.Location = New System.Drawing.Point(4, 25)
        Me.TabPage2.Name = "TabPage2"
        Me.TabPage2.Padding = New System.Windows.Forms.Padding(3)
        Me.TabPage2.Size = New System.Drawing.Size(980, 548)
        Me.TabPage2.TabIndex = 1
        Me.TabPage2.Text = "DOCTOR SCHEDULE"
        Me.TabPage2.UseVisualStyleBackColor = True
        '
        'txtDoctorName
        '
        Me.txtDoctorName.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtDoctorName.Location = New System.Drawing.Point(153, 88)
        Me.txtDoctorName.Multiline = True
        Me.txtDoctorName.Name = "txtDoctorName"
        Me.txtDoctorName.Size = New System.Drawing.Size(184, 31)
        Me.txtDoctorName.TabIndex = 11
        '
        'txtLicense
        '
        Me.txtLicense.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtLicense.Location = New System.Drawing.Point(153, 29)
        Me.txtLicense.Multiline = True
        Me.txtLicense.Name = "txtLicense"
        Me.txtLicense.Size = New System.Drawing.Size(184, 33)
        Me.txtLicense.TabIndex = 10
        '
        'DoctorName
        '
        Me.DoctorName.AutoSize = True
        Me.DoctorName.Font = New System.Drawing.Font("Stencil", 10.2!, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.DoctorName.Location = New System.Drawing.Point(6, 96)
        Me.DoctorName.Name = "DoctorName"
        Me.DoctorName.Size = New System.Drawing.Size(128, 20)
        Me.DoctorName.TabIndex = 9
        Me.DoctorName.Text = "DOCTOR NAME:"
        '
        'License
        '
        Me.License.AutoSize = True
        Me.License.Font = New System.Drawing.Font("Stencil", 10.2!, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.License.Location = New System.Drawing.Point(19, 42)
        Me.License.Name = "License"
        Me.License.Size = New System.Drawing.Size(114, 20)
        Me.License.TabIndex = 8
        Me.License.Text = "LINCENSE ID:"
        '
        'Label9
        '
        Me.Label9.AutoSize = True
        Me.Label9.Font = New System.Drawing.Font("Stencil", 10.2!, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label9.Location = New System.Drawing.Point(459, 99)
        Me.Label9.Name = "Label9"
        Me.Label9.Size = New System.Drawing.Size(111, 20)
        Me.Label9.TabIndex = 7
        Me.Label9.Text = "START TIME:"
        '
        'Label8
        '
        Me.Label8.AutoSize = True
        Me.Label8.Font = New System.Drawing.Font("Stencil", 10.2!, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label8.Location = New System.Drawing.Point(461, 151)
        Me.Label8.Name = "Label8"
        Me.Label8.Size = New System.Drawing.Size(90, 20)
        Me.Label8.TabIndex = 6
        Me.Label8.Text = "END TIME:"
        '
        'Label7
        '
        Me.Label7.AutoSize = True
        Me.Label7.Font = New System.Drawing.Font("Stencil", 10.2!, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label7.Location = New System.Drawing.Point(461, 42)
        Me.Label7.Name = "Label7"
        Me.Label7.Size = New System.Drawing.Size(130, 20)
        Me.Label7.TabIndex = 5
        Me.Label7.Text = "CHOOSE A DAY:"
        '
        'dtpStart
        '
        Me.dtpStart.Format = System.Windows.Forms.DateTimePickerFormat.Time
        Me.dtpStart.Location = New System.Drawing.Point(615, 96)
        Me.dtpStart.Name = "dtpStart"
        Me.dtpStart.Size = New System.Drawing.Size(241, 23)
        Me.dtpStart.TabIndex = 4
        '
        'btnAdd
        '
        Me.btnAdd.Location = New System.Drawing.Point(229, 494)
        Me.btnAdd.Name = "btnAdd"
        Me.btnAdd.Size = New System.Drawing.Size(117, 48)
        Me.btnAdd.TabIndex = 3
        Me.btnAdd.Text = "ADD"
        Me.btnAdd.UseVisualStyleBackColor = True
        '
        'dtpEnd
        '
        Me.dtpEnd.CalendarFont = New System.Drawing.Font("Stencil", 10.2!, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.dtpEnd.Format = System.Windows.Forms.DateTimePickerFormat.Time
        Me.dtpEnd.Location = New System.Drawing.Point(615, 148)
        Me.dtpEnd.Name = "dtpEnd"
        Me.dtpEnd.Size = New System.Drawing.Size(241, 23)
        Me.dtpEnd.TabIndex = 2
        '
        'cmbDay
        '
        Me.cmbDay.FormattingEnabled = True
        Me.cmbDay.Items.AddRange(New Object() {"Monday", "tuesday", "Wednsday", "thursday", "Friday", "Saturday", "sunday"})
        Me.cmbDay.Location = New System.Drawing.Point(615, 38)
        Me.cmbDay.Name = "cmbDay"
        Me.cmbDay.Size = New System.Drawing.Size(170, 24)
        Me.cmbDay.TabIndex = 1
        '
        'dgvSchedule
        '
        Me.dgvSchedule.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgvSchedule.Location = New System.Drawing.Point(47, 263)
        Me.dgvSchedule.Name = "dgvSchedule"
        Me.dgvSchedule.RowHeadersWidth = 51
        Me.dgvSchedule.RowTemplate.Height = 24
        Me.dgvSchedule.Size = New System.Drawing.Size(809, 225)
        Me.dgvSchedule.TabIndex = 0
        '
        'Button3
        '
        Me.Button3.Location = New System.Drawing.Point(488, 494)
        Me.Button3.Name = "Button3"
        Me.Button3.Size = New System.Drawing.Size(94, 48)
        Me.Button3.TabIndex = 12
        Me.Button3.Text = "BACK"
        Me.Button3.UseVisualStyleBackColor = True
        '
        'Doctor
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1122, 623)
        Me.Controls.Add(Me.Tabcontrol1)
        Me.Name = "Doctor"
        Me.Text = "Doctor"
        Me.Tabcontrol1.ResumeLayout(False)
        Me.TabControl.ResumeLayout(False)
        Me.TabControl.PerformLayout()
        CType(Me.dgv1Doctorsection, System.ComponentModel.ISupportInitialize).EndInit()
        Me.TabPage2.ResumeLayout(False)
        Me.TabPage2.PerformLayout()
        CType(Me.dgvSchedule, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents Tabcontrol1 As TabControl
    Friend WithEvents TabControl As TabPage
    Friend WithEvents TabPage2 As TabPage
    Friend WithEvents Label1 As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents dgv1Doctorsection As DataGridView
    Friend WithEvents Label6 As Label
    Friend WithEvents Label5 As Label
    Friend WithEvents txtFullname As TextBox
    Friend WithEvents txtSpecialization As TextBox
    Friend WithEvents DateTimePicker1 As DateTimePicker
    Friend WithEvents DateTimePicker2 As DateTimePicker
    Friend WithEvents txtContact As TextBox
    Friend WithEvents Button2 As Button
    Friend WithEvents Button1 As Button
    Friend WithEvents txtLicenseID As TextBox
    Friend WithEvents dtpStart As DateTimePicker
    Friend WithEvents btnAdd As Button
    Friend WithEvents dtpEnd As DateTimePicker
    Friend WithEvents cmbDay As ComboBox
    Friend WithEvents dgvSchedule As DataGridView
    Friend WithEvents Label9 As Label
    Friend WithEvents Label8 As Label
    Friend WithEvents Label7 As Label
    Friend WithEvents License As Label
    Friend WithEvents txtDoctorName As TextBox
    Friend WithEvents txtLicense As TextBox
    Friend WithEvents DoctorName As Label
    Friend WithEvents TextBox1 As TextBox
    Friend WithEvents Label10 As Label
    Friend WithEvents Button3 As Button
End Class
