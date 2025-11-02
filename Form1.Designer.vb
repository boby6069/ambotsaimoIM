<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Form1
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(disposing As Boolean)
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
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Form1))
        Panel1 = New Panel()
        Button2 = New Button()
        accbtn = New Button()
        PictureBox4 = New PictureBox()
        transbtn = New Button()
        parkbtn = New Button()
        dashbtn = New Button()
        pnlMain = New Panel()
        Panel1.SuspendLayout()
        CType(PictureBox4, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' Panel1
        ' 
        Panel1.BackColor = Color.FromArgb(CByte(30), CByte(30), CByte(30))
        Panel1.Controls.Add(Button2)
        Panel1.Controls.Add(accbtn)
        Panel1.Controls.Add(PictureBox4)
        Panel1.Controls.Add(transbtn)
        Panel1.Controls.Add(parkbtn)
        Panel1.Controls.Add(dashbtn)
        Panel1.Location = New Point(-2, 0)
        Panel1.Name = "Panel1"
        Panel1.Size = New Size(223, 900)
        Panel1.TabIndex = 0
        ' 
        ' Button2
        ' 
        Button2.BackColor = Color.Transparent
        Button2.FlatAppearance.BorderSize = 0
        Button2.FlatStyle = FlatStyle.Flat
        Button2.Font = New Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Button2.ForeColor = Color.White
        Button2.Location = New Point(46, 723)
        Button2.Name = "Button2"
        Button2.Size = New Size(141, 34)
        Button2.TabIndex = 49
        Button2.Text = "Logout"
        Button2.UseVisualStyleBackColor = False
        ' 
        ' accbtn
        ' 
        accbtn.BackColor = Color.Transparent
        accbtn.FlatAppearance.BorderSize = 0
        accbtn.FlatStyle = FlatStyle.Flat
        accbtn.Font = New Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        accbtn.ForeColor = Color.Silver
        accbtn.Location = New Point(46, 417)
        accbtn.Name = "accbtn"
        accbtn.Size = New Size(141, 51)
        accbtn.TabIndex = 48
        accbtn.Text = "Account Management"
        accbtn.UseVisualStyleBackColor = False
        ' 
        ' PictureBox4
        ' 
        PictureBox4.BackColor = Color.Transparent
        PictureBox4.Enabled = False
        PictureBox4.ErrorImage = Nothing
        PictureBox4.Image = CType(resources.GetObject("PictureBox4.Image"), Image)
        PictureBox4.Location = New Point(12, 10)
        PictureBox4.Name = "PictureBox4"
        PictureBox4.Size = New Size(307, 134)
        PictureBox4.SizeMode = PictureBoxSizeMode.Zoom
        PictureBox4.TabIndex = 47
        PictureBox4.TabStop = False
        ' 
        ' transbtn
        ' 
        transbtn.BackColor = Color.Transparent
        transbtn.FlatAppearance.BorderSize = 0
        transbtn.FlatStyle = FlatStyle.Flat
        transbtn.Font = New Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        transbtn.ForeColor = Color.Silver
        transbtn.Location = New Point(46, 339)
        transbtn.Name = "transbtn"
        transbtn.Size = New Size(141, 34)
        transbtn.TabIndex = 2
        transbtn.Text = "Transactions"
        transbtn.UseVisualStyleBackColor = False
        ' 
        ' parkbtn
        ' 
        parkbtn.BackColor = Color.Transparent
        parkbtn.FlatAppearance.BorderSize = 0
        parkbtn.FlatStyle = FlatStyle.Flat
        parkbtn.Font = New Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        parkbtn.ForeColor = Color.Silver
        parkbtn.Location = New Point(46, 241)
        parkbtn.Name = "parkbtn"
        parkbtn.Size = New Size(141, 54)
        parkbtn.TabIndex = 1
        parkbtn.Text = "Parking Management "
        parkbtn.UseVisualStyleBackColor = False
        ' 
        ' dashbtn
        ' 
        dashbtn.BackColor = Color.Transparent
        dashbtn.FlatAppearance.BorderSize = 0
        dashbtn.FlatStyle = FlatStyle.Flat
        dashbtn.Font = New Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        dashbtn.ForeColor = Color.Silver
        dashbtn.Location = New Point(46, 153)
        dashbtn.Name = "dashbtn"
        dashbtn.Size = New Size(141, 34)
        dashbtn.TabIndex = 0
        dashbtn.Text = "Dashboard"
        dashbtn.UseVisualStyleBackColor = False
        ' 
        ' pnlMain
        ' 
        pnlMain.AutoScroll = True
        pnlMain.BackColor = Color.Transparent
        pnlMain.Location = New Point(218, 0)
        pnlMain.Name = "pnlMain"
        pnlMain.Size = New Size(1661, 893)
        pnlMain.TabIndex = 1
        ' 
        ' Form1
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.Goldenrod
        BackgroundImage = My.Resources.Resources.Gemini_Generated_Image_n1bq3nn1bq3nn1bq
        ClientSize = New Size(1684, 791)
        Controls.Add(pnlMain)
        Controls.Add(Panel1)
        Name = "Form1"
        StartPosition = FormStartPosition.CenterScreen
        Text = "Form1"
        Panel1.ResumeLayout(False)
        CType(PictureBox4, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
    End Sub

    Friend WithEvents Panel1 As Panel
    Friend WithEvents parkbtn As Button
    Friend WithEvents dashbtn As Button
    Friend WithEvents transbtn As Button
    Friend WithEvents pnlMain As Panel
    Friend WithEvents PictureBox4 As PictureBox
    Friend WithEvents accbtn As Button
    Friend WithEvents Button2 As Button

End Class
