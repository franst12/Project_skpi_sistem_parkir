<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Form5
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
        txtTarifMember = New TextBox()
        txtTarifNonMember = New TextBox()
        cmbJenisKendaraan = New ComboBox()
        btnSimpan = New Button()
        btnEdit = New Button()
        btnHapus = New Button()
        DataGridView1 = New DataGridView()
        btnNext = New Button()
        btnPrev = New Button()
        txtCari = New TextBox()
        CType(DataGridView1, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' Label1
        ' 
        Label1.Font = New Font("Sans Serif Collection", 28.1999989F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label1.Location = New Point(283, -3)
        Label1.Name = "Label1"
        Label1.Size = New Size(644, 116)
        Label1.TabIndex = 0
        Label1.Text = "INPUT TARIF KENDARAAN"
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Location = New Point(213, 210)
        Label2.Name = "Label2"
        Label2.Size = New Size(115, 20)
        Label2.TabIndex = 1
        Label2.Text = "Jenis Kendaraan"
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Location = New Point(213, 313)
        Label3.Name = "Label3"
        Label3.Size = New Size(97, 20)
        Label3.TabIndex = 2
        Label3.Text = "Tarif Member"
        ' 
        ' Label4
        ' 
        Label4.AutoSize = True
        Label4.Location = New Point(213, 421)
        Label4.Name = "Label4"
        Label4.Size = New Size(129, 20)
        Label4.TabIndex = 3
        Label4.Text = "Tarif Non Member"
        ' 
        ' txtTarifMember
        ' 
        txtTarifMember.Location = New Point(371, 306)
        txtTarifMember.Name = "txtTarifMember"
        txtTarifMember.Size = New Size(226, 27)
        txtTarifMember.TabIndex = 4
        ' 
        ' txtTarifNonMember
        ' 
        txtTarifNonMember.Location = New Point(371, 414)
        txtTarifNonMember.Name = "txtTarifNonMember"
        txtTarifNonMember.Size = New Size(226, 27)
        txtTarifNonMember.TabIndex = 5
        ' 
        ' cmbJenisKendaraan
        ' 
        cmbJenisKendaraan.FormattingEnabled = True
        cmbJenisKendaraan.Items.AddRange(New Object() {"Motor", "Mobil"})
        cmbJenisKendaraan.Location = New Point(371, 202)
        cmbJenisKendaraan.Name = "cmbJenisKendaraan"
        cmbJenisKendaraan.Size = New Size(192, 28)
        cmbJenisKendaraan.TabIndex = 6
        ' 
        ' btnSimpan
        ' 
        btnSimpan.Location = New Point(213, 514)
        btnSimpan.Name = "btnSimpan"
        btnSimpan.Size = New Size(94, 29)
        btnSimpan.TabIndex = 7
        btnSimpan.Text = "Simpan"
        btnSimpan.UseVisualStyleBackColor = True
        ' 
        ' btnEdit
        ' 
        btnEdit.Location = New Point(371, 514)
        btnEdit.Name = "btnEdit"
        btnEdit.Size = New Size(94, 29)
        btnEdit.TabIndex = 8
        btnEdit.Text = "Edit"
        btnEdit.UseVisualStyleBackColor = True
        ' 
        ' btnHapus
        ' 
        btnHapus.Location = New Point(520, 514)
        btnHapus.Name = "btnHapus"
        btnHapus.Size = New Size(94, 29)
        btnHapus.TabIndex = 9
        btnHapus.Text = "Hapus"
        btnHapus.UseVisualStyleBackColor = True
        ' 
        ' DataGridView1
        ' 
        DataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        DataGridView1.Location = New Point(661, 185)
        DataGridView1.Name = "DataGridView1"
        DataGridView1.RowHeadersWidth = 51
        DataGridView1.Size = New Size(453, 358)
        DataGridView1.TabIndex = 10
        ' 
        ' btnNext
        ' 
        btnNext.Location = New Point(914, 549)
        btnNext.Name = "btnNext"
        btnNext.Size = New Size(94, 29)
        btnNext.TabIndex = 11
        btnNext.Text = "Next"
        btnNext.UseVisualStyleBackColor = True
        ' 
        ' btnPrev
        ' 
        btnPrev.Location = New Point(784, 549)
        btnPrev.Name = "btnPrev"
        btnPrev.Size = New Size(94, 29)
        btnPrev.TabIndex = 12
        btnPrev.Text = "Prev"
        btnPrev.UseVisualStyleBackColor = True
        ' 
        ' txtCari
        ' 
        txtCari.Location = New Point(661, 152)
        txtCari.Name = "txtCari"
        txtCari.Size = New Size(266, 27)
        txtCari.TabIndex = 13
        ' 
        ' Form5
        ' 
        AutoScaleDimensions = New SizeF(8F, 20F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(1230, 661)
        Controls.Add(txtCari)
        Controls.Add(btnPrev)
        Controls.Add(btnNext)
        Controls.Add(DataGridView1)
        Controls.Add(btnHapus)
        Controls.Add(btnEdit)
        Controls.Add(btnSimpan)
        Controls.Add(cmbJenisKendaraan)
        Controls.Add(txtTarifNonMember)
        Controls.Add(txtTarifMember)
        Controls.Add(Label4)
        Controls.Add(Label3)
        Controls.Add(Label2)
        Controls.Add(Label1)
        Name = "Form5"
        Text = "Form5"
        CType(DataGridView1, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents Label1 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents txtTarifMember As TextBox
    Friend WithEvents txtTarifNonMember As TextBox
    Friend WithEvents cmbJenisKendaraan As ComboBox
    Friend WithEvents btnSimpan As Button
    Friend WithEvents btnEdit As Button
    Friend WithEvents btnHapus As Button
    Friend WithEvents DataGridView1 As DataGridView
    Friend WithEvents btnNext As Button
    Friend WithEvents btnPrev As Button
    Friend WithEvents txtCari As TextBox
End Class
