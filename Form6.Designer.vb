<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Form6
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
        Label2 = New Label()
        Label3 = New Label()
        Label4 = New Label()
        Label5 = New Label()
        txtJenisTarif = New TextBox()
        txtTarif = New TextBox()
        txtKeterangan = New TextBox()
        btnSimpan = New Button()
        btnEdit = New Button()
        btnHapus = New Button()
        DataGridView1 = New DataGridView()
        txtCari = New TextBox()
        btnNext = New Button()
        btnPrev = New Button()
        CType(DataGridView1, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' Label2
        ' 
        Label2.Font = New Font("Sans Serif Collection", 28.1999989F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label2.Location = New Point(271, 29)
        Label2.Name = "Label2"
        Label2.Size = New Size(597, 113)
        Label2.TabIndex = 1
        Label2.Text = "TARIF PARKIR/LAINNYA"
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Location = New Point(158, 234)
        Label3.Name = "Label3"
        Label3.Size = New Size(72, 20)
        Label3.TabIndex = 2
        Label3.Text = "Jenis Tarif"
        ' 
        ' Label4
        ' 
        Label4.AutoSize = True
        Label4.Location = New Point(158, 321)
        Label4.Name = "Label4"
        Label4.Size = New Size(37, 20)
        Label4.TabIndex = 3
        Label4.Text = "Tarif"
        ' 
        ' Label5
        ' 
        Label5.AutoSize = True
        Label5.Location = New Point(158, 420)
        Label5.Name = "Label5"
        Label5.Size = New Size(85, 20)
        Label5.TabIndex = 4
        Label5.Text = "Keterangan"
        ' 
        ' txtJenisTarif
        ' 
        txtJenisTarif.Location = New Point(361, 227)
        txtJenisTarif.Name = "txtJenisTarif"
        txtJenisTarif.Size = New Size(241, 27)
        txtJenisTarif.TabIndex = 5
        ' 
        ' txtTarif
        ' 
        txtTarif.Location = New Point(361, 314)
        txtTarif.Name = "txtTarif"
        txtTarif.Size = New Size(241, 27)
        txtTarif.TabIndex = 6
        ' 
        ' txtKeterangan
        ' 
        txtKeterangan.Location = New Point(361, 413)
        txtKeterangan.Name = "txtKeterangan"
        txtKeterangan.Size = New Size(241, 27)
        txtKeterangan.TabIndex = 7
        ' 
        ' btnSimpan
        ' 
        btnSimpan.Location = New Point(176, 517)
        btnSimpan.Name = "btnSimpan"
        btnSimpan.Size = New Size(94, 29)
        btnSimpan.TabIndex = 8
        btnSimpan.Text = "Simpan"
        btnSimpan.UseVisualStyleBackColor = True
        ' 
        ' btnEdit
        ' 
        btnEdit.Location = New Point(298, 517)
        btnEdit.Name = "btnEdit"
        btnEdit.Size = New Size(94, 29)
        btnEdit.TabIndex = 9
        btnEdit.Text = "Edit"
        btnEdit.UseVisualStyleBackColor = True
        ' 
        ' btnHapus
        ' 
        btnHapus.Location = New Point(423, 517)
        btnHapus.Name = "btnHapus"
        btnHapus.Size = New Size(94, 29)
        btnHapus.TabIndex = 10
        btnHapus.Text = "Hapus"
        btnHapus.UseVisualStyleBackColor = True
        ' 
        ' DataGridView1
        ' 
        DataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        DataGridView1.Location = New Point(671, 208)
        DataGridView1.Name = "DataGridView1"
        DataGridView1.RowHeadersWidth = 51
        DataGridView1.Size = New Size(411, 338)
        DataGridView1.TabIndex = 11
        ' 
        ' txtCari
        ' 
        txtCari.Location = New Point(671, 175)
        txtCari.Name = "txtCari"
        txtCari.Size = New Size(223, 27)
        txtCari.TabIndex = 12
        ' 
        ' btnNext
        ' 
        btnNext.Location = New Point(884, 552)
        btnNext.Name = "btnNext"
        btnNext.Size = New Size(94, 29)
        btnNext.TabIndex = 14
        btnNext.Text = "Next"
        btnNext.UseVisualStyleBackColor = True
        ' 
        ' btnPrev
        ' 
        btnPrev.Location = New Point(774, 552)
        btnPrev.Name = "btnPrev"
        btnPrev.Size = New Size(94, 29)
        btnPrev.TabIndex = 15
        btnPrev.Text = "Prev"
        btnPrev.UseVisualStyleBackColor = True
        ' 
        ' Form6
        ' 
        AutoScaleDimensions = New SizeF(8F, 20F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(1218, 762)
        Controls.Add(btnPrev)
        Controls.Add(btnNext)
        Controls.Add(txtCari)
        Controls.Add(DataGridView1)
        Controls.Add(btnHapus)
        Controls.Add(btnEdit)
        Controls.Add(btnSimpan)
        Controls.Add(txtKeterangan)
        Controls.Add(txtTarif)
        Controls.Add(txtJenisTarif)
        Controls.Add(Label5)
        Controls.Add(Label4)
        Controls.Add(Label3)
        Controls.Add(Label2)
        Name = "Form6"
        Text = "Form6"
        CType(DataGridView1, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub
    Friend WithEvents Label2 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents Label5 As Label
    Friend WithEvents txtJenisTarif As TextBox
    Friend WithEvents txtTarif As TextBox
    Friend WithEvents txtKeterangan As TextBox
    Friend WithEvents btnSimpan As Button
    Friend WithEvents btnEdit As Button
    Friend WithEvents btnHapus As Button
    Friend WithEvents DataGridView1 As DataGridView
    Friend WithEvents txtCari As TextBox
    Friend WithEvents btnNext As Button
    Friend WithEvents btnPrev As Button
End Class
