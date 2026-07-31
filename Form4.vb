Imports MySql.Data.MySqlClient

Public Class Form4

    Dim waktuMasuk As DateTime
    Dim totalBiaya As Integer = 0

    Dim currentPage As Integer = 1
    Dim pageSize As Integer = 10
    Dim totalRecords As Integer = 0

    Sub HitungTotalRecords()
        Call Connection()
        Try
            Dim query As String = "SELECT COUNT(*) FROM tb_parkir WHERE status_parkir = 'Masuk' AND (plat_nomor LIKE @cari OR id_parkir LIKE @cari)"
            mCmd = New MySqlCommand(query, conn)
            mCmd.Parameters.AddWithValue("@cari", "%" & txtCari.Text & "%")
            totalRecords = Convert.ToInt32(mCmd.ExecuteScalar())
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Sub TampilDataParkir()
        HitungTotalRecords()

        Call Connection()
        Try
            Dim offset As Integer = (currentPage - 1) * pageSize
            Dim query As String = "SELECT id_parkir, plat_nomor, jenis, merk, waktu_masuk FROM tb_parkir WHERE status_parkir = 'Masuk' AND (plat_nomor LIKE @cari OR id_parkir LIKE @cari) LIMIT @limit OFFSET @offset"

            mDA = New MySqlDataAdapter(query, conn)
            mDA.SelectCommand.Parameters.AddWithValue("@cari", "%" & txtCari.Text & "%")
            mDA.SelectCommand.Parameters.AddWithValue("@limit", pageSize)
            mDA.SelectCommand.Parameters.AddWithValue("@offset", offset)

            Dim dt As New DataTable()
            mDA.Fill(dt)

            dt.Columns.Add("No", GetType(Integer)).SetOrdinal(0)
            For i As Integer = 0 To dt.Rows.Count - 1
                dt.Rows(i)("No") = offset + i + 1
            Next

            DataGridView1.DataSource = dt

            btnPrev.Enabled = (currentPage > 1)
            btnNext.Enabled = (currentPage * pageSize < totalRecords)

        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub Form4_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        dateKeluar.Format = DateTimePickerFormat.Custom
        dateKeluar.CustomFormat = "dd MMMM yyyy HH:mm"

        TampilDataParkir()

        txtIdParkir.ReadOnly = True
        txtPlatNomor.ReadOnly = True
        txtMerk.ReadOnly = True
        cmbJenis.Enabled = False
    End Sub

    Private Sub txtCari_TextChanged(sender As Object, e As EventArgs) Handles txtCari.TextChanged
        currentPage = 1
        TampilDataParkir()
    End Sub

    Private Sub btnPrev_Click(sender As Object, e As EventArgs) Handles btnPrev.Click
        If currentPage > 1 Then
            currentPage -= 1
            TampilDataParkir()
        End If
    End Sub

    Private Sub btnNext_Click(sender As Object, e As EventArgs) Handles btnNext.Click
        If currentPage * pageSize < totalRecords Then
            currentPage += 1
            TampilDataParkir()
        End If
    End Sub

    Sub HitungBiaya()
        If txtIdParkir.Text = "" Or cmbJenis.Text = "" Then Exit Sub

        Call Connection()
        Try
            mCmd = New MySqlCommand("SELECT tarif_non_member FROM tb_tarif_kendaraan WHERE jenis_kendaraan = @jenis", conn)
            mCmd.Parameters.AddWithValue("@jenis", cmbJenis.Text)

            Dim result As Object = mCmd.ExecuteScalar()
            Dim tarifDasar As Integer = 0

            If result IsNot Nothing AndAlso Not IsDBNull(result) Then
                tarifDasar = Convert.ToInt32(result)
            End If

            Dim waktuKeluar As DateTime = dateKeluar.Value
            Dim durasi As TimeSpan = waktuKeluar - waktuMasuk

            Dim jam As Integer = Math.Ceiling(durasi.TotalHours)
            If jam <= 0 Then jam = 1

            Dim denda As Integer = 0
            Dim kelipatanDenda As Integer = Math.Floor((jam - 1) / 6)

            If kelipatanDenda > 0 Then
                Try
                    Dim cmdDenda As New MySqlCommand("SELECT tarif FROM tb_tarif_lainnya WHERE jenis_tarif = 'Denda Overtime'", conn)
                    Dim resDenda As Object = cmdDenda.ExecuteScalar()
                    If resDenda IsNot Nothing AndAlso Not IsDBNull(resDenda) Then
                        denda = Convert.ToInt32(resDenda) * kelipatanDenda
                    End If
                Catch exDenda As Exception
                End Try
            End If

            totalBiaya = tarifDasar + denda
            lblNominal.Text = "Rp " & totalBiaya.ToString("#,##0")

        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub DataGridView1_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles DataGridView1.CellClick
        If e.RowIndex >= 0 Then
            Dim row As DataGridViewRow = DataGridView1.Rows(e.RowIndex)

            txtIdParkir.Text = row.Cells("id_parkir").Value.ToString()
            txtPlatNomor.Text = row.Cells("plat_nomor").Value.ToString()
            cmbJenis.Text = row.Cells("jenis").Value.ToString()
            txtMerk.Text = row.Cells("merk").Value.ToString()
            waktuMasuk = Convert.ToDateTime(row.Cells("waktu_masuk").Value)

            HitungBiaya()
        End If
    End Sub

    Private Sub dateKeluar_ValueChanged(sender As Object, e As EventArgs) Handles dateKeluar.ValueChanged
        HitungBiaya()
    End Sub

    Private Sub Label8_Click(sender As Object, e As EventArgs) Handles Label8.Click
        If txtIdParkir.Text = "" Then
            MsgBox("Pilih dulu kendaraan dari tabel!", MsgBoxStyle.Exclamation)
            Exit Sub
        End If

        Call Connection()
        Try
            Dim query As String = "UPDATE tb_parkir SET waktu_keluar = @keluar, biaya = @biaya, bayar = @bayar, status_parkir = 'Keluar' WHERE id_parkir = @id"
            mCmd = New MySqlCommand(query, conn)

            mCmd.Parameters.AddWithValue("@id", txtIdParkir.Text)
            mCmd.Parameters.AddWithValue("@keluar", dateKeluar.Value.ToString("yyyy-MM-dd HH:mm:ss"))
            mCmd.Parameters.AddWithValue("@biaya", totalBiaya)
            mCmd.Parameters.AddWithValue("@bayar", totalBiaya)

            mCmd.ExecuteNonQuery()

            MsgBox("Transaksi Sukses!", MsgBoxStyle.Information, "Berhasil")

            txtIdParkir.Clear()
            txtPlatNomor.Clear()
            cmbJenis.SelectedIndex = -1
            txtMerk.Clear()
            lblNominal.Text = "NOMINAL"
            totalBiaya = 0

            TampilDataParkir()

        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub cmbJenis_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cmbJenis.SelectedIndexChanged

    End Sub

    Private Sub txtIdParkir_TextChanged(sender As Object, e As EventArgs) Handles txtIdParkir.TextChanged

    End Sub

End Class