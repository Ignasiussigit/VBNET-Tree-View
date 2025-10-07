Imports System.Data.OleDb
Public Class FormTambahSupplier

    Sub KondisiAwal()
        Call Koneksi()
        Da = New OleDbDataAdapter("Select * From TBL_SUPPLIER", Conn)
        Ds = New DataSet
        Ds.Clear()
        Da.Fill(Ds, "TBL_SUPPLIER")
        DataGridView1.DataSource = (Ds.Tables("TBL_SUPPLIER"))

        TextBox2.Enabled = False
        TextBox3.Enabled = False
        TextBox4.Enabled = False

    End Sub

    Sub KondisiRubah()
        Call KondisiAwal()
        TextBox1.Enabled = True
        Button2.Enabled = False
        Call TexBersih()
        Button1.Enabled = True
        Button2.Text = "EDIT"
        TextBox1.Focus()
    End Sub

    Sub TextBuka()
        TextBox2.Enabled = True
        TextBox3.Enabled = True
        TextBox4.Enabled = True
    End Sub

    Sub TexBersih()
        TextBox1.Text = ""
        TextBox2.Text = ""
        TextBox3.Text = ""
        TextBox4.Text = ""
    End Sub


    Sub BatalRubah()
        TextBox1.Enabled = True
        TextBox2.Enabled = False
        TextBox3.Enabled = False
        TextBox4.Enabled = False
        Button6.Visible = False
        Button2.Text = "EDIT"
    End Sub

    Sub ValidasiSimpan()
        Call TexBersih()
        TextBox1.Enabled = True
        TextBox2.Enabled = False
        TextBox3.Enabled = False
        TextBox4.Enabled = False
        Button1.Text = "INPUT"
        TextBox1.Focus()
    End Sub

    Private Sub FormTambahSupplier_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Call KondisiAwal()
        Button2.Enabled = False
        TextBox1.MaxLength = 3
        Button6.Visible = False
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        If Button1.Text = "INPUT" Then
            Call TextBuka()
            TextBox1.Enabled = False
            Button1.Text = "SIMPAN"
        Else
            If TextBox1.Text = "" Or TextBox2.Text = "" Or TextBox3.Text = "" Or TextBox4.Text = "" Then
                MsgBox("Semua kolom wajib di isikan", MsgBoxStyle.Information, "PERHATIAN")
                Call ValidasiSimpan()
            Else
                Call Koneksi()
                Dim SimpanData As String = "Insert into TBL_SUPPLIER values ('" & TextBox1.Text & "','" & TextBox2.Text & "', '" & TextBox3.Text & "','" & TextBox4.Text & "')"
                cmd = New OleDbCommand(SimpanData, Conn)
                cmd.ExecuteNonQuery()
                MsgBox("Data anda berhasil diTambahkan di TBL_SUPPLIER")
                Call KondisiAwal()
                TextBox1.Enabled = True
                Call TexBersih()
                Button1.Text = "INPUT"
            End If
        End If
    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        If Button2.Text = "EDIT" Then
            Call TextBuka()
            Button6.Visible = True
            TextBox1.Enabled = False
            Button2.Text = "RUBAH"
        Else
            If MessageBox.Show("Anda Yakin ingin mengubah nya?", "PERINGATAN RUBAH", MessageBoxButtons.YesNo) = Windows.Forms.DialogResult.Yes Then
                Dim EditData As String = "Update TBL_SUPPLIER Set NamaSupplier='" & TextBox2.Text & "', AlamatSupplier='" & TextBox3.Text & "', TelpSupplier='" & TextBox4.Text & "' Where KodeSupplier='" & TextBox1.Text & "'"
                cmd = New OleDbCommand(EditData, Conn)
                cmd.ExecuteNonQuery()
                MsgBox("Data Anda berhasil di Edit kedalam Database")
                Call KondisiRubah()
            Else
                MsgBox("Data Anda masih aman")
            End If
        End If
    End Sub

    Private Sub TextBox1_KeyPress(sender As Object, e As KeyPressEventArgs) Handles TextBox1.KeyPress
        If e.KeyChar = Chr(13) Then
            Call Koneksi()
            cmd = New OleDbCommand("Select * From TBL_SUPPLIER Where KodeSupplier='" & TextBox1.Text & "'", Conn)
            Rd = cmd.ExecuteReader
            Rd.Read()
            If Rd.HasRows Then
                TextBox2.Text = Rd.Item("NamaSupplier")
                TextBox3.Text = Rd.Item("AlamatSupplier")
                TextBox4.Text = Rd.Item("TelpSupplier")
                Button2.Enabled = True
                Button1.Enabled = False
            Else
                MsgBox("Data yang anda ketik tidak ada dalam Database KAMI", MsgBoxStyle.Information, "PEMBERITAHUAN")
            End If
        End If
    End Sub

    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click
        If TextBox1.Text = "" Then
            MsgBox("Data KodeAdmin wajib disii jiki ingin menghapus data nya")
        Else
            If MessageBox.Show("Anda yakin ingin mengpus Data ini ?", "PERINGATAN HAPUS!", MessageBoxButtons.YesNo) = Windows.Forms.DialogResult.Yes Then
                Dim HapusData As String = "DELETE From TBL_SUPPLIER Where KodeSupplier='" & TextBox1.Text & "'"
                cmd = New OleDbCommand(HapusData, Conn)
                cmd.ExecuteNonQuery()
                MsgBox("Data Anda berhasil di HAPUS dalam Database kami")
                Call TexBersih()
                Button1.Enabled = True
                Button2.Enabled = False
                Call KondisiAwal()
            Else
                MsgBox("Data anda masih aman Boiii")
            End If
        End If
    End Sub

    Private Sub Button6_Click(sender As Object, e As EventArgs) Handles Button6.Click
        Call BatalRubah()
    End Sub

    Private Sub Button4_Click(sender As Object, e As EventArgs) Handles Button4.Click
        Call TexBersih()
        Call BatalRubah()
        Button2.Enabled = False
        Button1.Enabled = True
    End Sub
End Class