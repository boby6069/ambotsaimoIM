<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class UC_DATAINPUT
    Inherits System.Windows.Forms.UserControl

    'UserControl overrides dispose to clean up the component list.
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
        Panel1 = New Panel()
        VehicleTypeCmb = New ComboBox()
        LabelTimeIn = New Label()
        Savebtn = New Button()
        VehicleIDtxt = New TextBox()
        Label3 = New Label()
        Label2 = New Label()
        Label1 = New Label()
        Label4 = New Label()
        LabelSection = New Label()
        CheckoutBtn = New Button()
        Panel1.SuspendLayout()
        SuspendLayout()
        ' 
        ' Panel1
        ' 
        Panel1.BackColor = Color.Snow
        Panel1.Controls.Add(VehicleTypeCmb)
        Panel1.Controls.Add(LabelTimeIn)
        Panel1.Controls.Add(Savebtn)
        Panel1.Controls.Add(VehicleIDtxt)
        Panel1.Controls.Add(Label3)
        Panel1.Controls.Add(Label2)
        Panel1.Controls.Add(Label1)
        Panel1.ForeColor = Color.Black
        Panel1.Location = New Point(28, 164)
        Panel1.Name = "Panel1"
        Panel1.Size = New Size(287, 201)
        Panel1.TabIndex = 0
        ' 
        ' VehicleTypeCmb
        ' 
        VehicleTypeCmb.DropDownStyle = ComboBoxStyle.DropDownList
        VehicleTypeCmb.FormattingEnabled = True
        VehicleTypeCmb.Items.AddRange(New Object() {"TRUCK", "MOTOR", "JEEP", "AUTO", "6WHEELERS ", "10WHELLERS", "15TON TRUCK"})
        VehicleTypeCmb.Location = New Point(124, 29)
        VehicleTypeCmb.Name = "VehicleTypeCmb"
        VehicleTypeCmb.Size = New Size(121, 23)
        VehicleTypeCmb.TabIndex = 10
        ' 
        ' LabelTimeIn
        ' 
        LabelTimeIn.AutoSize = True
        LabelTimeIn.Font = New Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        LabelTimeIn.ForeColor = Color.Black
        LabelTimeIn.Location = New Point(22, 114)
        LabelTimeIn.Name = "LabelTimeIn"
        LabelTimeIn.Size = New Size(64, 21)
        LabelTimeIn.TabIndex = 9
        LabelTimeIn.Text = "Time in:"
        ' 
        ' Savebtn
        ' 
        Savebtn.BackColor = Color.ForestGreen
        Savebtn.FlatAppearance.BorderSize = 0
        Savebtn.FlatStyle = FlatStyle.Flat
        Savebtn.Location = New Point(3, 161)
        Savebtn.Name = "Savebtn"
        Savebtn.Size = New Size(80, 37)
        Savebtn.TabIndex = 8
        Savebtn.Text = "Save"
        Savebtn.UseVisualStyleBackColor = False
        ' 
        ' VehicleIDtxt
        ' 
        VehicleIDtxt.Location = New Point(124, 75)
        VehicleIDtxt.Name = "VehicleIDtxt"
        VehicleIDtxt.Size = New Size(134, 23)
        VehicleIDtxt.TabIndex = 4
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Font = New Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label3.ForeColor = Color.Black
        Label3.Location = New Point(22, 215)
        Label3.Name = "Label3"
        Label3.Size = New Size(0, 21)
        Label3.TabIndex = 2
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Font = New Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label2.ForeColor = Color.Black
        Label2.Location = New Point(22, 75)
        Label2.Name = "Label2"
        Label2.Size = New Size(78, 21)
        Label2.TabIndex = 1
        Label2.Text = "Vehicle ID"
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Font = New Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label1.ForeColor = Color.Black
        Label1.Location = New Point(22, 31)
        Label1.Name = "Label1"
        Label1.Size = New Size(95, 21)
        Label1.TabIndex = 0
        Label1.Text = "Vehicle Type"
        ' 
        ' Label4
        ' 
        Label4.AutoSize = True
        Label4.BackColor = Color.Transparent
        Label4.Font = New Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label4.ForeColor = Color.Goldenrod
        Label4.Location = New Point(115, 11)
        Label4.Name = "Label4"
        Label4.Size = New Size(142, 32)
        Label4.TabIndex = 6
        Label4.Text = "Spot Status"
        ' 
        ' LabelSection
        ' 
        LabelSection.AutoSize = True
        LabelSection.BackColor = Color.Transparent
        LabelSection.Font = New Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        LabelSection.ForeColor = Color.Goldenrod
        LabelSection.Location = New Point(28, 102)
        LabelSection.Name = "LabelSection"
        LabelSection.Size = New Size(0, 32)
        LabelSection.TabIndex = 7
        ' 
        ' CheckoutBtn
        ' 
        CheckoutBtn.Font = New Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        CheckoutBtn.ForeColor = Color.Black
        CheckoutBtn.Location = New Point(83, 403)
        CheckoutBtn.Name = "CheckoutBtn"
        CheckoutBtn.Size = New Size(203, 31)
        CheckoutBtn.TabIndex = 13
        CheckoutBtn.Text = "Proceed to check - out"
        CheckoutBtn.UseVisualStyleBackColor = True
        ' 
        ' UC_DATAINPUT
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.FromArgb(CByte(30), CByte(30), CByte(30))
        Controls.Add(CheckoutBtn)
        Controls.Add(LabelSection)
        Controls.Add(Label4)
        Controls.Add(Panel1)
        Name = "UC_DATAINPUT"
        Size = New Size(368, 472)
        Panel1.ResumeLayout(False)
        Panel1.PerformLayout()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents Panel1 As Panel
    Friend WithEvents VehicleIDtxt As TextBox
    Friend WithEvents Label3 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents Label1 As Label
    Friend WithEvents AvailableBtn As Button
    Friend WithEvents Label4 As Label
    Friend WithEvents LabelSection As Label
    Friend WithEvents Savebtn As Button
    Friend WithEvents LabelTimeIn As Label
    Friend WithEvents VehicleTypeCmb As ComboBox
    Friend WithEvents CheckoutBtn As Button

End Class
