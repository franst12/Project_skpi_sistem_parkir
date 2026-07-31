Imports MySql.Data.MySqlClient

Public Class Form7

    Sub IDOtomatis()
        Call Connection()
        Try
            mCmd = New MySqlCommand("SELECT id_parkir FROM tb_parkir ORDER BY id_parkir DESC LIMIT 1", conn)
            mDR = mCmd.ExecuteReader()
            mDR.Read()

            If Not mDR.HasRows Then
                txtIdParkir.Text = "PRK-0001"
            Else
                Dim lastID As String = mDR.GetString(0)
                Dim getNum As Integer = Convert.ToInt32(lastID.Substring(4, 4)) + 1
                txtIdParkir.Text = "PRK-" & getNum.ToString("0000")
            End If
            mDR.Close()

            txtIdParkir.ReadOnly = True
        Catch ex As Exception
            MsgBox("Error bikin ID: " & ex.Message)
        End Try
    End Sub

    Private Sub Form7_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        IDOtomatis()

        cmbJenis.Items.Clear()
        cmbJenis.Items.Add("Motor")
        cmbJenis.Items.Add("Mobil")
    End Sub

    Private Sub btnSimpan_Click(sender As Object, e As EventArgs) Handles btnSimpan.Click
        If txtPlatNomor.Text = "" Or cmbJenis.Text = "" Or txtMerk.Text = "" Then
            MsgBox("Isi data plat, jenis, dan merk dulu wok!", MsgBoxStyle.Exclamation)
            Exit Sub
        End If

        Call Connection()
        Try
            Dim query As String = "INSERT INTO tb_parkir (id_parkir, plat_nomor, jenis, merk, waktu_masuk, status_parkir) VALUES (@id, @plat, @jenis, @merk, @waktu, 'Masuk')"
            mCmd = New MySqlCommand(query, conn)

            mCmd.Parameters.AddWithValue("@id", txtIdParkir.Text)
            mCmd.Parameters.AddWithValue("@plat", txtPlatNomor.Text)
            mCmd.Parameters.AddWithValue("@jenis", cmbJenis.Text)
            mCmd.Parameters.AddWithValue("@merk", txtMerk.Text)
            mCmd.Parameters.AddWithValue("@waktu", DateTimePicker1.Value.ToString("yyyy-MM-dd HH:mm:ss"))

            mCmd.ExecuteNonQuery()
            MsgBox("Kendaraan Berhasil Masuk! Tiket Tercetak.")

            Dim acak As New Random()
            lblTiketNo.Text = acak.Next(10000, 99999).ToString()
            lblTiketId.Text = txtIdParkir.Text
            lblTiketPlat.Text = txtPlatNomor.Text
            lblTiketJenis.Text = cmbJenis.Text
            lblTiketMerk.Text = txtMerk.Text
            lblTiketWaktu.Text = DateTimePicker1.Value.ToString("dd MMM yyyy HH:mm")

            txtPlatNomor.Clear()
            txtMerk.Clear()
            cmbJenis.SelectedIndex = -1

            IDOtomatis()
            txtPlatNomor.Focus()

        Catch ex As Exception
            MsgBox("Gagal Simpan: " & ex.Message)
        End Try
    End Sub

    Private Sub cmbJenis_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cmbJenis.SelectedIndexChanged

    End Sub

End Class