Imports System.Data.OleDb
Public Class FormTransTerimaBarang

    Private Sub FormTransTerimaBarang_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Call KondisiAwal()
        Call MunculKodeSupplier()
    End Sub
    Sub KondisiAwal()
        Label7.Text = ""
        Label8.Text = ""
        Label9.Text = ""
        Label15.Text = Today
        TextBox2.Enabled = False
        Label17.Text = FormMenuUtama.nama2.Text

        ComboBox1.DropDownStyle = ComboBoxStyle.DropDownList
        Call BuatKolom()
        Call NomorOtomatis()
    End Sub
    Private Sub Button5_Click(sender As Object, e As EventArgs) Handles Button5.Click
        FormDetailTerima.Show()
    End Sub
    Private Sub Timer1_Tick(sender As Object, e As EventArgs) Handles Timer1.Tick
        Label16.Text = TimeOfDay
    End Sub
    'Kode dibawah ini untuk membuat nomor secara otomatis
    Sub NomorOtomatis()
        Call Koneksi()
        cmd = New OleDbCommand("Select * From TBL_TERIMA Where NoTerima in (Select Max(NoTerima) From TBL_TERIMA)", Conn)
        Dim UrutanKode As String
        Dim Hitung As Long
        Rd = cmd.ExecuteReader
        Rd.Read()
        If Not Rd.Read Then
            UrutanKode = "T" + Format(Now, "yyMMdd") + "001"
        Else
            Hitung = Microsoft.VisualBasic.Right(Rd.GetString(0), 9) + 1
            UrutanKode = "T" + Format(Now, "yyMMdd") + Microsoft.VisualBasic.Right("000" & Hitung, 3)
        End If
        LBLNoTerima.Text = UrutanKode
    End Sub

    'kode dibawah untuk mengambil table database supplier di dalam combobox1
    Sub MunculKodeSupplier()
        Call Koneksi()
        ComboBox1.Items.Clear()
        cmd = New OleDbCommand("Select * From TBL_SUPPLIER", Conn)
        Rd = cmd.ExecuteReader
        Do While Rd.Read
            ComboBox1.Items.Add(Rd.Item(0))
        Loop
    End Sub
    'kode dibawah ini untuk mengambil data sesuai dipilih yang berada di combobox1
    Private Sub ComboBox1_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ComboBox1.SelectedIndexChanged
        Call Koneksi()
        cmd = New OleDbCommand("Select * From TBL_SUPPLIER Where KodeSupplier ='" & ComboBox1.Text & "'", Conn)
        Rd = cmd.ExecuteReader
        Rd.Read()
        If Rd.HasRows Then
            Label7.Text = Rd!NamaSupplier
            Label8.Text = Rd!AlamatSupplier
            Label9.Text = Rd!TelpSupplier
        End If

    End Sub

    Private Sub TextBox1_KeyPress(sender As Object, e As KeyPressEventArgs) Handles TextBox1.KeyPress
        If e.KeyChar = Chr(13) Then
            Call Koneksi()
            cmd = New OleDbCommand("Select * From TBL_BARANG Where KodeBarang = '" & TextBox1.Text & "'", Conn)
            Rd = cmd.ExecuteReader
            Rd.Read()
            If Rd.HasRows Then
                Label20.Text = Rd.Item("NamaBarang")
                Label22.Text = Rd.Item("HargaBarang")
                TextBox2.Enabled = True
            End If
        End If
    End Sub

    'Kode dibawah untuk membuat kolom pada DataGridVIew
    Sub BuatKolom()
        DataGridView1.Columns.Clear()
        DataGridView1.Columns.Add("Kode", "Kode")
        DataGridView1.Columns.Add("Nama", "NamaBarang")
        DataGridView1.Columns.Add("Harga", "Harga")
        DataGridView1.Columns.Add("Jumlah", "Jumlah")
        DataGridView1.Columns.Add("Subtotal", "Subtotal")
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        If Label20.Text = "" Or TextBox2.Text = "" Then
            MsgBox("Silahkan Masukan KodeBarang dan Tekan ENTER", MsgBoxStyle.Exclamation, "Pringatan")
        Else
            DataGridView1.Rows.Add(New String() {TextBox1.Text, Label20.Text, Label22.Text, TextBox2.Text, Val(Label22.Text) * Val(TextBox2.Text)})
        End If
    End Sub

    Sub RumusSubtotal()
        Dim hitung As Integer = 0
        For i As Integer = 0 To DataGridView1.Rows.Count - 1
            hitung = hitung + DataGridView1.Rows(i).Cells(4).Value
            Label11.Text = hitung
        Next
    End Sub

    Private Sub Button6_Click(sender As Object, e As EventArgs) Handles Button6.Click
        ViewBarang.Show()
    End Sub

    
End Class