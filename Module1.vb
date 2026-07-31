Imports MySql.Data.MySqlClient

Module DBConn
    Public conn As MySqlConnection
    Public mDR As MySqlDataReader
    Public mDA As MySqlDataAdapter
    Public mCmd As MySqlCommand
    Public DS As DataSet

    Public Sub Connection()
        Try
            ' Nama database sudah diubah ke db_parkiran1
            Dim sqlconn = "server=localhost; user id=root; password=; database=db_parkiran1"
            conn = New MySqlConnection(sqlconn)

            If conn.State = ConnectionState.Closed Then
                conn.Open()
                ' Pesan ini cuma buat ngetes, nanti kalau projectnya udah jalan bisa dihapus aja wok
                'MsgBox("Koneksi ke db_parkiran1 di Laragon BERHASIL ngab!", MsgBoxStyle.Information, "Sukses")
            End If

        Catch ex As Exception
            MsgBox("Koneksi GAGAL wok: " & ex.Message, MsgBoxStyle.Critical, "Error")
        End Try
    End Sub

End Module