Imports MySql.Data.MySqlClient

Public Class Form1

    Private Sub btnLogin_Click(sender As Object, e As EventArgs) Handles btnLogin.Click
        If txtUsername.Text = "" Or txtPassword.Text = "" Then
            MessageBox.Show("Username dan Password wajib diisi wok!", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

        Call Connection()
        Try
            Dim query As String = "SELECT * FROM tb_karyawan WHERE username = @user AND password = @pass"
            mCmd = New MySqlCommand(query, conn)
            mCmd.Parameters.AddWithValue("@user", txtUsername.Text)
            mCmd.Parameters.AddWithValue("@pass", txtPassword.Text)

            mDR = mCmd.ExecuteReader()

            If mDR.HasRows Then
                mDR.Read()
                Dim nama As String = mDR("nama_karyawan").ToString()

                MessageBox.Show("Login Berhasil! Selamat datang, " & nama, "Informasi", MessageBoxButtons.OK, MessageBoxIcon.Information)

                Dim mainForm As New Form2
                mainForm.Show()
                Me.Hide()
            Else
                MessageBox.Show("Username atau Password salah!", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                txtPassword.Clear()
                txtPassword.Focus()
            End If

            mDR.Close()

        Catch ex As Exception
            MessageBox.Show("Gagal terhubung ke database: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub btnKeluar_Click(sender As Object, e As EventArgs) Handles btnKeluar.Click
        txtUsername.Clear()
        txtPassword.Clear()
        txtUsername.Focus()
    End Sub

End Class