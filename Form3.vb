Imports MySql.Data.MySqlClient

Public Class Form3

    Dim currentPage As Integer = 1
    Dim pageSize As Integer = 10
    Dim totalRecords As Integer = 0

    Sub HitungTotalRecords()
        Call Connection()
        Try
            Dim query As String = "SELECT COUNT(*) FROM tb_karyawan WHERE nama_karyawan LIKE @cari OR username LIKE @cari"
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
            Dim query As String = "SELECT * FROM tb_karyawan WHERE nama_karyawan LIKE @cari OR username LIKE @cari LIMIT @limit OFFSET @offset"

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

    Private Sub Form3_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        TampilData()
    End Sub

    Private Sub txtCari_TextChanged(sender As Object, e As EventArgs) Handles txtCari.TextChanged
        currentPage = 1
        TampilData()
    End Sub

    Private Sub btnSimpan_Click(sender As Object, e As EventArgs) Handles btnSimpan.Click
        Call Connection()
        Try
            Dim query As String = "INSERT INTO tb_karyawan (username, password, nama_karyawan, jenis_kelamin, email, tgl_lahir, hak_akses) VALUES (@user, @pass, @nama, @jk, @email, @tgl, @akses)"
            mCmd = New MySqlCommand(query, conn)

            mCmd.Parameters.AddWithValue("@user", txtUsername.Text)
            mCmd.Parameters.AddWithValue("@pass", txtPassword.Text)
            mCmd.Parameters.AddWithValue("@nama", txtNamaKaryawan.Text)
            mCmd.Parameters.AddWithValue("@jk", cmbJenisKelamin.Text)
            mCmd.Parameters.AddWithValue("@email", txtEmail.Text)
            mCmd.Parameters.AddWithValue("@tgl", dateBirth.Value.ToString("yyyy-MM-dd"))
            mCmd.Parameters.AddWithValue("@akses", cmbHakAkses.Text)

            mCmd.ExecuteNonQuery()
            MsgBox("Data Karyawan Berhasil Disimpan!")
            TampilData()
        Catch ex As Exception
            MsgBox("Gagal Simpan: " & ex.Message)
        End Try
    End Sub

    Private Sub btnEdit_Click(sender As Object, e As EventArgs) Handles btnEdit.Click
        If txtUsername.Text = "" Then
            MsgBox("Pilih data dari tabel terlebih dahulu!", MsgBoxStyle.Exclamation)
            Exit Sub
        End If

        Call Connection()
        Try
            Dim query As String = "UPDATE tb_karyawan SET password = @pass, nama_karyawan = @nama, jenis_kelamin = @jk, email = @email, tgl_lahir = @tgl, hak_akses = @akses WHERE username = @user"
            mCmd = New MySqlCommand(query, conn)

            mCmd.Parameters.AddWithValue("@user", txtUsername.Text)
            mCmd.Parameters.AddWithValue("@pass", txtPassword.Text)
            mCmd.Parameters.AddWithValue("@nama", txtNamaKaryawan.Text)
            mCmd.Parameters.AddWithValue("@jk", cmbJenisKelamin.Text)
            mCmd.Parameters.AddWithValue("@email", txtEmail.Text)
            mCmd.Parameters.AddWithValue("@tgl", dateBirth.Value.ToString("yyyy-MM-dd"))
            mCmd.Parameters.AddWithValue("@akses", cmbHakAkses.Text)

            mCmd.ExecuteNonQuery()
            MsgBox("Data Karyawan Berhasil Diupdate!")
            TampilData()
        Catch ex As Exception
            MsgBox("Gagal Update: " & ex.Message)
        End Try
    End Sub

    Private Sub btnHapus_Click(sender As Object, e As EventArgs) Handles btnHapus.Click
        If txtUsername.Text = "" Then
            MsgBox("Pilih atau ketik Username yang mau dihapus!")
            Exit Sub
        End If

        Call Connection()
        Try
            Dim query As String = "DELETE FROM tb_karyawan WHERE username = @user"
            mCmd = New MySqlCommand(query, conn)
            mCmd.Parameters.AddWithValue("@user", txtUsername.Text)

            mCmd.ExecuteNonQuery()
            MsgBox("Data Berhasil Dihapus!")
            TampilData()
        Catch ex As Exception
            MsgBox("Gagal Hapus: " & ex.Message)
        End Try
    End Sub

    Private Sub DataGridView1_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles DataGridView1.CellClick
        If e.RowIndex >= 0 Then
            Dim row As DataGridViewRow = DataGridView1.Rows(e.RowIndex)
            txtUsername.Text = row.Cells("username").Value.ToString()
            txtPassword.Text = row.Cells("password").Value.ToString()
            txtNamaKaryawan.Text = row.Cells("nama_karyawan").Value.ToString()
            cmbJenisKelamin.Text = row.Cells("jenis_kelamin").Value.ToString()
            txtEmail.Text = row.Cells("email").Value.ToString()
            dateBirth.Value = Convert.ToDateTime(row.Cells("tgl_lahir").Value)
            cmbHakAkses.Text = row.Cells("hak_akses").Value.ToString()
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

    Private Sub cmbHakAkses_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cmbHakAkses.SelectedIndexChanged

    End Sub

    Private Sub DataGridView1_CellFormatting(sender As Object, e As DataGridViewCellFormattingEventArgs) Handles DataGridView1.CellFormatting
        If e.RowIndex >= 0 AndAlso DataGridView1.Columns(e.ColumnIndex).Name = "password" Then
            If e.Value IsNot Nothing AndAlso e.Value.ToString() <> "" Then
                e.Value = New String("*"c, e.Value.ToString().Length)
                e.FormattingApplied = True
            End If
        End If
    End Sub

End Class