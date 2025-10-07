Imports System.Data.OleDb
Public Class FormMasterBarang

    Sub KondisiAwal()
        Call Koneksi()
        Da = New OleDbDataAdapter("Select * From TBL_BARANG", Conn)
        Ds = New DataSet
        Ds.Clear()
        Da.Fill(Ds, "TBL_BARANG")
        DataGridView1.DataSource = (Ds.Tables("TBL_BARANG"))
        'pemberian warna pada datagridview
        DataGridView1.AlternatingRowsDefaultCellStyle.BackColor = Color.MediumAquamarine

        TextBox1.Enabled = True
        TextBox2.Enabled = False
        ComboBox1.Enabled = False
        TextBox3.Enabled = False
        TextBox4.Enabled = False
        ComboBox2.Enabled = False
        TextBox1.MaxLength = 3

        ComboBox1.DropDownStyle = ComboBoxStyle.DropDownList
        ComboBox2.DropDownStyle = ComboBoxStyle.DropDownList

        ComboBox2.Items.Clear()
        ComboBox2.Items.Add("PCS")
        ComboBox2.Items.Add("PACK")

        Call MunculBarang()

        
    End Sub

    Sub TampilTotal()
        Dim Tot
        Tot = DataGridView1.RowCount
        Label10.Text = Tot - 1
    End Sub

    Sub TextBuka()
        TextBox1.Enabled = False
        TextBox2.Enabled = True
        ComboBox1.Enabled = True
        TextBox3.Enabled = True
        TextBox4.Enabled = True
        ComboBox2.Enabled = True
    End Sub

    Private Sub FormMasterBarang_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Call KondisiAwal()
        Call TampilTotal()
        Button5.Visible = False
        Button2.Enabled = False
    End Sub

    Sub TextBersih()
        TextBox1.Text = ""
        TextBox2.Text = ""
        ComboBox1.Text = ""
        Label11.Text = ""
        TextBox3.Text = ""
        TextBox4.Text = ""
        ComboBox2.Text = ""
    End Sub

    Sub DataBersih()
        Call KondisiAwal()
        Call TextBersih()
        Button2.Enabled = False
        Button2.Text = "EDIT"
        Button1.Enabled = True
        Button5.Visible = False
    End Sub

    Sub KondisiEdit()
        TextBox1.Enabled = False
        TextBox2.Enabled = True
        ComboBox1.Enabled = True
        TextBox3.Enabled = True
        TextBox4.Enabled = True
        ComboBox2.Enabled = True
        Button5.Visible = True
    End Sub

    Sub BatalRubah()
        TextBox1.Enabled = True
        TextBox2.Enabled = False
        ComboBox1.Enabled = False
        TextBox3.Enabled = False
        TextBox4.Enabled = False
        ComboBox2.Enabled = False
        Button5.Visible = False
        Button2.Text = "EDIT"
    End Sub

    Sub MunculBarang()
        Call Koneksi()
        ComboBox1.Items.Clear()
        cmd = New OleDbCommand("Select * From TBL_KATEGORI", Conn)
        Rd = cmd.ExecuteReader
        Do While Rd.Read
            ComboBox1.Items.Add(Rd.Item(0))
        Loop
    End Sub
    'memunculkan Text ketika user telah memilih pada kategori barang
    Private Sub ComboBox1_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ComboBox1.SelectedIndexChanged
        Call Koneksi()
        cmd = New OleDbCommand("Select * From TBL_KATEGORI Where KodeKategori = '" & ComboBox1.Text & "'", Conn)
        Rd = cmd.ExecuteReader
        Rd.Read()
        If Rd.HasRows Then
            Label11.Text = Rd.Item("NamaKategori")
        End If
    End Sub
 
    Private Sub Button4_Click(sender As Object, e As EventArgs) Handles Button4.Click
        Call DataBersih()
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        If Button1.Text = "INPUT" Then
            Call TextBuka()
            Button1.Text = "SIMPAN"
        Else
            If TextBox1.Text = "" Or TextBox2.Text = "" Or ComboBox1.Text = "" Or TextBox3.Text = "" Or TextBox4.Text = "" Or ComboBox2.Text = "" Then
                MsgBox("Harap mengisikan semua semua form")
                Call KondisiAwal()
                Call TextBersih()
                TextBox1.Enabled = True
                Button1.Text = "INPUT"
            Else
                Call Koneksi()
                Dim SimpanData As String = "Insert into TBL_BARANG Values ('" & TextBox1.Text & "','" & TextBox2.Text & "','" & ComboBox1.Text & "','" & TextBox3.Text & "','" & TextBox4.Text & "','" & ComboBox2.Text & "')"
                cmd = New OleDbCommand(SimpanData, Conn)
                cmd.ExecuteNonQuery()
                MsgBox("Data anda telah di tambahkan ke dalam DATABASE Barang kami !")
                Call KondisiAwal()
                Call TextBersih()
                Button1.Text = "INPUT"
            End If
        End If
    End Sub

    Private Sub TextBox1_KeyPress(sender As Object, e As KeyPressEventArgs) Handles TextBox1.KeyPress
        If e.KeyChar = Chr(13) Then
            Call Koneksi()
            cmd = New OleDbCommand("Select * From TBL_BARANG Where KodeBarang = '" & TextBox1.Text & "'", Conn)
            Rd = cmd.ExecuteReader
            Rd.Read()
            If Rd.HasRows Then
                TextBox2.Text = Rd.Item("NamaBarang")
                TextBox3.Text = Rd.Item("HargaBarang")
                TextBox4.Text = Rd.Item("JumlahBarang")
                ComboBox2.Text = Rd.Item("SatuanBarang")
                ComboBox1.Text = Rd.Item("KodeKategori")
                Button1.Enabled = False
                Button2.Enabled = True
            Else
                MsgBox("Data yang anda cari kagak ada bejirr...",MsgBoxStyle.Information,"Sekedar INFORMASI")
            End If
        End If
    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        If Button2.Text = "EDIT" Then
            Call KondisiEdit()
            Button2.Text = "RUBAH"
        Else
            Call Koneksi()
            If MessageBox.Show("Anda yakin ingin mengedit-Nya?", "INFO EDIT AJE..", MessageBoxButtons.YesNo) = Windows.Forms.DialogResult.Yes Then
                Dim EditData As String = "UPDATE TBL_BARANG Set NamaBarang ='" & TextBox2.Text & "', KodeKategori ='" & ComboBox1.Text & "', HargaBarang ='" & TextBox3.Text & "', JumlahBarang ='" & TextBox4.Text & "', SatuanBarang ='" & ComboBox2.Text & "' Where KodeBarang ='" & TextBox1.Text & "'"
                cmd = New OleDbCommand(EditData, Conn)
                cmd.ExecuteNonQuery()
                MsgBox("Data anda berhasil di EDIT")
                Call KondisiAwal()
                Call DataBersih()
            End If
        End If
    End Sub

   
    Private Sub Button5_Click(sender As Object, e As EventArgs) Handles Button5.Click
        Call BatalRubah()
    End Sub

    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click
        If TextBox1.Text = "" Then
            MsgBox("Silahkan anda inputkan no KodeBarang dan tekan ENTER jika ingin menghapus", MsgBoxStyle.Exclamation, "PERINGATAN")
        Else
            If MessageBox.Show("Anda yakin ingin menghapus-Nya?", "KONFIRMASI HAPUS!", MessageBoxButtons.OKCancel) = Windows.Forms.DialogResult.OK Then
                Call Koneksi()
                Dim HapusData As String = "DELETE From TBL_BARANG Where KodeBarang='" & TextBox1.Text & "'"
                cmd = New OleDbCommand(HapusData, Conn)
                cmd.ExecuteNonQuery()
                MsgBox("Data berhasil Di HAPUS dalam DATABASE kami!")
                Call KondisiAwal()
                Call DataBersih()
            Else
                MsgBox("Data anda masih aman dalam DATABASE Kami :)")
            End If

        End If
    End Sub
End Class