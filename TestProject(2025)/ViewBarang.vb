Imports System.Data.OleDb
Public Class ViewBarang

    Private Sub ViewBarang_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Call KondisiAwal()
        Call TotBrg()
        'Pemberian warna selang seling pada DataGridView
        DataGridView1.AlternatingRowsDefaultCellStyle.BackColor = Color.Tomato
    End Sub

    Sub KondisiAwal()
        Call Koneksi()
        Da = New OleDbDataAdapter("Select * From TBL_BARANG", Conn)
        Ds = New DataSet
        Ds.Clear()
        Da.Fill(Ds, "TBL_BARANG")
        DataGridView1.DataSource = (Ds.Tables("TBL_BARANG"))

    End Sub

    Sub TotBrg()
        Dim Hsl
        Hsl = DataGridView1.RowCount
        Label3.Text = Hsl - 1
    End Sub
End Class