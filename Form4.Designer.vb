<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Form4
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
        DataGridView1 = New DataGridView()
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
        dateKeluar = New DateTimePicker()
        Label8 = New Label()
        lblNominal = New Label()
        txtCari = New TextBox()
        btnNext = New Button()
        btnPrev = New Button()
        CType(DataGridView1, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' DataGridView1
        ' 
        DataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        DataGridView1.Location = New Point(38, 199)
        DataGridView1.Name = "DataGridView1"
        DataGridView1.RowHeadersWidth = 51
        DataGridView1.Size = New Size(689, 445)
        DataGridView1.TabIndex = 0
        ' 
        ' Label1
        ' 
        Label1.Font = New Font("Sans Serif Collection", 28.1999989F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label1.Location = New Point(267, 30)
        Label1.Name = "Label1"
        Label1.Size = New Size(746, 114)
        Label1.TabIndex = 1
        Label1.Text = "DAFTAR KENDARAAN PARKIR"
        Label1.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Location = New Point(828, 199)
        Label2.Name = "Label2"
        Label2.Size = New Size(46, 20)
        Label2.TabIndex = 2
        Label2.Text = "Bayar"
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Location = New Point(828, 252)
        Label3.Name = "Label3"
        Label3.Size = New Size(64, 20)
        Label3.TabIndex = 3
        Label3.Text = "ID Parkir"
        ' 
        ' Label4
        ' 
        Label4.AutoSize = True
        Label4.Location = New Point(828, 360)
        Label4.Name = "Label4"
        Label4.Size = New Size(40, 20)
        Label4.TabIndex = 5
        Label4.Text = "Jenis"
        ' 
        ' Label5
        ' 
        Label5.AutoSize = True
        Label5.Location = New Point(828, 307)
        Label5.Name = "Label5"
        Label5.Size = New Size(85, 20)
        Label5.TabIndex = 4
        Label5.Text = "Plat Nomor"
        ' 
        ' Label6
        ' 
        Label6.AutoSize = True
        Label6.Location = New Point(828, 470)
        Label6.Name = "Label6"
        Label6.Size = New Size(51, 20)
        Label6.TabIndex = 7
        Label6.Text = "Keluar"
        ' 
        ' Label7
        ' 
        Label7.AutoSize = True
        Label7.Location = New Point(828, 417)
        Label7.Name = "Label7"
        Label7.Size = New Size(42, 20)
        Label7.TabIndex = 6
        Label7.Text = "Merk"
        ' 
        ' txtIdParkir
        ' 
        txtIdParkir.Location = New Point(1001, 245)
        txtIdParkir.Name = "txtIdParkir"
        txtIdParkir.Size = New Size(273, 27)
        txtIdParkir.TabIndex = 8
        ' 
        ' txtPlatNomor
        ' 
        txtPlatNomor.Location = New Point(1001, 300)
        txtPlatNomor.Name = "txtPlatNomor"
        txtPlatNomor.Size = New Size(273, 27)
        txtPlatNomor.TabIndex = 9
        ' 
        ' txtMerk
        ' 
        txtMerk.Location = New Point(1001, 410)
        txtMerk.Name = "txtMerk"
        txtMerk.Size = New Size(273, 27)
        txtMerk.TabIndex = 10
        ' 
        ' cmbJenis
        ' 
        cmbJenis.FormattingEnabled = True
        cmbJenis.Items.AddRange(New Object() {"Motor", "Mobil"})
        cmbJenis.Location = New Point(1001, 352)
        cmbJenis.Name = "cmbJenis"
        cmbJenis.Size = New Size(202, 28)
        cmbJenis.TabIndex = 11
        ' 
        ' dateKeluar
        ' 
        dateKeluar.CustomFormat = "dd MMMM yyyy HH:mm"
        dateKeluar.Format = DateTimePickerFormat.Custom
        dateKeluar.Location = New Point(1001, 463)
        dateKeluar.Name = "dateKeluar"
        dateKeluar.Size = New Size(250, 27)
        dateKeluar.TabIndex = 12
        ' 
        ' Label8
        ' 
        Label8.BackColor = SystemColors.ControlLight
        Label8.Font = New Font("Sans Serif Collection", 18F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label8.Location = New Point(896, 553)
        Label8.Name = "Label8"
        Label8.Size = New Size(355, 75)
        Label8.TabIndex = 13
        Label8.Text = "KENDARAAN KELUAR"
        ' 
        ' lblNominal
        ' 
        lblNominal.AutoSize = True
        lblNominal.BackColor = SystemColors.Control
        lblNominal.Font = New Font("Sans Serif Collection", 18F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lblNominal.Location = New Point(1006, 144)
        lblNominal.Name = "lblNominal"
        lblNominal.Size = New Size(191, 102)
        lblNominal.TabIndex = 14
        lblNominal.Text = "NOMINAL"
        ' 
        ' txtCari
        ' 
        txtCari.Location = New Point(38, 166)
        txtCari.Name = "txtCari"
        txtCari.Size = New Size(354, 27)
        txtCari.TabIndex = 15
        ' 
        ' btnNext
        ' 
        btnNext.Location = New Point(423, 650)
        btnNext.Name = "btnNext"
        btnNext.Size = New Size(94, 29)
        btnNext.TabIndex = 16
        btnNext.Text = "Next"
        btnNext.UseVisualStyleBackColor = True
        ' 
        ' btnPrev
        ' 
        btnPrev.Location = New Point(235, 650)
        btnPrev.Name = "btnPrev"
        btnPrev.Size = New Size(94, 29)
        btnPrev.TabIndex = 17
        btnPrev.Text = "Prev"
        btnPrev.UseVisualStyleBackColor = True
        ' 
        ' Form4
        ' 
        AutoScaleDimensions = New SizeF(8F, 20F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(1333, 812)
        Controls.Add(btnPrev)
        Controls.Add(btnNext)
        Controls.Add(txtCari)
        Controls.Add(lblNominal)
        Controls.Add(Label8)
        Controls.Add(dateKeluar)
        Controls.Add(cmbJenis)
        Controls.Add(txtMerk)
        Controls.Add(txtPlatNomor)
        Controls.Add(txtIdParkir)
        Controls.Add(Label6)
        Controls.Add(Label7)
        Controls.Add(Label4)
        Controls.Add(Label5)
        Controls.Add(Label3)
        Controls.Add(Label2)
        Controls.Add(Label1)
        Controls.Add(DataGridView1)
        Name = "Form4"
        Text = "Form4"
        CType(DataGridView1, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents DataGridView1 As DataGridView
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
    Friend WithEvents dateKeluar As DateTimePicker
    Friend WithEvents Label8 As Label
    Friend WithEvents lblNominal As Label
    Friend WithEvents txtCari As TextBox
    Friend WithEvents btnNext As Button
    Friend WithEvents btnPrev As Button
End Class
