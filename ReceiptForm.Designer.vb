<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class ReceiptForm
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(ReceiptForm))
        lblVehicle = New Label()
        PictureBoxQR = New PictureBox()
        lblSpot = New Label()
        lblType = New Label()
        lblTimeIn = New Label()
        lblTimeOut = New Label()
        lblTotal = New Label()
        PictureBox1 = New PictureBox()
        Label1 = New Label()
        Label2 = New Label()
        Label3 = New Label()
        Label4 = New Label()
        Label5 = New Label()
        Label6 = New Label()
        Label7 = New Label()
        Label8 = New Label()
        Label9 = New Label()
        Label10 = New Label()
        Label11 = New Label()
        Label12 = New Label()
        Label14 = New Label()
        Label15 = New Label()
        Label16 = New Label()
        Label17 = New Label()
        Label18 = New Label()
        Label13 = New Label()
        lblTransID = New Label()
        lblDate = New Label()
        Label21 = New Label()
        lblTime = New Label()
        lblDuration = New Label()
        lblRate = New Label()
        lblAmountPaid = New Label()
        lblChange = New Label()
        BtnConfirm = New Button()
        CType(PictureBoxQR, ComponentModel.ISupportInitialize).BeginInit()
        CType(PictureBox1, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' lblVehicle
        ' 
        lblVehicle.AutoSize = True
        lblVehicle.BackColor = Color.Silver
        lblVehicle.Font = New Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        lblVehicle.ForeColor = Color.Black
        lblVehicle.Location = New Point(405, 411)
        lblVehicle.Name = "lblVehicle"
        lblVehicle.Size = New Size(48, 15)
        lblVehicle.TabIndex = 0
        lblVehicle.Text = "ACV223"
        ' 
        ' PictureBoxQR
        ' 
        PictureBoxQR.Location = New Point(117, 625)
        PictureBoxQR.Name = "PictureBoxQR"
        PictureBoxQR.Size = New Size(271, 196)
        PictureBoxQR.SizeMode = PictureBoxSizeMode.Zoom
        PictureBoxQR.TabIndex = 1
        PictureBoxQR.TabStop = False
        ' 
        ' lblSpot
        ' 
        lblSpot.AutoSize = True
        lblSpot.BackColor = Color.Silver
        lblSpot.Location = New Point(405, 430)
        lblSpot.Name = "lblSpot"
        lblSpot.Size = New Size(41, 15)
        lblSpot.TabIndex = 3
        lblSpot.Text = "Label2"
        ' 
        ' lblType
        ' 
        lblType.AutoSize = True
        lblType.BackColor = Color.Silver
        lblType.Location = New Point(404, 449)
        lblType.Name = "lblType"
        lblType.Size = New Size(41, 15)
        lblType.TabIndex = 4
        lblType.Text = "Label3"
        ' 
        ' lblTimeIn
        ' 
        lblTimeIn.AutoSize = True
        lblTimeIn.BackColor = Color.Silver
        lblTimeIn.Location = New Point(404, 466)
        lblTimeIn.Name = "lblTimeIn"
        lblTimeIn.Size = New Size(41, 15)
        lblTimeIn.TabIndex = 5
        lblTimeIn.Text = "Label4"
        ' 
        ' lblTimeOut
        ' 
        lblTimeOut.AutoSize = True
        lblTimeOut.BackColor = Color.Silver
        lblTimeOut.Location = New Point(404, 485)
        lblTimeOut.Name = "lblTimeOut"
        lblTimeOut.Size = New Size(41, 15)
        lblTimeOut.TabIndex = 6
        lblTimeOut.Text = "Label5"
        ' 
        ' lblTotal
        ' 
        lblTotal.AutoSize = True
        lblTotal.BackColor = Color.Silver
        lblTotal.Location = New Point(404, 577)
        lblTotal.Name = "lblTotal"
        lblTotal.Size = New Size(41, 15)
        lblTotal.TabIndex = 7
        lblTotal.Text = "Label6"
        ' 
        ' PictureBox1
        ' 
        PictureBox1.Image = CType(resources.GetObject("PictureBox1.Image"), Image)
        PictureBox1.Location = New Point(15, 12)
        PictureBox1.Name = "PictureBox1"
        PictureBox1.Size = New Size(438, 229)
        PictureBox1.SizeMode = PictureBoxSizeMode.Zoom
        PictureBox1.TabIndex = 8
        PictureBox1.TabStop = False
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Font = New Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label1.Location = New Point(129, 209)
        Label1.Name = "Label1"
        Label1.Size = New Size(217, 32)
        Label1.TabIndex = 9
        Label1.Text = "OFFICIAL RECIEPT"
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Font = New Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label2.Location = New Point(143, 252)
        Label2.Name = "Label2"
        Label2.Size = New Size(186, 17)
        Label2.TabIndex = 10
        Label2.Text = "Thankyou For Parking With Us!"
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.BackColor = Color.Transparent
        Label3.Font = New Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label3.ForeColor = Color.Goldenrod
        Label3.Location = New Point(117, 235)
        Label3.Name = "Label3"
        Label3.Size = New Size(238, 17)
        Label3.TabIndex = 11
        Label3.Text = "______________________________________________"
        ' 
        ' Label4
        ' 
        Label4.AutoSize = True
        Label4.Font = New Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label4.Location = New Point(24, 292)
        Label4.Name = "Label4"
        Label4.Size = New Size(197, 20)
        Label4.TabIndex = 12
        Label4.Text = "TRANSACTION SUMMARY"
        ' 
        ' Label5
        ' 
        Label5.AutoSize = True
        Label5.Font = New Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label5.Location = New Point(24, 322)
        Label5.Name = "Label5"
        Label5.Size = New Size(93, 17)
        Label5.TabIndex = 13
        Label5.Text = "Transaction ID:"
        ' 
        ' Label6
        ' 
        Label6.AutoSize = True
        Label6.Font = New Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label6.Location = New Point(24, 344)
        Label6.Name = "Label6"
        Label6.Size = New Size(38, 17)
        Label6.TabIndex = 14
        Label6.Text = "Date:"
        ' 
        ' Label7
        ' 
        Label7.AutoSize = True
        Label7.Font = New Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label7.Location = New Point(23, 380)
        Label7.Name = "Label7"
        Label7.Size = New Size(131, 20)
        Label7.TabIndex = 15
        Label7.Text = "VEHICLE DETAILS"
        ' 
        ' Label8
        ' 
        Label8.AutoSize = True
        Label8.Font = New Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label8.Location = New Point(23, 409)
        Label8.Name = "Label8"
        Label8.Size = New Size(67, 17)
        Label8.TabIndex = 16
        Label8.Text = "Vehicle ID:"
        ' 
        ' Label9
        ' 
        Label9.AutoSize = True
        Label9.Font = New Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label9.Location = New Point(22, 464)
        Label9.Name = "Label9"
        Label9.Size = New Size(53, 17)
        Label9.TabIndex = 17
        Label9.Text = "Time In:"
        ' 
        ' Label10
        ' 
        Label10.AutoSize = True
        Label10.Font = New Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label10.Location = New Point(22, 508)
        Label10.Name = "Label10"
        Label10.Size = New Size(181, 20)
        Label10.TabIndex = 18
        Label10.Text = "PAYMENT BREAKDOWN"
        ' 
        ' Label11
        ' 
        Label11.AutoSize = True
        Label11.Font = New Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label11.Location = New Point(21, 534)
        Label11.Name = "Label11"
        Label11.Size = New Size(58, 17)
        Label11.TabIndex = 19
        Label11.Text = "Duration"
        ' 
        ' Label12
        ' 
        Label12.AutoSize = True
        Label12.Font = New Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label12.Location = New Point(21, 555)
        Label12.Name = "Label12"
        Label12.Size = New Size(68, 17)
        Label12.TabIndex = 20
        Label12.Text = "Rate/Hour"
        ' 
        ' Label14
        ' 
        Label14.AutoSize = True
        Label14.Font = New Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label14.Location = New Point(22, 575)
        Label14.Name = "Label14"
        Label14.Size = New Size(63, 17)
        Label14.TabIndex = 22
        Label14.Text = "Total Due"
        ' 
        ' Label15
        ' 
        Label15.AutoSize = True
        Label15.Font = New Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label15.Location = New Point(22, 595)
        Label15.Name = "Label15"
        Label15.Size = New Size(82, 17)
        Label15.TabIndex = 23
        Label15.Text = "Amount Paid"
        ' 
        ' Label16
        ' 
        Label16.AutoSize = True
        Label16.Font = New Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label16.Location = New Point(20, 483)
        Label16.Name = "Label16"
        Label16.Size = New Size(64, 17)
        Label16.TabIndex = 24
        Label16.Text = "Time Out:"
        ' 
        ' Label17
        ' 
        Label17.AutoSize = True
        Label17.Font = New Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label17.Location = New Point(23, 428)
        Label17.Name = "Label17"
        Label17.Size = New Size(54, 17)
        Label17.TabIndex = 25
        Label17.Text = "Spot ID:"
        ' 
        ' Label18
        ' 
        Label18.AutoSize = True
        Label18.Font = New Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label18.Location = New Point(22, 447)
        Label18.Name = "Label18"
        Label18.Size = New Size(80, 17)
        Label18.TabIndex = 26
        Label18.Text = "Vehicle type:"
        ' 
        ' Label13
        ' 
        Label13.AutoSize = True
        Label13.Font = New Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label13.Location = New Point(22, 612)
        Label13.Name = "Label13"
        Label13.Size = New Size(79, 17)
        Label13.TabIndex = 27
        Label13.Text = "Change Due"
        ' 
        ' lblTransID
        ' 
        lblTransID.AutoSize = True
        lblTransID.BackColor = Color.Silver
        lblTransID.Location = New Point(404, 324)
        lblTransID.Name = "lblTransID"
        lblTransID.Size = New Size(41, 15)
        lblTransID.TabIndex = 28
        lblTransID.Text = "Label2"
        ' 
        ' lblDate
        ' 
        lblDate.AutoSize = True
        lblDate.BackColor = Color.Silver
        lblDate.Location = New Point(404, 346)
        lblDate.Name = "lblDate"
        lblDate.Size = New Size(41, 15)
        lblDate.TabIndex = 29
        lblDate.Text = "Label2"
        ' 
        ' Label21
        ' 
        Label21.AutoSize = True
        Label21.Font = New Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label21.Location = New Point(24, 363)
        Label21.Name = "Label21"
        Label21.Size = New Size(39, 17)
        Label21.TabIndex = 30
        Label21.Text = "Time:"
        ' 
        ' lblTime
        ' 
        lblTime.AutoSize = True
        lblTime.BackColor = Color.Silver
        lblTime.Location = New Point(404, 365)
        lblTime.Name = "lblTime"
        lblTime.Size = New Size(41, 15)
        lblTime.TabIndex = 31
        lblTime.Text = "Label2"
        ' 
        ' lblDuration
        ' 
        lblDuration.AutoSize = True
        lblDuration.BackColor = Color.Silver
        lblDuration.Location = New Point(404, 536)
        lblDuration.Name = "lblDuration"
        lblDuration.Size = New Size(41, 15)
        lblDuration.TabIndex = 32
        lblDuration.Text = "Label5"
        ' 
        ' lblRate
        ' 
        lblRate.AutoSize = True
        lblRate.BackColor = Color.Silver
        lblRate.Location = New Point(404, 557)
        lblRate.Name = "lblRate"
        lblRate.Size = New Size(41, 15)
        lblRate.TabIndex = 33
        lblRate.Text = "Label5"
        ' 
        ' lblAmountPaid
        ' 
        lblAmountPaid.AutoSize = True
        lblAmountPaid.BackColor = Color.Silver
        lblAmountPaid.Location = New Point(404, 597)
        lblAmountPaid.Name = "lblAmountPaid"
        lblAmountPaid.Size = New Size(41, 15)
        lblAmountPaid.TabIndex = 34
        lblAmountPaid.Text = "Label6"
        ' 
        ' lblChange
        ' 
        lblChange.AutoSize = True
        lblChange.BackColor = Color.Silver
        lblChange.Location = New Point(404, 614)
        lblChange.Name = "lblChange"
        lblChange.Size = New Size(41, 15)
        lblChange.TabIndex = 35
        lblChange.Text = "Label6"
        ' 
        ' BtnConfirm
        ' 
        BtnConfirm.BackColor = Color.Goldenrod
        BtnConfirm.FlatAppearance.BorderSize = 0
        BtnConfirm.FlatStyle = FlatStyle.Flat
        BtnConfirm.Font = New Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        BtnConfirm.ForeColor = Color.WhiteSmoke
        BtnConfirm.Location = New Point(143, 827)
        BtnConfirm.Name = "BtnConfirm"
        BtnConfirm.Size = New Size(224, 40)
        BtnConfirm.TabIndex = 36
        BtnConfirm.Text = "Check Out"
        BtnConfirm.UseVisualStyleBackColor = False
        ' 
        ' ReceiptForm
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = SystemColors.ControlDark
        ClientSize = New Size(496, 871)
        Controls.Add(BtnConfirm)
        Controls.Add(lblChange)
        Controls.Add(lblAmountPaid)
        Controls.Add(lblRate)
        Controls.Add(lblDuration)
        Controls.Add(lblTime)
        Controls.Add(Label21)
        Controls.Add(lblDate)
        Controls.Add(lblTransID)
        Controls.Add(Label13)
        Controls.Add(Label18)
        Controls.Add(Label17)
        Controls.Add(Label16)
        Controls.Add(Label15)
        Controls.Add(Label14)
        Controls.Add(Label12)
        Controls.Add(Label11)
        Controls.Add(Label10)
        Controls.Add(Label9)
        Controls.Add(Label8)
        Controls.Add(Label7)
        Controls.Add(Label6)
        Controls.Add(Label5)
        Controls.Add(Label4)
        Controls.Add(Label3)
        Controls.Add(Label2)
        Controls.Add(Label1)
        Controls.Add(lblTotal)
        Controls.Add(lblTimeOut)
        Controls.Add(lblTimeIn)
        Controls.Add(lblType)
        Controls.Add(lblSpot)
        Controls.Add(PictureBoxQR)
        Controls.Add(lblVehicle)
        Controls.Add(PictureBox1)
        Name = "ReceiptForm"
        StartPosition = FormStartPosition.CenterScreen
        Text = "ReceiptForm"
        CType(PictureBoxQR, ComponentModel.ISupportInitialize).EndInit()
        CType(PictureBox1, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents lblVehicle As Label
    Friend WithEvents PictureBoxQR As PictureBox
    Friend WithEvents lblSpot As Label
    Friend WithEvents lblType As Label
    Friend WithEvents lblTimeIn As Label
    Friend WithEvents lblTimeOut As Label
    Friend WithEvents lblTotal As Label
    Friend WithEvents PictureBox1 As PictureBox
    Friend WithEvents Label1 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents Label5 As Label
    Friend WithEvents Label6 As Label
    Friend WithEvents Label7 As Label
    Friend WithEvents Label8 As Label
    Friend WithEvents Label9 As Label
    Friend WithEvents Label10 As Label
    Friend WithEvents Label11 As Label
    Friend WithEvents Label12 As Label
    Friend WithEvents Label14 As Label
    Friend WithEvents Label15 As Label
    Friend WithEvents Label16 As Label
    Friend WithEvents Label17 As Label
    Friend WithEvents Label18 As Label
    Friend WithEvents Label13 As Label
    Friend WithEvents lblTransID As Label
    Friend WithEvents lblDate As Label
    Friend WithEvents Label21 As Label
    Friend WithEvents lblTime As Label
    Friend WithEvents lblDuration As Label
    Friend WithEvents lblRate As Label
    Friend WithEvents lblAmountPaid As Label
    Friend WithEvents lblChange As Label
    Friend WithEvents BtnConfirm As Button
End Class
