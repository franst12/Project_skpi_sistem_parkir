<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Form3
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
        txtUsername = New TextBox()
        txtPassword = New TextBox()
        btnSimpan = New Button()
        btnTampil = New Button()
        DataGridView1 = New DataGridView()
        txtNamaKaryawan = New TextBox()
        Label4 = New Label()
        Label5 = New Label()
        btnHapus = New Button()
        btnEdit = New Button()
        Label6 = New Label()
        txtEmail = New TextBox()
        Label7 = New Label()
        Label8 = New Label()
        cmbJenisKelamin = New ComboBox()
        dateBirth = New DateTimePicker()
        cmbHakAkses = New ComboBox()
        txtCari = New TextBox()
        btnNext = New Button()
        btnPrev = New Button()
        CType(DataGridView1, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' Label1
        ' 
        Label1.Font = New Font("Sans Serif Collection", 28.1999989F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label1.Location = New Point(501, 9)
        Label1.Name = "Label1"
        Label1.Size = New Size(432, 124)
        Label1.TabIndex = 0
        Label1.Text = "Form Karyawan"
        Label1.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Location = New Point(428, 155)
        Label2.Name = "Label2"
        Label2.Size = New Size(75, 20)
        Label2.TabIndex = 1
        Label2.Text = "Username"
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Location = New Point(428, 185)
        Label3.Name = "Label3"
        Label3.Size = New Size(36, 20)
        Label3.TabIndex = 2
        Label3.Text = "Pass"
        ' 
        ' txtUsername
        ' 
        txtUsername.Location = New Point(614, 152)
        txtUsername.Name = "txtUsername"
        txtUsername.Size = New Size(246, 27)
        txtUsername.TabIndex = 3
        ' 
        ' txtPassword
        ' 
        txtPassword.Location = New Point(614, 185)
        txtPassword.Name = "txtPassword"
        txtPassword.Size = New Size(246, 27)
        txtPassword.TabIndex = 4
        txtPassword.UseSystemPasswordChar = True
        ' 
        ' btnSimpan
        ' 
        btnSimpan.Location = New Point(324, 445)
        btnSimpan.Name = "btnSimpan"
        btnSimpan.Size = New Size(94, 29)
        btnSimpan.TabIndex = 5
        btnSimpan.Text = "Simpan"
        btnSimpan.UseVisualStyleBackColor = True
        ' 
        ' btnTampil
        ' 
        btnTampil.Location = New Point(521, 445)
        btnTampil.Name = "btnTampil"
        btnTampil.Size = New Size(94, 29)
        btnTampil.TabIndex = 6
        btnTampil.Text = "Tampil"
        btnTampil.UseVisualStyleBackColor = True
        ' 
        ' DataGridView1
        ' 
        DataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        DataGridView1.Location = New Point(268, 540)
        DataGridView1.Name = "DataGridView1"
        DataGridView1.RowHeadersWidth = 51
        DataGridView1.Size = New Size(786, 287)
        DataGridView1.TabIndex = 7
        ' 
        ' txtNamaKaryawan
        ' 
        txtNamaKaryawan.Location = New Point(614, 218)
        txtNamaKaryawan.Name = "txtNamaKaryawan"
        txtNamaKaryawan.Size = New Size(246, 27)
        txtNamaKaryawan.TabIndex = 10
        ' 
        ' Label4
        ' 
        Label4.AutoSize = True
        Label4.Location = New Point(428, 251)
        Label4.Name = "Label4"
        Label4.Size = New Size(98, 20)
        Label4.TabIndex = 9
        Label4.Text = "Jenis Kelamin"
        ' 
        ' Label5
        ' 
        Label5.AutoSize = True
        Label5.Location = New Point(428, 221)
        Label5.Name = "Label5"
        Label5.Size = New Size(117, 20)
        Label5.TabIndex = 8
        Label5.Text = "Nama Karyawan"
        ' 
        ' btnHapus
        ' 
        btnHapus.Location = New Point(898, 445)
        btnHapus.Name = "btnHapus"
        btnHapus.Size = New Size(94, 29)
        btnHapus.TabIndex = 13
        btnHapus.Text = "Hapus"
        btnHapus.UseVisualStyleBackColor = True
        ' 
        ' btnEdit
        ' 
        btnEdit.Location = New Point(700, 445)
        btnEdit.Name = "btnEdit"
        btnEdit.Size = New Size(94, 29)
        btnEdit.TabIndex = 12
        btnEdit.Text = "Edit"
        btnEdit.UseVisualStyleBackColor = True
        ' 
        ' Label6
        ' 
        Label6.AutoSize = True
        Label6.Location = New Point(428, 353)
        Label6.Name = "Label6"
        Label6.Size = New Size(76, 20)
        Label6.TabIndex = 18
        Label6.Text = "Hak Akses"
        ' 
        ' txtEmail
        ' 
        txtEmail.Location = New Point(614, 284)
        txtEmail.Name = "txtEmail"
        txtEmail.Size = New Size(246, 27)
        txtEmail.TabIndex = 16
        ' 
        ' Label7
        ' 
        Label7.AutoSize = True
        Label7.Location = New Point(428, 317)
        Label7.Name = "Label7"
        Label7.Size = New Size(65, 20)
        Label7.TabIndex = 15
        Label7.Text = "Tgl Lahir"
        ' 
        ' Label8
        ' 
        Label8.AutoSize = True
        Label8.Location = New Point(428, 287)
        Label8.Name = "Label8"
        Label8.Size = New Size(46, 20)
        Label8.TabIndex = 14
        Label8.Text = "Email"
        ' 
        ' cmbJenisKelamin
        ' 
        cmbJenisKelamin.FormattingEnabled = True
        cmbJenisKelamin.Items.AddRange(New Object() {"Laki-laki", "Perempuan"})
        cmbJenisKelamin.Location = New Point(614, 251)
        cmbJenisKelamin.Name = "cmbJenisKelamin"
        cmbJenisKelamin.Size = New Size(151, 28)
        cmbJenisKelamin.TabIndex = 20
        ' 
        ' dateBirth
        ' 
        dateBirth.Location = New Point(614, 320)
        dateBirth.Name = "dateBirth"
        dateBirth.Size = New Size(250, 27)
        dateBirth.TabIndex = 21
        ' 
        ' cmbHakAkses
        ' 
        cmbHakAkses.FormattingEnabled = True
        cmbHakAkses.Items.AddRange(New Object() {"admin", "karyawan"})
        cmbHakAkses.Location = New Point(614, 353)
        cmbHakAkses.Name = "cmbHakAkses"
        cmbHakAkses.Size = New Size(151, 28)
        cmbHakAkses.TabIndex = 22
        ' 
        ' txtCari
        ' 
        txtCari.Location = New Point(268, 507)
        txtCari.Name = "txtCari"
        txtCari.Size = New Size(292, 27)
        txtCari.TabIndex = 23
        ' 
        ' btnNext
        ' 
        btnNext.Location = New Point(671, 833)
        btnNext.Name = "btnNext"
        btnNext.Size = New Size(94, 29)
        btnNext.TabIndex = 24
        btnNext.Text = "Next"
        btnNext.UseVisualStyleBackColor = True
        ' 
        ' btnPrev
        ' 
        btnPrev.Location = New Point(501, 833)
        btnPrev.Name = "btnPrev"
        btnPrev.Size = New Size(94, 29)
        btnPrev.TabIndex = 25
        btnPrev.Text = "Prev"
        btnPrev.UseVisualStyleBackColor = True
        ' 
        ' Form3
        ' 
        AutoScaleDimensions = New SizeF(8F, 20F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(1367, 921)
        Controls.Add(btnPrev)
        Controls.Add(btnNext)
        Controls.Add(txtCari)
        Controls.Add(cmbHakAkses)
        Controls.Add(dateBirth)
        Controls.Add(cmbJenisKelamin)
        Controls.Add(Label6)
        Controls.Add(txtEmail)
        Controls.Add(Label7)
        Controls.Add(Label8)
        Controls.Add(btnHapus)
        Controls.Add(btnEdit)
        Controls.Add(txtNamaKaryawan)
        Controls.Add(Label4)
        Controls.Add(Label5)
        Controls.Add(DataGridView1)
        Controls.Add(btnTampil)
        Controls.Add(btnSimpan)
        Controls.Add(txtPassword)
        Controls.Add(txtUsername)
        Controls.Add(Label3)
        Controls.Add(Label2)
        Controls.Add(Label1)
        Name = "Form3"
        Text = "Form3"
        CType(DataGridView1, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents Label1 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents txtUsername As TextBox
    Friend WithEvents txtPassword As TextBox
    Friend WithEvents btnSimpan As Button
    Friend WithEvents btnTampil As Button
    Friend WithEvents DataGridView1 As DataGridView
    Friend WithEvents txtJenisKelamin As TextBox
    Friend WithEvents txtNamaKaryawan As TextBox
    Friend WithEvents Label4 As Label
    Friend WithEvents Label5 As Label
    Friend WithEvents btnHapus As Button
    Friend WithEvents btnEdit As Button
    Friend WithEvents Label6 As Label
    Friend WithEvents txtEmail As TextBox
    Friend WithEvents Label7 As Label
    Friend WithEvents Label8 As Label
    Friend WithEvents cmbJenisKelamin As ComboBox
    Friend WithEvents dateBirth As DateTimePicker
    Friend WithEvents cmbHakAkses As ComboBox
    Friend WithEvents txtCari As TextBox
    Friend WithEvents btnNext As Button
    Friend WithEvents btnPrev As Button
End Class
