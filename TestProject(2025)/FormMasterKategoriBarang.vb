Imports System.Data.OleDb
Public Class FormMasterKategoriBarang

    Sub KondisiAwal()
        Call Koneksi()
        Da = New OleDbDataAdapter("Select * From TBL_KATEGORI", Conn)
        Ds = New DataSet
        Ds.Clear()
        Da.Fill(Ds, "TBL_KATEGORI")
        DataGridView1.DataSource = (Ds.Tables("TBL_KATEGORI"))

        TextBox2.Enabled = False
        TextBox3.Enabled = False

        Button5.Visible = False
        Button2.Enabled = False
    End Sub

    Sub TextBuka()
        TextBox1.Enabled = False
        TextBox2.Enabled = True
        TextBox3.Enabled = True
    End Sub
    Sub TextTutup()
        TextBox1.Enabled = True
        TextBox2.Enabled = False
        TextBox3.Enabled = False
    End Sub

    Sub TextBersih()
        TextBox1.Text = ""
        TextBox2.Text = ""
        TextBox3.Text = ""
    End Sub
    Private Sub FormMasterKategoriBarang_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Call KondisiAwal()
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        If Button1.Text = "INPUT" Then
            Call TextBuka()
            Button1.Text = "SIMPAN"
        Else
            If TextBox1.Text = "" Or TextBox2.Text = "" Or TextBox3.Text = "" Then
                MsgBox("Silahkan di isi semua kolom nya", MsgBoxStyle.Exclamation, "PERHATIAN")
                Call TextTutup()
                Button1.Text = "INPUT"
            Else
                Call Koneksi()
                Dim SimpanData As String = "Insert into TBL_KATEGORI values ('" & TextBox1.Text & "','" & TextBox2.Text & "','" & TextBox3.Text & "')"
                cmd = New OleDbCommand(SimpanData, Conn)
                cmd.ExecuteNonQuery()
                MsgBox("Data berhasil di SIMPAN!", MsgBoxStyle.Information, "PERHATIAN")
                Button1.Text = "INPUT"
                Call KondisiAwal()
                Call TextBersih()
                Call TextTutup()
            End If
        End If
    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        If Button2.Text = "EDIT" Then
            Call TextBuka()
            Button5.Visible = True
            Button2.Text = "RUBAH"
        Else
            If TextBox1.Text = "" Or TextBox2.Text = "" Or TextBox3.Text = "" Then
                MsgBox("Semua Data wajib diisi semua!!")
                Call TextTutup()
                Button5.Visible = False
                Button2.Text = "EDIT"
            Else
                Call Koneksi()
                Dim EditData As String = "Update TBL_KATEGORI Set NamaKategori='" & TextBox2.Text & "', KeteranganKategori='" & TextBox3.Text & "' where KodeKategori='" & TextBox1.Text & "'"
                cmd = New OleDbCommand(EditData, Conn)
                cmd.ExecuteNonQuery()
                MsgBox("Data anda berhasil di edit!")
                Call KondisiAwal()
                Call TextBersih()
                Call TextTutup()
                Button2.Text = "EDIT"
                Button1.Enabled = True
            End If
        End If
    End Sub

    Private Sub TextBox1_KeyPress(sender As Object, e As KeyPressEventArgs) Handles TextBox1.KeyPress
        If e.KeyChar = Chr(13) Then
            Call Koneksi()
            cmd = New OleDbCommand("Select * From TBL_KATEGORI Where KodeKategori='" & TextBox1.Text & "'", Conn)
            Rd = cmd.ExecuteReader
            Rd.Read()
            If Rd.HasRows Then
                TextBox2.Text = Rd.Item("NamaKategori")
                TextBox3.Text = Rd.Item("KeteranganKategori")
                Button2.Enabled = True
                Button1.Enabled = False
            Else
                MsgBox("Data yang lu cari kagak ada bejirr...", MsgBoxStyle.Information, "PRINGATAN")
            End If
        End If
    End Sub

    Private Sub Button5_Click(sender As Object, e As EventArgs) Handles Button5.Click
        Call TextTutup()
        Button2.Text = "EDIT"
    End Sub

    Private Sub Button4_Click(sender As Object, e As EventArgs) Handles Button4.Click
        Call TextBersih()
        Call TextTutup()
        Button5.Visible = False
        Button2.Text = "EDIT"
        Button2.Enabled = False
        Button1.Enabled = True
    End Sub

    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click
        If TextBox1.Text = "" Then
            MsgBox("Harap isikan pada kolom KodeKategori lalu tekan ENTER!", MsgBoxStyle.Information, "PERHATIAN")
        Else
            If MessageBox.Show("Anda yakin ingin menghapusnya?", "INFO", MessageBoxButtons.YesNo) = Windows.Forms.DialogResult.Yes Then
                Call Koneksi()
                Dim HapusData As String = "Delete From TBL_KATEGORI Where KodeKategori='" & TextBox1.Text & "'"
                cmd = New OleDbCommand(HapusData, Conn)
                cmd.ExecuteNonQuery()
                MsgBox("Data Anda berhasil di HAPUS dari Databas kami!")
                Call KondisiAwal()
                Call TextBersih()
                Button1.Enabled = True
            Else
                MsgBox("Data anda masih aman boyy!!")
            End If
        End If
    End Sub
End Class