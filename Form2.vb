Public Class Form2

    Private Sub Form2_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        pnlMenu.Visible = False
    End Sub

    Private Sub btnHamburger_Click(sender As Object, e As EventArgs) Handles btnHamburger.Click
        pnlMenu.Visible = Not pnlMenu.Visible
    End Sub

    Private Sub BukaFormDiPanel(ByVal frm As Form)
        pnlKonten.Controls.Clear()
        frm.TopLevel = False
        frm.FormBorderStyle = FormBorderStyle.None
        frm.Dock = DockStyle.Fill
        pnlKonten.Controls.Add(frm)
        frm.Show()
        Label1.Visible = False
    End Sub

    Private Sub btnHome_Click(sender As Object, e As EventArgs) Handles btnHome.Click
        pnlKonten.Controls.Clear()
        pnlMenu.Visible = False
        Label1.Visible = True
    End Sub

    Private Sub btnKaryawan_Click(sender As Object, e As EventArgs) Handles btnKaryawan.Click
        BukaFormDiPanel(New Form3())
        pnlMenu.Visible = False
    End Sub

    Private Sub btnTarifKendaraan_Click(sender As Object, e As EventArgs) Handles btnTarifKendaraan.Click
        BukaFormDiPanel(New Form5())
        pnlMenu.Visible = False
    End Sub

    Private Sub btnKendaraanParkir_Click(sender As Object, e As EventArgs) Handles btnKendaraanParkir.Click
        BukaFormDiPanel(New Form4())
        pnlMenu.Visible = False
    End Sub

    Private Sub btnTarifParkir_Click(sender As Object, e As EventArgs) Handles btnTarifParkir.Click
        BukaFormDiPanel(New Form6())
        pnlMenu.Visible = False
    End Sub

    Private Sub btnTiketParkir_Click(sender As Object, e As EventArgs) Handles btnTiketParkir.Click
        BukaFormDiPanel(New Form7())
        pnlMenu.Visible = False
    End Sub

End Class