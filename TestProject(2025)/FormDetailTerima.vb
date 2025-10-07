Imports System.Data.OleDb
Public Class FormDetailTerima

    Private Sub FormDetailTerima_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Call KondisiAwal()
    End Sub

    Sub KondisiAwal()
        Da = New OleDbDataAdapter("Select * From TBL_DETAILTERIMA", Conn)
        Ds = New DataSet
        Ds.Clear()
        Da.Fill(Ds, "TBL_DETAILTERIMA")
        DataGridView1.DataSource = (Ds.Tables("TBL_DETAILTERIMA"))

    End Sub
End Class