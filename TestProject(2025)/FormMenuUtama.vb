Public Class FormMenuUtama

    
    Private Sub Form1_FormClosing(sender As Object, e As FormClosingEventArgs) Handles MyBase.FormClosing
        ' Tampilkan pesan konfirmasi kepada pengguna
        Dim result As DialogResult = MessageBox.Show("Apakah Anda yakin ingin keluar?", "Konfirmasi Keluar", MessageBoxButtons.YesNo, MessageBoxIcon.Question)

        ' Jika pengguna memilih "No", batalkan penutupan form
        If result = DialogResult.No Then
            e.Cancel = True ' Membatalkan penutupan form
        Else
            Form1.Show()
            Form1.TextBox2.Text = ""
            Form1.TextBox2.Focus()
        End If
    End Sub


    Private Sub FormMenuUtama_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        TreeView1.Height = Me.Height
        PictureBox1.Width = Me.Width
        tanggal2.Text = Today

        '=====================================================
        'MEMBUAT TreeView ada icon folder-nya dan file 
        '=====================================================
        'FOLDER PERTAMA
        TreeView1.Nodes.Clear()
        TreeView1.ImageList = ImageList1

        Dim DataMaster As TreeNode = TreeView1.Nodes.Add("DATA MASTER")
        DataMaster.ImageIndex = 0
        DataMaster.SelectedImageIndex = 0

        DataMaster.Nodes.Add("Tambah Admin").ImageIndex = 1
        DataMaster.Nodes(0).SelectedImageIndex = 1

        DataMaster.Nodes.Add("Tambah Supplier").ImageIndex = 1
        DataMaster.Nodes(1).SelectedImageIndex = 1

        DataMaster.Nodes.Add("Tambah Kategori Barang").ImageIndex = 1
        DataMaster.Nodes(2).SelectedImageIndex = 1

        DataMaster.Nodes.Add("Tambah Barang").ImageIndex = 1
        DataMaster.Nodes(3).SelectedImageIndex = 1

        'FOLDER KE-DUA
        Dim DataTransaksi As TreeNode = TreeView1.Nodes.Add("DATA TRANSAKSI")
        DataTransaksi.ImageIndex = 0
        DataTransaksi.SelectedImageIndex = 0

        DataTransaksi.Nodes.Add("PENERIMAAN BARANG").ImageIndex = 1
        DataTransaksi.Nodes(0).SelectedImageIndex = 1

        DataTransaksi.Nodes.Add("PENJUALAN BARANG").ImageIndex = 1
        DataTransaksi.Nodes(1).SelectedImageIndex = 1

        'BAGIAN LAPORAN
        Dim Laporan As TreeNode = TreeView1.Nodes.Add("LAPORAN")
        Laporan.ImageIndex = 2
        Laporan.SelectedImageIndex = 2

        Call Role()
    End Sub

    'Mengatur role ADMIN dan USER (Update 24 April 2025) Versi ChatGPT
    Public Sub Role()
        If level2.Text = "User" Then
            Dim nodesToRemove As New List(Of TreeNode)

            For Each node As TreeNode In TreeView1.Nodes
                If node.Text = "DATA MASTER" Then
                    ' Hapus child yang bukan Tambah Barang atau Tambah Kategori Barang
                    Dim childToRemove As New List(Of TreeNode)
                    For Each child As TreeNode In node.Nodes
                        If child.Text <> "Tambah Barang" AndAlso child.Text <> "Tambah Kategori Barang" Then
                            childToRemove.Add(child)
                        End If
                    Next
                    For Each child In childToRemove
                        node.Nodes.Remove(child)
                    Next

                ElseIf node.Text = "DATA TRANSAKSI" Then
                    nodesToRemove.Add(node) ' Simpan node yang akan dihapus
                End If
            Next

            ' Hapus node yang disimpan setelah loop
            For Each node In nodesToRemove
                TreeView1.Nodes.Remove(node)
            Next
        End If
    End Sub

    Private Sub Timer1_Tick(sender As Object, e As EventArgs) Handles Timer1.Tick
        jam2.Text = TimeOfDay
    End Sub


    Private Sub TreeView1_NodeMouseDoubleClick(sender As Object, e As TreeNodeMouseClickEventArgs) Handles TreeView1.NodeMouseDoubleClick
        If e.Node.Text = "Tambah Admin" Then
            FormTambahAdmin.Show()
        ElseIf e.Node.Text = "Tambah Supplier" Then
            FormTambahSupplier.Show()
        ElseIf e.Node.Text = "Tambah Kategori Barang" Then
            FormMasterKategoriBarang.Show()
        ElseIf e.Node.Text = "Tambah Barang" Then
            FormMasterBarang.Show()
        ElseIf e.Node.Text = "PENERIMAAN BARANG" Then
            FormTransTerimaBarang.Show()
        End If
    End Sub




End Class