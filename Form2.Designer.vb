<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Form2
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
        btnKaryawan = New Button()
        btnHamburger = New Button()
        pnlMenu = New Panel()
        btnHome = New Button()
        btnTiketParkir = New Button()
        btnTarifParkir = New Button()
        btnKendaraanParkir = New Button()
        btnTarifKendaraan = New Button()
        pnlKonten = New Panel()
        pnlMenu.SuspendLayout()
        SuspendLayout()
        ' 
        ' Label1
        ' 
        Label1.Location = New Point(22, 19)
        Label1.Name = "Label1"
        Label1.Size = New Size(226, 29)
        Label1.TabIndex = 0
        Label1.Text = "HOME"
        Label1.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' btnKaryawan
        ' 
        btnKaryawan.Location = New Point(32, 72)
        btnKaryawan.Name = "btnKaryawan"
        btnKaryawan.Size = New Size(171, 29)
        btnKaryawan.TabIndex = 2
        btnKaryawan.Text = "Data Karyawan"
        btnKaryawan.UseVisualStyleBackColor = True
        ' 
        ' btnHamburger
        ' 
        btnHamburger.Font = New Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        btnHamburger.Location = New Point(15, 88)
        btnHamburger.Name = "btnHamburger"
        btnHamburger.Size = New Size(40, 37)
        btnHamburger.TabIndex = 4
        btnHamburger.Text = "☰"
        btnHamburger.UseVisualStyleBackColor = True
        ' 
        ' pnlMenu
        ' 
        pnlMenu.BackColor = SystemColors.ScrollBar
        pnlMenu.Controls.Add(btnHome)
        pnlMenu.Controls.Add(btnTiketParkir)
        pnlMenu.Controls.Add(btnTarifParkir)
        pnlMenu.Controls.Add(btnKendaraanParkir)
        pnlMenu.Controls.Add(btnTarifKendaraan)
        pnlMenu.Controls.Add(btnKaryawan)
        pnlMenu.Location = New Point(15, 131)
        pnlMenu.Name = "pnlMenu"
        pnlMenu.Size = New Size(233, 272)
        pnlMenu.TabIndex = 5
        ' 
        ' btnHome
        ' 
        btnHome.Location = New Point(33, 37)
        btnHome.Name = "btnHome"
        btnHome.Size = New Size(171, 29)
        btnHome.TabIndex = 6
        btnHome.Text = "Home"
        btnHome.UseVisualStyleBackColor = True
        ' 
        ' btnTiketParkir
        ' 
        btnTiketParkir.Location = New Point(33, 212)
        btnTiketParkir.Name = "btnTiketParkir"
        btnTiketParkir.Size = New Size(171, 29)
        btnTiketParkir.TabIndex = 6
        btnTiketParkir.Text = "Tiket Parkir"
        btnTiketParkir.UseVisualStyleBackColor = True
        ' 
        ' btnTarifParkir
        ' 
        btnTarifParkir.Location = New Point(33, 177)
        btnTarifParkir.Name = "btnTarifParkir"
        btnTarifParkir.Size = New Size(171, 29)
        btnTarifParkir.TabIndex = 5
        btnTarifParkir.Text = "Tarif Parkir"
        btnTarifParkir.UseVisualStyleBackColor = True
        ' 
        ' btnKendaraanParkir
        ' 
        btnKendaraanParkir.Location = New Point(32, 142)
        btnKendaraanParkir.Name = "btnKendaraanParkir"
        btnKendaraanParkir.Size = New Size(178, 29)
        btnKendaraanParkir.TabIndex = 4
        btnKendaraanParkir.Text = "Daftar Kendaraan Parkir"
        btnKendaraanParkir.UseVisualStyleBackColor = True
        ' 
        ' btnTarifKendaraan
        ' 
        btnTarifKendaraan.Location = New Point(32, 107)
        btnTarifKendaraan.Name = "btnTarifKendaraan"
        btnTarifKendaraan.Size = New Size(171, 29)
        btnTarifKendaraan.TabIndex = 3
        btnTarifKendaraan.Text = "Input Tarif Kendaraan"
        btnTarifKendaraan.UseVisualStyleBackColor = True
        ' 
        ' pnlKonten
        ' 
        pnlKonten.Location = New Point(254, 35)
        pnlKonten.Name = "pnlKonten"
        pnlKonten.Size = New Size(1451, 1016)
        pnlKonten.TabIndex = 6
        ' 
        ' Form2
        ' 
        AutoScaleDimensions = New SizeF(8F, 20F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(1744, 1057)
        Controls.Add(pnlKonten)
        Controls.Add(pnlMenu)
        Controls.Add(btnHamburger)
        Controls.Add(Label1)
        Name = "Form2"
        Text = "Form2"
        pnlMenu.ResumeLayout(False)
        ResumeLayout(False)
    End Sub

    Friend WithEvents Label1 As Label
    Friend WithEvents btnKaryawan As Button
    Friend WithEvents btnHamburger As Button
    Friend WithEvents pnlMenu As Panel
    Friend WithEvents btnTiketParkir As Button
    Friend WithEvents btnTarifParkir As Button
    Friend WithEvents btnKendaraanParkir As Button
    Friend WithEvents btnTarifKendaraan As Button
    Friend WithEvents btnHome As Button
    Friend WithEvents pnlKonten As Panel
End Class
