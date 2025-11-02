<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class CreateAdminAccountForm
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(CreateAdminAccountForm))
        txtfirstname = New TextBox()
        txtUsername = New TextBox()
        txtPassword = New TextBox()
        btnSave = New Button()
        btnCancel = New Button()
        Panel1 = New Panel()
        PictureBox1 = New PictureBox()
        Label18 = New Label()
        PictureBox2 = New PictureBox()
        Label13 = New Label()
        Label12 = New Label()
        PictureBox14 = New PictureBox()
        Label11 = New Label()
        PictureBox16 = New PictureBox()
        Label10 = New Label()
        PictureBox15 = New PictureBox()
        Label9 = New Label()
        Label7 = New Label()
        Label8 = New Label()
        Label4 = New Label()
        Label5 = New Label()
        Label6 = New Label()
        lblTitle = New Label()
        txtlastname = New TextBox()
        pictoggle = New PictureBox()
        Panel1.SuspendLayout()
        CType(PictureBox1, ComponentModel.ISupportInitialize).BeginInit()
        CType(PictureBox2, ComponentModel.ISupportInitialize).BeginInit()
        CType(PictureBox14, ComponentModel.ISupportInitialize).BeginInit()
        CType(PictureBox16, ComponentModel.ISupportInitialize).BeginInit()
        CType(PictureBox15, ComponentModel.ISupportInitialize).BeginInit()
        CType(pictoggle, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' txtfirstname
        ' 
        txtfirstname.Location = New Point(12, 305)
        txtfirstname.Multiline = True
        txtfirstname.Name = "txtfirstname"
        txtfirstname.Size = New Size(257, 47)
        txtfirstname.TabIndex = 1
        ' 
        ' txtUsername
        ' 
        txtUsername.Location = New Point(12, 387)
        txtUsername.Multiline = True
        txtUsername.Name = "txtUsername"
        txtUsername.Size = New Size(257, 47)
        txtUsername.TabIndex = 2
        ' 
        ' txtPassword
        ' 
        txtPassword.Location = New Point(12, 496)
        txtPassword.Name = "txtPassword"
        txtPassword.Size = New Size(257, 23)
        txtPassword.TabIndex = 3
        txtPassword.UseSystemPasswordChar = True
        ' 
        ' btnSave
        ' 
        btnSave.BackColor = Color.LimeGreen
        btnSave.Location = New Point(211, 578)
        btnSave.Name = "btnSave"
        btnSave.Size = New Size(201, 45)
        btnSave.TabIndex = 6
        btnSave.Text = "Create an Account"
        btnSave.UseVisualStyleBackColor = False
        ' 
        ' btnCancel
        ' 
        btnCancel.BackColor = Color.Brown
        btnCancel.ForeColor = SystemColors.Control
        btnCancel.Location = New Point(8, 708)
        btnCancel.Name = "btnCancel"
        btnCancel.Size = New Size(150, 36)
        btnCancel.TabIndex = 7
        btnCancel.Text = "Cancel"
        btnCancel.UseVisualStyleBackColor = False
        ' 
        ' Panel1
        ' 
        Panel1.BackColor = Color.Black
        Panel1.Controls.Add(PictureBox1)
        Panel1.Controls.Add(Label18)
        Panel1.Controls.Add(PictureBox2)
        Panel1.Controls.Add(Label13)
        Panel1.Controls.Add(Label12)
        Panel1.Controls.Add(PictureBox14)
        Panel1.Controls.Add(Label11)
        Panel1.Controls.Add(PictureBox16)
        Panel1.Controls.Add(Label10)
        Panel1.Controls.Add(PictureBox15)
        Panel1.Controls.Add(Label9)
        Panel1.Controls.Add(Label7)
        Panel1.Controls.Add(Label8)
        Panel1.Controls.Add(Label4)
        Panel1.Controls.Add(Label5)
        Panel1.Controls.Add(Label6)
        Panel1.Location = New Point(-1, 2)
        Panel1.Name = "Panel1"
        Panel1.Size = New Size(940, 205)
        Panel1.TabIndex = 51
        ' 
        ' PictureBox1
        ' 
        PictureBox1.Image = CType(resources.GetObject("PictureBox1.Image"), Image)
        PictureBox1.Location = New Point(582, 60)
        PictureBox1.Name = "PictureBox1"
        PictureBox1.Size = New Size(192, 182)
        PictureBox1.SizeMode = PictureBoxSizeMode.Zoom
        PictureBox1.TabIndex = 66
        PictureBox1.TabStop = False
        ' 
        ' Label18
        ' 
        Label18.AutoSize = True
        Label18.BackColor = Color.Transparent
        Label18.Font = New Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label18.ForeColor = Color.DarkGoldenrod
        Label18.Location = New Point(23, 147)
        Label18.Margin = New Padding(4, 0, 4, 0)
        Label18.Name = "Label18"
        Label18.Size = New Size(136, 38)
        Label18.TabIndex = 57
        Label18.Text = "Where expectation" & vbCrLf & " meets reality"
        ' 
        ' PictureBox2
        ' 
        PictureBox2.BackColor = Color.Transparent
        PictureBox2.Enabled = False
        PictureBox2.ErrorImage = Nothing
        PictureBox2.Image = CType(resources.GetObject("PictureBox2.Image"), Image)
        PictureBox2.Location = New Point(0, -106)
        PictureBox2.Name = "PictureBox2"
        PictureBox2.Size = New Size(181, 339)
        PictureBox2.SizeMode = PictureBoxSizeMode.Zoom
        PictureBox2.TabIndex = 65
        PictureBox2.TabStop = False
        ' 
        ' Label13
        ' 
        Label13.AutoSize = True
        Label13.BackColor = Color.Black
        Label13.Font = New Font("Segoe UI", 16.2F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label13.ForeColor = Color.Gold
        Label13.Location = New Point(449, 118)
        Label13.Margin = New Padding(4, 0, 4, 0)
        Label13.Name = "Label13"
        Label13.Size = New Size(27, 30)
        Label13.TabIndex = 37
        Label13.Text = "B"
        ' 
        ' Label12
        ' 
        Label12.AutoSize = True
        Label12.BackColor = Color.Goldenrod
        Label12.BorderStyle = BorderStyle.FixedSingle
        Label12.Font = New Font("Segoe UI", 16.2F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label12.ForeColor = Color.Black
        Label12.Location = New Point(390, 118)
        Label12.Margin = New Padding(4, 0, 4, 0)
        Label12.Name = "Label12"
        Label12.Size = New Size(31, 32)
        Label12.TabIndex = 36
        Label12.Text = "U"
        Label12.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' PictureBox14
        ' 
        PictureBox14.BackColor = Color.Transparent
        PictureBox14.Enabled = False
        PictureBox14.ErrorImage = Nothing
        PictureBox14.Image = CType(resources.GetObject("PictureBox14.Image"), Image)
        PictureBox14.Location = New Point(1354, -129)
        PictureBox14.Name = "PictureBox14"
        PictureBox14.Size = New Size(239, 415)
        PictureBox14.SizeMode = PictureBoxSizeMode.Zoom
        PictureBox14.TabIndex = 61
        PictureBox14.TabStop = False
        ' 
        ' Label11
        ' 
        Label11.AutoSize = True
        Label11.BackColor = Color.Black
        Label11.Font = New Font("Segoe UI", 16.2F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label11.ForeColor = Color.Gold
        Label11.Location = New Point(481, 51)
        Label11.Margin = New Padding(4, 0, 4, 0)
        Label11.Name = "Label11"
        Label11.Size = New Size(30, 30)
        Label11.TabIndex = 35
        Label11.Text = "N"
        ' 
        ' PictureBox16
        ' 
        PictureBox16.BackColor = Color.Transparent
        PictureBox16.Enabled = False
        PictureBox16.ErrorImage = Nothing
        PictureBox16.Image = CType(resources.GetObject("PictureBox16.Image"), Image)
        PictureBox16.Location = New Point(1645, 0)
        PictureBox16.Name = "PictureBox16"
        PictureBox16.Size = New Size(239, 415)
        PictureBox16.SizeMode = PictureBoxSizeMode.Zoom
        PictureBox16.TabIndex = 63
        PictureBox16.TabStop = False
        ' 
        ' Label10
        ' 
        Label10.AutoSize = True
        Label10.BackColor = Color.Goldenrod
        Label10.Font = New Font("Segoe UI", 16.2F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label10.ForeColor = Color.Black
        Label10.Location = New Point(342, 51)
        Label10.Margin = New Padding(4, 0, 4, 0)
        Label10.Name = "Label10"
        Label10.Size = New Size(27, 30)
        Label10.TabIndex = 34
        Label10.Text = "R"
        ' 
        ' PictureBox15
        ' 
        PictureBox15.BackColor = Color.Transparent
        PictureBox15.Enabled = False
        PictureBox15.ErrorImage = Nothing
        PictureBox15.Image = CType(resources.GetObject("PictureBox15.Image"), Image)
        PictureBox15.Location = New Point(1411, -117)
        PictureBox15.Name = "PictureBox15"
        PictureBox15.Size = New Size(239, 415)
        PictureBox15.SizeMode = PictureBoxSizeMode.Zoom
        PictureBox15.TabIndex = 62
        PictureBox15.TabStop = False
        ' 
        ' Label9
        ' 
        Label9.AutoSize = True
        Label9.BackColor = Color.Goldenrod
        Label9.Font = New Font("Segoe UI", 16.2F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label9.ForeColor = Color.Black
        Label9.Location = New Point(530, 51)
        Label9.Margin = New Padding(4, 0, 4, 0)
        Label9.Name = "Label9"
        Label9.Size = New Size(29, 30)
        Label9.TabIndex = 33
        Label9.Text = "G"
        ' 
        ' Label7
        ' 
        Label7.AutoSize = True
        Label7.BackColor = Color.Black
        Label7.Font = New Font("Segoe UI", 16.2F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label7.ForeColor = Color.Gold
        Label7.Location = New Point(386, 51)
        Label7.Margin = New Padding(4, 0, 4, 0)
        Label7.Name = "Label7"
        Label7.Size = New Size(27, 30)
        Label7.TabIndex = 31
        Label7.Text = "K"
        ' 
        ' Label8
        ' 
        Label8.AutoSize = True
        Label8.BackColor = Color.Black
        Label8.Font = New Font("Segoe UI", 16.2F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label8.ForeColor = Color.Gold
        Label8.Location = New Point(329, 118)
        Label8.Margin = New Padding(4, 0, 4, 0)
        Label8.Name = "Label8"
        Label8.Size = New Size(30, 30)
        Label8.TabIndex = 32
        Label8.Text = "H"
        ' 
        ' Label4
        ' 
        Label4.AutoSize = True
        Label4.BackColor = Color.Goldenrod
        Label4.Font = New Font("Segoe UI", 16.2F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label4.ForeColor = Color.Black
        Label4.Location = New Point(243, 51)
        Label4.Margin = New Padding(4, 0, 4, 0)
        Label4.Name = "Label4"
        Label4.Size = New Size(27, 30)
        Label4.TabIndex = 28
        Label4.Text = "P"
        ' 
        ' Label5
        ' 
        Label5.AutoSize = True
        Label5.BackColor = Color.Black
        Label5.Font = New Font("Segoe UI", 16.2F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label5.ForeColor = Color.Gold
        Label5.Location = New Point(285, 51)
        Label5.Margin = New Padding(4, 0, 4, 0)
        Label5.Name = "Label5"
        Label5.Size = New Size(28, 30)
        Label5.TabIndex = 29
        Label5.Text = "A"
        ' 
        ' Label6
        ' 
        Label6.AutoSize = True
        Label6.BackColor = Color.Goldenrod
        Label6.Font = New Font("Segoe UI", 16.2F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label6.ForeColor = Color.Black
        Label6.Location = New Point(442, 51)
        Label6.Margin = New Padding(4, 0, 4, 0)
        Label6.Name = "Label6"
        Label6.Size = New Size(20, 30)
        Label6.TabIndex = 30
        Label6.Text = "I"
        ' 
        ' lblTitle
        ' 
        lblTitle.AutoSize = True
        lblTitle.BackColor = Color.Transparent
        lblTitle.Font = New Font("Segoe UI", 15.75F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lblTitle.Location = New Point(-1, 210)
        lblTitle.Name = "lblTitle"
        lblTitle.Size = New Size(0, 30)
        lblTitle.TabIndex = 52
        ' 
        ' txtlastname
        ' 
        txtlastname.Location = New Point(328, 305)
        txtlastname.Multiline = True
        txtlastname.Name = "txtlastname"
        txtlastname.Size = New Size(257, 47)
        txtlastname.TabIndex = 53
        ' 
        ' pictoggle
        ' 
        pictoggle.Location = New Point(275, 496)
        pictoggle.Name = "pictoggle"
        pictoggle.Size = New Size(28, 19)
        pictoggle.SizeMode = PictureBoxSizeMode.StretchImage
        pictoggle.TabIndex = 54
        pictoggle.TabStop = False
        ' 
        ' CreateAdminAccountForm
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        BackgroundImage = My.Resources.Resources.Gemini_Generated_Image_n1bq3nn1bq3nn1bq
        ClientSize = New Size(760, 746)
        Controls.Add(pictoggle)
        Controls.Add(txtlastname)
        Controls.Add(lblTitle)
        Controls.Add(Panel1)
        Controls.Add(btnCancel)
        Controls.Add(btnSave)
        Controls.Add(txtPassword)
        Controls.Add(txtUsername)
        Controls.Add(txtfirstname)
        Name = "CreateAdminAccountForm"
        StartPosition = FormStartPosition.CenterScreen
        Text = "AddEditAccountForm"
        Panel1.ResumeLayout(False)
        Panel1.PerformLayout()
        CType(PictureBox1, ComponentModel.ISupportInitialize).EndInit()
        CType(PictureBox2, ComponentModel.ISupportInitialize).EndInit()
        CType(PictureBox14, ComponentModel.ISupportInitialize).EndInit()
        CType(PictureBox16, ComponentModel.ISupportInitialize).EndInit()
        CType(PictureBox15, ComponentModel.ISupportInitialize).EndInit()
        CType(pictoggle, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub
    Friend WithEvents txtfirstname As TextBox
    Friend WithEvents txtUsername As TextBox
    Friend WithEvents txtPassword As TextBox
    Friend WithEvents btnSave As Button
    Friend WithEvents btnCancel As Button
    Friend WithEvents Panel1 As Panel
    Friend WithEvents PictureBox1 As PictureBox
    Friend WithEvents Label18 As Label
    Friend WithEvents PictureBox2 As PictureBox
    Friend WithEvents Label13 As Label
    Friend WithEvents Label12 As Label
    Friend WithEvents PictureBox14 As PictureBox
    Friend WithEvents Label11 As Label
    Friend WithEvents PictureBox16 As PictureBox
    Friend WithEvents Label10 As Label
    Friend WithEvents PictureBox15 As PictureBox
    Friend WithEvents Label9 As Label
    Friend WithEvents Label7 As Label
    Friend WithEvents Label8 As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents Label5 As Label
    Friend WithEvents Label6 As Label
    Friend WithEvents lblTitle As Label
    Friend WithEvents txtlastname As TextBox
    Friend WithEvents pictoggle As PictureBox
End Class
