<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Form7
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
        Label1 = New Label()
        Label2 = New Label()
        Label3 = New Label()
        Label4 = New Label()
        Label5 = New Label()
        Label6 = New Label()
        Label7 = New Label()
        txtIdParkir = New TextBox()
        txtPlatNomor = New TextBox()
        txtMerk = New TextBox()
        cmbJenis = New ComboBox()
        DateTimePicker1 = New DateTimePicker()
        btnSimpan = New Button()
        Panel1 = New Panel()
        lblTiketId = New Label()
        lblTiketNo = New Label()
        Label8 = New Label()
        Label16 = New Label()
        lblTiketPlat = New Label()
        Label13 = New Label()
        lblTiketWaktu = New Label()
        lblTiketMerk = New Label()
        lblTiketJenis = New Label()
        Label9 = New Label()
        label = New Label()
        Panel2 = New Panel()
        Panel1.SuspendLayout()
        SuspendLayout()
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Font = New Font("Sans Serif Collection", 28.1999989F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label1.Location = New Point(90, 23)
        Label1.Name = "Label1"
        Label1.Size = New Size(406, 159)
        Label1.TabIndex = 0
        Label1.Text = "PARKIR MASUK"
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Font = New Font("Sans Serif Collection", 28.1999989F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label2.Location = New Point(651, 23)
        Label2.Name = "Label2"
        Label2.Size = New Size(589, 159)
        Label2.TabIndex = 1
        Label2.Text = "TARIF PERTAMA PARKIR"
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Location = New Point(90, 199)
        Label3.Name = "Label3"
        Label3.Size = New Size(64, 20)
        Label3.TabIndex = 2
        Label3.Text = "ID Parkir"
        ' 
        ' Label4
        ' 
        Label4.AutoSize = True
        Label4.Location = New Point(90, 256)
        Label4.Name = "Label4"
        Label4.Size = New Size(85, 20)
        Label4.TabIndex = 3
        Label4.Text = "Plat Nomor"
        ' 
        ' Label5
        ' 
        Label5.AutoSize = True
        Label5.Location = New Point(90, 364)
        Label5.Name = "Label5"
        Label5.Size = New Size(42, 20)
        Label5.TabIndex = 5
        Label5.Text = "Merk"
        ' 
        ' Label6
        ' 
        Label6.AutoSize = True
        Label6.Location = New Point(90, 307)
        Label6.Name = "Label6"
        Label6.Size = New Size(40, 20)
        Label6.TabIndex = 4
        Label6.Text = "Jenis"
        ' 
        ' Label7
        ' 
        Label7.AutoSize = True
        Label7.Location = New Point(90, 427)
        Label7.Name = "Label7"
        Label7.Size = New Size(51, 20)
        Label7.TabIndex = 6
        Label7.Text = "Masuk"
        ' 
        ' txtIdParkir
        ' 
        txtIdParkir.Location = New Point(221, 192)
        txtIdParkir.Name = "txtIdParkir"
        txtIdParkir.ReadOnly = True
        txtIdParkir.Size = New Size(193, 27)
        txtIdParkir.TabIndex = 7
        ' 
        ' txtPlatNomor
        ' 
        txtPlatNomor.Location = New Point(221, 249)
        txtPlatNomor.Name = "txtPlatNomor"
        txtPlatNomor.Size = New Size(193, 27)
        txtPlatNomor.TabIndex = 8
        ' 
        ' txtMerk
        ' 
        txtMerk.Location = New Point(221, 357)
        txtMerk.Name = "txtMerk"
        txtMerk.Size = New Size(193, 27)
        txtMerk.TabIndex = 9
        ' 
        ' cmbJenis
        ' 
        cmbJenis.FormattingEnabled = True
        cmbJenis.Items.AddRange(New Object() {"Motor", "Mobil"})
        cmbJenis.Location = New Point(221, 299)
        cmbJenis.Name = "cmbJenis"
        cmbJenis.Size = New Size(193, 28)
        cmbJenis.TabIndex = 10
        ' 
        ' DateTimePicker1
        ' 
        DateTimePicker1.CustomFormat = "dd MMMM yyyy HH:mm"
        DateTimePicker1.Format = DateTimePickerFormat.Custom
        DateTimePicker1.Location = New Point(221, 420)
        DateTimePicker1.Name = "DateTimePicker1"
        DateTimePicker1.Size = New Size(261, 27)
        DateTimePicker1.TabIndex = 11
        ' 
        ' btnSimpan
        ' 
        btnSimpan.Location = New Point(221, 492)
        btnSimpan.Name = "btnSimpan"
        btnSimpan.Size = New Size(94, 29)
        btnSimpan.TabIndex = 12
        btnSimpan.Text = "Simpan"
        btnSimpan.UseVisualStyleBackColor = True
        ' 
        ' Panel1
        ' 
        Panel1.BorderStyle = BorderStyle.FixedSingle
        Panel1.Controls.Add(Panel2)
        Panel1.Controls.Add(lblTiketId)
        Panel1.Controls.Add(lblTiketNo)
        Panel1.Controls.Add(Label8)
        Panel1.Controls.Add(Label16)
        Panel1.Controls.Add(lblTiketPlat)
        Panel1.Controls.Add(Label13)
        Panel1.Controls.Add(lblTiketWaktu)
        Panel1.Controls.Add(lblTiketMerk)
        Panel1.Controls.Add(lblTiketJenis)
        Panel1.Controls.Add(Label9)
        Panel1.Controls.Add(label)
        Panel1.Location = New Point(707, 199)
        Panel1.Name = "Panel1"
        Panel1.Size = New Size(460, 288)
        Panel1.TabIndex = 13
        ' 
        ' lblTiketId
        ' 
        lblTiketId.AutoSize = True
        lblTiketId.Location = New Point(308, 127)
        lblTiketId.Name = "lblTiketId"
        lblTiketId.Size = New Size(15, 20)
        lblTiketId.TabIndex = 21
        lblTiketId.Text = "-"
        ' 
        ' lblTiketNo
        ' 
        lblTiketNo.AutoSize = True
        lblTiketNo.Location = New Point(67, 128)
        lblTiketNo.Name = "lblTiketNo"
        lblTiketNo.Size = New Size(15, 20)
        lblTiketNo.TabIndex = 20
        lblTiketNo.Text = "-"
        ' 
        ' Label8
        ' 
        Label8.AutoSize = True
        Label8.Location = New Point(308, 108)
        Label8.Name = "Label8"
        Label8.Size = New Size(76, 20)
        Label8.TabIndex = 19
        Label8.Text = "ID PARKIR"
        ' 
        ' Label16
        ' 
        Label16.AutoSize = True
        Label16.Location = New Point(0, 67)
        Label16.Name = "Label16"
        Label16.Size = New Size(459, 20)
        Label16.TabIndex = 17
        Label16.Text = "============================================="
        ' 
        ' lblTiketPlat
        ' 
        lblTiketPlat.Font = New Font("Sans Serif Collection", 16.1999989F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lblTiketPlat.Location = New Point(132, 147)
        lblTiketPlat.Name = "lblTiketPlat"
        lblTiketPlat.Size = New Size(219, 59)
        lblTiketPlat.TabIndex = 16
        lblTiketPlat.Text = "PLAT NOMOR"
        ' 
        ' Label13
        ' 
        Label13.AutoSize = True
        Label13.Location = New Point(169, 255)
        Label13.Name = "Label13"
        Label13.Size = New Size(59, 20)
        Label13.TabIndex = 15
        Label13.Text = "MASUK"
        ' 
        ' lblTiketWaktu
        ' 
        lblTiketWaktu.AutoSize = True
        lblTiketWaktu.Location = New Point(27, 255)
        lblTiketWaktu.Name = "lblTiketWaktu"
        lblTiketWaktu.Size = New Size(113, 20)
        lblTiketWaktu.TabIndex = 14
        lblTiketWaktu.Text = "WAKTU MASUK"
        ' 
        ' lblTiketMerk
        ' 
        lblTiketMerk.AutoSize = True
        lblTiketMerk.Location = New Point(365, 221)
        lblTiketMerk.Name = "lblTiketMerk"
        lblTiketMerk.Size = New Size(48, 20)
        lblTiketMerk.TabIndex = 4
        lblTiketMerk.Text = "MERK"
        ' 
        ' lblTiketJenis
        ' 
        lblTiketJenis.AutoSize = True
        lblTiketJenis.Location = New Point(270, 221)
        lblTiketJenis.Name = "lblTiketJenis"
        lblTiketJenis.Size = New Size(45, 20)
        lblTiketJenis.TabIndex = 3
        lblTiketJenis.Text = "JENIS"
        ' 
        ' Label9
        ' 
        Label9.AutoSize = True
        Label9.Location = New Point(67, 108)
        Label9.Name = "Label9"
        Label9.Size = New Size(86, 20)
        Label9.TabIndex = 1
        Label9.Text = "NO. PARKIR"
        ' 
        ' label
        ' 
        label.Font = New Font("Sans Serif Collection", 13.8F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        label.Location = New Point(106, 23)
        label.Name = "label"
        label.Size = New Size(278, 54)
        label.TabIndex = 0
        label.Text = "TIKET PARKIR MASUK"
        ' 
        ' Panel2
        ' 
        Panel2.BackColor = SystemColors.ActiveCaptionText
        Panel2.Cursor = Cursors.SizeAll
        Panel2.Location = New Point(3, 245)
        Panel2.Name = "Panel2"
        Panel2.Size = New Size(456, 2)
        Panel2.TabIndex = 22
        ' 
        ' Form7
        ' 
        AutoScaleDimensions = New SizeF(8F, 20F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(1280, 638)
        Controls.Add(Panel1)
        Controls.Add(btnSimpan)
        Controls.Add(DateTimePicker1)
        Controls.Add(cmbJenis)
        Controls.Add(txtMerk)
        Controls.Add(txtPlatNomor)
        Controls.Add(txtIdParkir)
        Controls.Add(Label7)
        Controls.Add(Label5)
        Controls.Add(Label6)
        Controls.Add(Label4)
        Controls.Add(Label3)
        Controls.Add(Label2)
        Controls.Add(Label1)
        Name = "Form7"
        Text = "Form7"
        Panel1.ResumeLayout(False)
        Panel1.PerformLayout()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents Label1 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents Label5 As Label
    Friend WithEvents Label6 As Label
    Friend WithEvents Label7 As Label
    Friend WithEvents txtIdParkir As TextBox
    Friend WithEvents txtPlatNomor As TextBox
    Friend WithEvents txtMerk As TextBox
    Friend WithEvents cmbJenis As ComboBox
    Friend WithEvents DateTimePicker1 As DateTimePicker
    Friend WithEvents btnSimpan As Button
    Friend WithEvents Panel1 As Panel
    Friend WithEvents Label9 As Label
    Friend WithEvents label As Label
    Friend WithEvents lblTiketPlat As Label
    Friend WithEvents Label13 As Label
    Friend WithEvents lblTiketWaktu As Label
    Friend WithEvents lblTiketMerk As Label
    Friend WithEvents lblTiketJenis As Label
    Friend WithEvents Label16 As Label
    Friend WithEvents Label8 As Label
    Friend WithEvents lblTiketId As Label
    Friend WithEvents lblTiketNo As Label
    Friend WithEvents Panel2 As Panel
End Class
