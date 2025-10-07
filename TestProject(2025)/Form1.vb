Imports System.Data.OleDb
Public Class Form1


    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load

    End Sub


    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        If TextBox1.Text = "" Or TextBox2.Text = "" Then
            MsgBox("Harap isi KodeAdmin dan Password", MsgBoxStyle.Exclamation, "PERINGATAN")
        Else
            Call Koneksi()
            cmd = New OleDbCommand("Select * From TBL_ADMIN Where KodeAdmin = '" & TextBox1.Text & "' and PasswordAdmin ='" & TextBox2.Text & "'", Conn)
            Rd = cmd.ExecuteReader
            Rd.Read()
            If Rd.HasRows Then
                MsgBox("Anda Berhasil LogIn")
                FormMenuUtama.Show()
                Me.Hide()
                FormMenuUtama.nama2.Text = Rd!NamaAdmin
                FormMenuUtama.level2.Text = Rd!LevelAdmin
                FormMenuUtama.Role()
            Else
                MsgBox("Data anda tidak terdaftar, silahkan masukan dengan benar !", MsgBoxStyle.Information, "Perhatian!")
                TextBox1.Text = ""
                TextBox2.Text = ""
                TextBox1.Focus()
            End If
        End If
    End Sub

    Private Sub CheckBox1_CheckedChanged(sender As Object, e As EventArgs) Handles CheckBox1.CheckedChanged
        If CheckBox1.Checked Then
            TextBox2.PasswordChar = ""
        Else
            TextBox2.PasswordChar = "*"
        End If
    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        End
    End Sub
End Class
