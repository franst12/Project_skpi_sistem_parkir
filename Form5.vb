Imports MySql.Data.MySqlClient

Public Class Form5

    Dim currentPage As Integer = 1
    Dim pageSize As Integer = 10
    Dim totalRecords As Integer = 0

    Sub HitungTotalRecords()
        Call Connection()
        Try
            Dim query As String = "SELECT COUNT(*) FROM tb_tarif_kendaraan WHERE jenis_kendaraan LIKE @cari"
            mCmd = New MySqlCommand(query, conn)
            mCmd.Parameters.AddWithValue("@cari", "%" & txtCari.Text & "%")
            totalRecords = Convert.ToInt32(mCmd.ExecuteScalar())
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Sub TampilData()
        HitungTotalRecords()

        Call Connection()
        Try
            Dim offset As Integer = (currentPage - 1) * pageSize
            Dim query As String = "SELECT * FROM tb_tarif_kendaraan WHERE jenis_kendaraan LIKE @cari LIMIT @limit OFFSET @offset"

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

    Private Sub Form5_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        TampilData()
    End Sub

    Private Sub txtCari_TextChanged(sender As Object, e As EventArgs) Handles txtCari.TextChanged
        currentPage = 1
        TampilData()
    End Sub

    Private Sub btnSimpan_Click(sender As Object, e As EventArgs) Handles btnSimpan.Click
        If cmbJenisKendaraan.Text = "" Or txtTarifMember.Text = "" Or txtTarifNonMember.Text = "" Then
            MsgBox("Semua kolom harus diisi wok!", MsgBoxStyle.Exclamation)
            Exit Sub
        End If

        Call Connection()
        Try
            Dim query As String = "INSERT INTO tb_tarif_kendaraan (jenis_kendaraan, tarif_member, tarif_non_member) VALUES (@jenis, @member, @nonmember)"
            mCmd = New MySqlCommand(query, conn)

            mCmd.Parameters.AddWithValue("@jenis", cmbJenisKendaraan.Text)
            mCmd.Parameters.AddWithValue("@member", Convert.ToInt32(txtTarifMember.Text))
            mCmd.Parameters.AddWithValue("@nonmember", Convert.ToInt32(txtTarifNonMember.Text))

            mCmd.ExecuteNonQuery()
            MsgBox("Tarif Berhasil Disimpan!")

            cmbJenisKendaraan.Text = ""
            txtTarifMember.Clear()
            txtTarifNonMember.Clear()

            TampilData()
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub btnEdit_Click(sender As Object, e As EventArgs) Handles btnEdit.Click
        If cmbJenisKendaraan.Text = "" Then
            MsgBox("Pilih jenis kendaraan yang mau diedit!", MsgBoxStyle.Exclamation)
            Exit Sub
        End If

        Call Connection()
        Try
            Dim query As String = "UPDATE tb_tarif_kendaraan SET tarif_member=@member, tarif_non_member=@nonmember WHERE jenis_kendaraan=@jenis"
            mCmd = New MySqlCommand(query, conn)

            mCmd.Parameters.AddWithValue("@jenis", cmbJenisKendaraan.Text)
            mCmd.Parameters.AddWithValue("@member", Convert.ToInt32(txtTarifMember.Text))
            mCmd.Parameters.AddWithValue("@nonmember", Convert.ToInt32(txtTarifNonMember.Text))

            mCmd.ExecuteNonQuery()
            MsgBox("Tarif Berhasil Diupdate!")
            TampilData()
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub btnHapus_Click(sender As Object, e As EventArgs) Handles btnHapus.Click
        If cmbJenisKendaraan.Text = "" Then
            MsgBox("Pilih jenis kendaraan yang mau dihapus!")
            Exit Sub
        End If

        Call Connection()
        Try
            Dim query As String = "DELETE FROM tb_tarif_kendaraan WHERE jenis_kendaraan=@jenis"
            mCmd = New MySqlCommand(query, conn)
            mCmd.Parameters.AddWithValue("@jenis", cmbJenisKendaraan.Text)

            mCmd.ExecuteNonQuery()
            MsgBox("Tarif Berhasil Dihapus!")

            cmbJenisKendaraan.Text = ""
            txtTarifMember.Clear()
            txtTarifNonMember.Clear()
            TampilData()
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub DataGridView1_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles DataGridView1.CellClick
        If e.RowIndex >= 0 Then
            Dim row As DataGridViewRow = DataGridView1.Rows(e.RowIndex)
            cmbJenisKendaraan.Text = row.Cells("jenis_kendaraan").Value.ToString()
            txtTarifMember.Text = row.Cells("tarif_member").Value.ToString()
            txtTarifNonMember.Text = row.Cells("tarif_non_member").Value.ToString()
        End If
    End Sub

    Private Sub btnPrev_Click(sender As Object, e As EventArgs) Handles btnPrev.Click
        If currentPage > 1 Then
            currentPage -= 1
            TampilData()
        End If
    End Sub

    Private Sub btnNext_Click(sender As Object, e As EventArgs) Handles btnNext.Click
        If currentPage * pageSize < totalRecords Then
            currentPage += 1
            TampilData()
        End If
    End Sub

End Class