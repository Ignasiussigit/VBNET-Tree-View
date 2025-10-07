Imports System.Data.OleDb
Public Class FormTambahAdmin

    Sub Terbuka()
        TextBox2.Enabled = True
        TextBox3.Enabled = True
        ComboBox1.Enabled = True
    End Sub

    Sub Tekunci()
        TextBox2.Enabled = False
        TextBox3.Enabled = False
        ComboBox1.Enabled = False
    End Sub

    Sub TextBersih()
        TextBox1.Text = ""
        TextBox2.Text = ""
        TextBox3.Text = ""
        ComboBox1.Text = ""
    End Sub

    Sub BatalRubah()
        TextBox2.Enabled = False
        TextBox3.Enabled = False
        ComboBox1.Enabled = False
        TextBox1.Enabled = True
        Button2.Text = "EDIT"
        Button6.Visible = False
    End Sub

    Sub KondisiAwal()
        'Untuk memunculkan TableData di Database untuk di tampilkan ke DataGridView1
        Call Koneksi()
        Da = New OleDbDataAdapter("Select * From TBL_ADMIN", Conn)
        Ds = New DataSet
        Ds.Clear()
        Da.Fill(Ds, "TBL_ADMIN")
        DataGridView1.DataSource = (Ds.Tables("TBL_ADMIN"))

        TextBox2.Enabled = False
        TextBox3.Enabled = False
        ComboBox1.Enabled = False

        ComboBox1.Items.Clear()
        ComboBox1.Items.Add("Admin")
        ComboBox1.Items.Add("User")
        ComboBox1.DropDownStyle = ComboBoxStyle.DropDownList


    End Sub

    Sub KondisiBtnRubah()
        Call KondisiAwal()
        Button2.Text = "EDIT"
        Button2.Enabled = False
        Button1.Enabled = True
        TextBox1.Enabled = True
        TextBox1.Focus()
        Call TextBersih()
    End Sub

    Private Sub FormTambahAdmin_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Call KondisiAwal()
        Button2.Enabled = False
        Button6.Visible = False
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        If Button1.Text = "INPUT" Then
            Call Terbuka()
            TextBox1.Enabled = False
            Button1.Text = "SIMPAN"
        Else
            If TextBox1.Text = "" Or TextBox2.Text = "" Or TextBox3.Text = "" Or ComboBox1.Text = "" Then
                MsgBox("Silahkan Isi data pada kolom yang tersedia", MsgBoxStyle.Information, "PEMBERITAHUAN")
                Call KondisiAwal()
                TextBox1.Enabled = True
                Button1.Text = "INPUT"
            Else
                Call Koneksi()
                Dim SimpanDara As String = "Insert into TBL_ADMIN Values ('" & TextBox1.Text & "', '" & TextBox2.Text & "', '" & TextBox3.Text & "', '" & ComboBox1.Text & "')"
                cmd = New OleDbCommand(SimpanDara, Conn)
                cmd.ExecuteNonQuery()
                MsgBox("Data Anda berhasil di SIMPAN")
                Call TextBersih()
                Call Tekunci()
                Button1.Text = "INPUT"
                TextBox1.Enabled = True
                Call KondisiAwal()
            End If
        End If
    End Sub

    Private Sub TextBox1_KeyPress(sender As Object, e As KeyPressEventArgs) Handles TextBox1.KeyPress
        If e.KeyChar = Chr(13) Then
            Call Koneksi()
            cmd = New OleDbCommand("Select * From TBL_ADMIN Where KodeAdmin='" & TextBox1.Text & "'", Conn)
            Rd = cmd.ExecuteReader
            Rd.Read()
            If Rd.HasRows Then
                TextBox2.Text = Rd.Item("NamaAdmin")
                TextBox3.Text = Rd.Item("PasswordAdmin")
                ComboBox1.Text = Rd.Item("LevelAdmin")
                Button1.Enabled = False
                Button2.Enabled = True
            Else
                MsgBox("Data yang anda masukan tidak ada di dalam database kami")
            End If
        End If
    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        If Button2.Text = "EDIT" Then
            Call Terbuka()
            Button6.Visible = True
            TextBox1.Enabled = False
            Button2.Text = "RUBAH"
        Else
            If TextBox1.Text = "" Or TextBox2.Text = "" Or TextBox3.Text = "" Or ComboBox1.Text = "" Then
                MsgBox("Kolom inputan jangan ada yang kosong!", MsgBoxStyle.Information, "PERHATIAN")
            Else
                Call Koneksi()
                Dim EditData As String = "Update TBL_ADMIN set NamaAdmin='" & TextBox2.Text & "', PasswordAdmin='" & TextBox3.Text & "', LevelAdmin='" & ComboBox1.Text & "' Where KodeAdmin='" & TextBox1.Text & "'"
                cmd = New OleDbCommand(EditData, Conn)
                cmd.ExecuteNonQuery()
                MsgBox("Data Anda berhasil di EDIT BOSS")
                Call KondisiBtnRubah()
            End If
        End If
       
    End Sub

    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click
        If TextBox1.Text = "" Then
            MsgBox("Anda Wajib mengisi di bagian KodeAdmin dan tekan ENTER...")
        Else
            If MessageBox.Show("Anda yakin Ingin menghapus data ini ?", "KONFIRMASI", MessageBoxButtons.YesNo) = Windows.Forms.DialogResult.Yes Then
                Call Koneksi()
                cmd = New OleDbCommand("Select * From TBL_ADMIN Where KodeAdmin='" & TextBox1.Text & "'", Conn)
                Rd = cmd.ExecuteReader
                Rd.Read()
                If Rd.HasRows Then
                    Dim HapusData As String = "Delete From TBL_ADMIN Where KodeAdmin='" & TextBox1.Text & "'"
                    cmd = New OleDbCommand(HapusData, Conn)
                    cmd.ExecuteNonQuery()
                    MsgBox("Data Anda berhasil di HAPUS dari Database kami")
                    MsgBox("Data Anda berhasil di HAPUS dari Database kami")
                    MsgBox("Data Anda berhasil di HAPUS dari Database kami")
                    MsgBox("Data Anda berhasil di HAPUS dari Database kami")
                    Call TextBersih()
                    Call KondisiAwal()
                End If
            End If
        End If
    End Sub

    Private Sub Button5_Click(sender As Object, e As EventArgs) Handles Button5.Click
        Call TextBersih()
        Call BatalRubah()
        Button1.Enabled = True
        Button2.Enabled = False
    End Sub

    Private Sub CheckBox1_CheckedChanged(sender As Object, e As EventArgs) Handles CheckBox1.CheckedChanged
        If CheckBox1.Checked Then
            TextBox3.PasswordChar = ""
        Else
            TextBox3.PasswordChar = "*"
        End If
    End Sub

    Private Sub Button6_Click(sender As Object, e As EventArgs) Handles Button6.Click
        Call BatalRubah()
    End Sub
End Class