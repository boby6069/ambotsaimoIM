<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class BillingForm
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(BillingForm))
        Label1 = New Label()
        Label2 = New Label()
        VehicleIDtxt = New TextBox()
        Label3 = New Label()
        Label4 = New Label()
        SpotIDtxt = New TextBox()
        Label5 = New Label()
        Label6 = New Label()
        Label7 = New Label()
        Label8 = New Label()
        DurationTxt = New TextBox()
        TextBoxTimeOut = New TextBox()
        Label9 = New Label()
        Label10 = New Label()
        TotalDueTxt = New TextBox()
        Label11 = New Label()
        Label12 = New Label()
        Label13 = New Label()
        Label14 = New Label()
        TimeInTxt = New TextBox()
        RateTxt = New TextBox()
        AmountPaidTxt = New TextBox()
        Label15 = New Label()
        Label16 = New Label()
        VehicleTypeTxt = New TextBox()
        BtnDone = New Button()
        Panel1 = New Panel()
        Label17 = New Label()
        Label18 = New Label()
        Label19 = New Label()
        Label20 = New Label()
        Label21 = New Label()
        Label22 = New Label()
        Label23 = New Label()
        Label24 = New Label()
        Label25 = New Label()
        Label26 = New Label()
        PictureBox1 = New PictureBox()
        ChangeDueTxt = New TextBox()
        paymentcmb = New ComboBox()
        Panel1.SuspendLayout()
        CType(PictureBox1, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Font = New Font("Segoe UI", 15.75F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label1.Location = New Point(12, 79)
        Label1.Name = "Label1"
        Label1.Size = New Size(224, 30)
        Label1.TabIndex = 0
        Label1.Text = "Checkout Transaction" & vbCrLf
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Font = New Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label2.Location = New Point(24, 140)
        Label2.Name = "Label2"
        Label2.Size = New Size(140, 21)
        Label2.TabIndex = 1
        Label2.Text = "VEHICLE DETAILS"
        ' 
        ' VehicleIDtxt
        ' 
        VehicleIDtxt.Location = New Point(145, 182)
        VehicleIDtxt.Multiline = True
        VehicleIDtxt.Name = "VehicleIDtxt"
        VehicleIDtxt.Size = New Size(419, 29)
        VehicleIDtxt.TabIndex = 2
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Font = New Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label3.Location = New Point(24, 190)
        Label3.Name = "Label3"
        Label3.Size = New Size(91, 21)
        Label3.TabIndex = 3
        Label3.Text = "Vehicle ID:"
        ' 
        ' Label4
        ' 
        Label4.AutoSize = True
        Label4.Font = New Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label4.Location = New Point(24, 278)
        Label4.Name = "Label4"
        Label4.Size = New Size(64, 21)
        Label4.TabIndex = 4
        Label4.Text = "Spot ID:"
        ' 
        ' SpotIDtxt
        ' 
        SpotIDtxt.Location = New Point(99, 270)
        SpotIDtxt.Multiline = True
        SpotIDtxt.Name = "SpotIDtxt"
        SpotIDtxt.Size = New Size(137, 29)
        SpotIDtxt.TabIndex = 5
        ' 
        ' Label5
        ' 
        Label5.AutoSize = True
        Label5.Font = New Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label5.Location = New Point(24, 326)
        Label5.Name = "Label5"
        Label5.Size = New Size(165, 21)
        Label5.TabIndex = 6
        Label5.Text = "PARKING SUMMARY"
        ' 
        ' Label6
        ' 
        Label6.AutoSize = True
        Label6.Font = New Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label6.Location = New Point(24, 368)
        Label6.Name = "Label6"
        Label6.Size = New Size(64, 21)
        Label6.TabIndex = 7
        Label6.Text = "Time In:"
        ' 
        ' Label7
        ' 
        Label7.AutoSize = True
        Label7.Font = New Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label7.Location = New Point(282, 326)
        Label7.Name = "Label7"
        Label7.Size = New Size(77, 21)
        Label7.TabIndex = 9
        Label7.Text = "Time Out:"
        ' 
        ' Label8
        ' 
        Label8.AutoSize = True
        Label8.Font = New Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label8.Location = New Point(464, 326)
        Label8.Name = "Label8"
        Label8.Size = New Size(74, 21)
        Label8.TabIndex = 11
        Label8.Text = "Duration:"
        ' 
        ' DurationTxt
        ' 
        DurationTxt.Location = New Point(438, 355)
        DurationTxt.Multiline = True
        DurationTxt.Name = "DurationTxt"
        DurationTxt.Size = New Size(126, 34)
        DurationTxt.TabIndex = 12
        ' 
        ' TextBoxTimeOut
        ' 
        TextBoxTimeOut.Location = New Point(260, 355)
        TextBoxTimeOut.Multiline = True
        TextBoxTimeOut.Name = "TextBoxTimeOut"
        TextBoxTimeOut.Size = New Size(126, 34)
        TextBoxTimeOut.TabIndex = 13
        ' 
        ' Label9
        ' 
        Label9.AutoSize = True
        Label9.Font = New Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label9.Location = New Point(15, 417)
        Label9.Name = "Label9"
        Label9.Size = New Size(148, 21)
        Label9.TabIndex = 15
        Label9.Text = "FEE CALCULATION"
        ' 
        ' Label10
        ' 
        Label10.AutoSize = True
        Label10.Font = New Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label10.Location = New Point(11, 514)
        Label10.Name = "Label10"
        Label10.Size = New Size(97, 21)
        Label10.TabIndex = 16
        Label10.Text = "TOTAL DUE:"
        ' 
        ' TotalDueTxt
        ' 
        TotalDueTxt.Location = New Point(12, 549)
        TotalDueTxt.Multiline = True
        TotalDueTxt.Name = "TotalDueTxt"
        TotalDueTxt.Size = New Size(78, 28)
        TotalDueTxt.TabIndex = 17
        ' 
        ' Label11
        ' 
        Label11.AutoSize = True
        Label11.Font = New Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label11.Location = New Point(15, 462)
        Label11.Name = "Label11"
        Label11.Size = New Size(93, 21)
        Label11.TabIndex = 18
        Label11.Text = "Rate / Hour:"
        ' 
        ' Label12
        ' 
        Label12.AutoSize = True
        Label12.Font = New Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label12.Location = New Point(230, 417)
        Label12.Name = "Label12"
        Label12.Size = New Size(158, 21)
        Label12.TabIndex = 19
        Label12.Text = "PAYMENT METHOD"
        ' 
        ' Label13
        ' 
        Label13.AutoSize = True
        Label13.Font = New Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label13.Location = New Point(221, 467)
        Label13.Name = "Label13"
        Label13.Size = New Size(70, 21)
        Label13.TabIndex = 20
        Label13.Text = "Method"
        ' 
        ' Label14
        ' 
        Label14.AutoSize = True
        Label14.Font = New Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label14.Location = New Point(190, 516)
        Label14.Name = "Label14"
        Label14.Size = New Size(135, 21)
        Label14.TabIndex = 22
        Label14.Text = "Amount Recieved:"
        ' 
        ' TimeInTxt
        ' 
        TimeInTxt.Location = New Point(98, 355)
        TimeInTxt.Multiline = True
        TimeInTxt.Name = "TimeInTxt"
        TimeInTxt.Size = New Size(126, 34)
        TimeInTxt.TabIndex = 14
        ' 
        ' RateTxt
        ' 
        RateTxt.Location = New Point(114, 462)
        RateTxt.Multiline = True
        RateTxt.Name = "RateTxt"
        RateTxt.Size = New Size(78, 21)
        RateTxt.TabIndex = 23
        ' 
        ' AmountPaidTxt
        ' 
        AmountPaidTxt.Location = New Point(331, 516)
        AmountPaidTxt.Multiline = True
        AmountPaidTxt.Name = "AmountPaidTxt"
        AmountPaidTxt.Size = New Size(233, 34)
        AmountPaidTxt.TabIndex = 24
        ' 
        ' Label15
        ' 
        Label15.AutoSize = True
        Label15.Font = New Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label15.Location = New Point(190, 554)
        Label15.Name = "Label15"
        Label15.Size = New Size(98, 21)
        Label15.TabIndex = 25
        Label15.Text = "Change Due:"
        ' 
        ' Label16
        ' 
        Label16.AutoSize = True
        Label16.Font = New Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label16.Location = New Point(24, 230)
        Label16.Name = "Label16"
        Label16.Size = New Size(110, 21)
        Label16.TabIndex = 27
        Label16.Text = "Vehicle Type:"
        ' 
        ' VehicleTypeTxt
        ' 
        VehicleTypeTxt.Location = New Point(145, 230)
        VehicleTypeTxt.Multiline = True
        VehicleTypeTxt.Name = "VehicleTypeTxt"
        VehicleTypeTxt.Size = New Size(419, 29)
        VehicleTypeTxt.TabIndex = 28
        ' 
        ' BtnDone
        ' 
        BtnDone.BackColor = Color.Goldenrod
        BtnDone.FlatAppearance.BorderSize = 0
        BtnDone.FlatStyle = FlatStyle.Flat
        BtnDone.Font = New Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        BtnDone.ForeColor = Color.WhiteSmoke
        BtnDone.Location = New Point(162, 606)
        BtnDone.Name = "BtnDone"
        BtnDone.Size = New Size(224, 40)
        BtnDone.TabIndex = 29
        BtnDone.Text = "Check Out"
        BtnDone.UseVisualStyleBackColor = False
        ' 
        ' Panel1
        ' 
        Panel1.BackColor = Color.FromArgb(CByte(30), CByte(30), CByte(30))
        Panel1.Controls.Add(Label17)
        Panel1.Controls.Add(Label18)
        Panel1.Controls.Add(Label19)
        Panel1.Controls.Add(Label20)
        Panel1.Controls.Add(Label21)
        Panel1.Controls.Add(Label22)
        Panel1.Controls.Add(Label23)
        Panel1.Controls.Add(Label24)
        Panel1.Controls.Add(Label25)
        Panel1.Controls.Add(Label26)
        Panel1.Controls.Add(PictureBox1)
        Panel1.Location = New Point(1, 0)
        Panel1.Name = "Panel1"
        Panel1.Size = New Size(581, 76)
        Panel1.TabIndex = 30
        ' 
        ' Label17
        ' 
        Label17.AutoSize = True
        Label17.BackColor = Color.Transparent
        Label17.Font = New Font("Segoe UI", 14.25F, FontStyle.Bold)
        Label17.ForeColor = Color.Goldenrod
        Label17.Location = New Point(412, 21)
        Label17.Margin = New Padding(4, 0, 4, 0)
        Label17.Name = "Label17"
        Label17.Size = New Size(24, 25)
        Label17.TabIndex = 50
        Label17.Text = "B"
        ' 
        ' Label18
        ' 
        Label18.AutoSize = True
        Label18.BackColor = Color.Transparent
        Label18.Font = New Font("Segoe UI", 14.25F, FontStyle.Bold)
        Label18.ForeColor = Color.Goldenrod
        Label18.Location = New Point(211, 21)
        Label18.Margin = New Padding(4, 0, 4, 0)
        Label18.Name = "Label18"
        Label18.Size = New Size(24, 25)
        Label18.TabIndex = 44
        Label18.Text = "K"
        ' 
        ' Label19
        ' 
        Label19.AutoSize = True
        Label19.BackColor = Color.Transparent
        Label19.Font = New Font("Segoe UI", 14.25F, FontStyle.Bold)
        Label19.ForeColor = Color.Silver
        Label19.Location = New Point(377, 20)
        Label19.Margin = New Padding(4, 0, 4, 0)
        Label19.Name = "Label19"
        Label19.Size = New Size(26, 25)
        Label19.TabIndex = 49
        Label19.Text = "U"
        ' 
        ' Label20
        ' 
        Label20.AutoSize = True
        Label20.BackColor = Color.Transparent
        Label20.Font = New Font("Segoe UI", 14.25F, FontStyle.Bold)
        Label20.ForeColor = Color.Silver
        Label20.Location = New Point(120, 21)
        Label20.Margin = New Padding(4, 0, 4, 0)
        Label20.Name = "Label20"
        Label20.Size = New Size(24, 25)
        Label20.TabIndex = 41
        Label20.Text = "P"
        ' 
        ' Label21
        ' 
        Label21.AutoSize = True
        Label21.BackColor = Color.Transparent
        Label21.Font = New Font("Segoe UI", 14.25F, FontStyle.Bold)
        Label21.ForeColor = Color.Goldenrod
        Label21.Location = New Point(341, 21)
        Label21.Margin = New Padding(4, 0, 4, 0)
        Label21.Name = "Label21"
        Label21.Size = New Size(27, 25)
        Label21.TabIndex = 48
        Label21.Text = "H"
        ' 
        ' Label22
        ' 
        Label22.AutoSize = True
        Label22.BackColor = Color.Transparent
        Label22.Font = New Font("Segoe UI", 14.25F, FontStyle.Bold)
        Label22.ForeColor = Color.Goldenrod
        Label22.Location = New Point(146, 21)
        Label22.Margin = New Padding(4, 0, 4, 0)
        Label22.Name = "Label22"
        Label22.Size = New Size(25, 25)
        Label22.TabIndex = 42
        Label22.Text = "A"
        ' 
        ' Label23
        ' 
        Label23.AutoSize = True
        Label23.BackColor = Color.Transparent
        Label23.Font = New Font("Segoe UI", 14.25F, FontStyle.Bold)
        Label23.ForeColor = Color.Goldenrod
        Label23.Location = New Point(274, 21)
        Label23.Margin = New Padding(4, 0, 4, 0)
        Label23.Name = "Label23"
        Label23.Size = New Size(27, 25)
        Label23.TabIndex = 47
        Label23.Text = "N"
        ' 
        ' Label24
        ' 
        Label24.AutoSize = True
        Label24.BackColor = Color.Transparent
        Label24.Font = New Font("Segoe UI", 14.25F, FontStyle.Bold)
        Label24.ForeColor = Color.Goldenrod
        Label24.Location = New Point(246, 21)
        Label24.Margin = New Padding(4, 0, 4, 0)
        Label24.Name = "Label24"
        Label24.Size = New Size(18, 25)
        Label24.TabIndex = 43
        Label24.Text = "I"
        ' 
        ' Label25
        ' 
        Label25.AutoSize = True
        Label25.BackColor = Color.Transparent
        Label25.Font = New Font("Segoe UI", 14.25F, FontStyle.Bold)
        Label25.ForeColor = Color.Goldenrod
        Label25.Location = New Point(177, 21)
        Label25.Margin = New Padding(4, 0, 4, 0)
        Label25.Name = "Label25"
        Label25.Size = New Size(24, 25)
        Label25.TabIndex = 46
        Label25.Text = "R"
        ' 
        ' Label26
        ' 
        Label26.AutoSize = True
        Label26.BackColor = Color.Transparent
        Label26.Font = New Font("Segoe UI", 14.25F, FontStyle.Bold)
        Label26.ForeColor = Color.Silver
        Label26.Location = New Point(304, 21)
        Label26.Margin = New Padding(4, 0, 4, 0)
        Label26.Name = "Label26"
        Label26.Size = New Size(26, 25)
        Label26.TabIndex = 45
        Label26.Text = "G"
        ' 
        ' PictureBox1
        ' 
        PictureBox1.Image = CType(resources.GetObject("PictureBox1.Image"), Image)
        PictureBox1.Location = New Point(-15, -22)
        PictureBox1.Name = "PictureBox1"
        PictureBox1.Size = New Size(159, 112)
        PictureBox1.SizeMode = PictureBoxSizeMode.Zoom
        PictureBox1.TabIndex = 31
        PictureBox1.TabStop = False
        ' 
        ' ChangeDueTxt
        ' 
        ChangeDueTxt.Location = New Point(331, 556)
        ChangeDueTxt.Multiline = True
        ChangeDueTxt.Name = "ChangeDueTxt"
        ChangeDueTxt.Size = New Size(233, 32)
        ChangeDueTxt.TabIndex = 26
        ' 
        ' paymentcmb
        ' 
        paymentcmb.FormattingEnabled = True
        paymentcmb.Items.AddRange(New Object() {"CASH", "CASH", "CASH"})
        paymentcmb.Location = New Point(316, 465)
        paymentcmb.Name = "paymentcmb"
        paymentcmb.Size = New Size(121, 23)
        paymentcmb.TabIndex = 31
        ' 
        ' BillingForm
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = SystemColors.AppWorkspace
        ClientSize = New Size(579, 658)
        Controls.Add(paymentcmb)
        Controls.Add(Panel1)
        Controls.Add(BtnDone)
        Controls.Add(VehicleTypeTxt)
        Controls.Add(Label16)
        Controls.Add(ChangeDueTxt)
        Controls.Add(Label15)
        Controls.Add(AmountPaidTxt)
        Controls.Add(RateTxt)
        Controls.Add(Label14)
        Controls.Add(Label13)
        Controls.Add(Label12)
        Controls.Add(Label11)
        Controls.Add(TotalDueTxt)
        Controls.Add(Label10)
        Controls.Add(Label9)
        Controls.Add(TimeInTxt)
        Controls.Add(TextBoxTimeOut)
        Controls.Add(DurationTxt)
        Controls.Add(Label8)
        Controls.Add(Label7)
        Controls.Add(Label6)
        Controls.Add(Label5)
        Controls.Add(SpotIDtxt)
        Controls.Add(Label4)
        Controls.Add(Label3)
        Controls.Add(VehicleIDtxt)
        Controls.Add(Label2)
        Controls.Add(Label1)
        ForeColor = SystemColors.ControlText
        Name = "BillingForm"
        StartPosition = FormStartPosition.CenterScreen
        Text = "BillingForm"
        Panel1.ResumeLayout(False)
        Panel1.PerformLayout()
        CType(PictureBox1, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents Label1 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents VehicleIDtxt As TextBox
    Friend WithEvents Label3 As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents SpotIDtxt As TextBox
    Friend WithEvents Label5 As Label
    Friend WithEvents Label6 As Label
    Friend WithEvents Label7 As Label
    Friend WithEvents Label8 As Label
    Friend WithEvents DurationTxt As TextBox
    Friend WithEvents TextBoxTimeOut As TextBox
    Friend WithEvents Label9 As Label
    Friend WithEvents Label10 As Label
    Friend WithEvents TotalDueTxt As TextBox
    Friend WithEvents Label11 As Label
    Friend WithEvents Label12 As Label
    Friend WithEvents Label13 As Label
    Friend WithEvents Label14 As Label
    Friend WithEvents TimeInTxt As TextBox
    Friend WithEvents RateTxt As TextBox
    Friend WithEvents AmountPaidTxt As TextBox
    Friend WithEvents Label15 As Label
    Friend WithEvents Label16 As Label
    Friend WithEvents VehicleTypeTxt As TextBox
    Friend WithEvents BtnDone As Button
    Friend WithEvents Panel1 As Panel
    Friend WithEvents Label17 As Label
    Friend WithEvents Label18 As Label
    Friend WithEvents Label19 As Label
    Friend WithEvents Label20 As Label
    Friend WithEvents Label21 As Label
    Friend WithEvents Label22 As Label
    Friend WithEvents Label23 As Label
    Friend WithEvents Label24 As Label
    Friend WithEvents Label25 As Label
    Friend WithEvents Label26 As Label
    Friend WithEvents PictureBox1 As PictureBox
    Friend WithEvents ChangeDueTxt As TextBox
    Friend WithEvents paymentcmb As ComboBox
End Class
