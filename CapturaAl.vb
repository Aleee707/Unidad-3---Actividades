Imports System.Windows.Forms.VisualStyles.VisualStyleElement

Public Class CapturaAl
    Private Sub CapturaAl_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        DataGridView1.ColumnCount = 5
        DataGridView1.Columns(0).Name = "ID"
        DataGridView1.Columns(1).Name = "Nombre"
        DataGridView1.Columns(2).Name = "Descripción"
        DataGridView1.Columns(3).Name = "Fecha"
        DataGridView1.Columns(4).Name = "Cantidad"

    End Sub

    Private Sub ComboBox1_SelectedIndexChanged(sender As Object, e As EventArgs)

    End Sub

    Private Sub ComboBox1_SelectedIndexChanged_1(sender As Object, e As EventArgs) Handles ComboBox1.SelectedIndexChanged

    End Sub

    Private Sub ComboBox2_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ComboBox2.SelectedIndexChanged

    End Sub
    Private Sub TextBox3_TextChanged(sender As Object, e As EventArgs) Handles TextBox3.TextChanged

    End Sub

    Private Sub TextBox4_TextChanged(sender As Object, e As EventArgs) Handles TextBox4.TextChanged

    End Sub

    Private Sub TextBox5_TextChanged(sender As Object, e As EventArgs) Handles TextBox5.TextChanged

    End Sub

    Private Sub Label1_Click(sender As Object, e As EventArgs) Handles mostraringresaid.Click

    End Sub

    Private Sub Label2_Click(sender As Object, e As EventArgs) Handles mostrarnombre.Click

    End Sub

    Private Sub Label3_Click(sender As Object, e As EventArgs) Handles mostrardescripcion.Click

    End Sub

    Private Sub Label4_Click(sender As Object, e As EventArgs) Handles mostrarfecha.Click

    End Sub

    Private Sub Label5_Click(sender As Object, e As EventArgs) Handles mostrarcantida.Click

    End Sub
    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        ' Obtener datos
        Dim id As String = ComboBox1.Text
        Dim nombre As String = ComboBox2.Text
        Dim descripcion As String = TextBox3.Text
        Dim fecha As String = TextBox4.Text
        Dim cantidad As String = TextBox5.Text

        ' Validar campos
        If id = "" Or nombre = "" Or descripcion = "" Or fecha = "" Or cantidad = "" Then
            MessageBox.Show("Por favor completa todos los campos.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

        If Not IsNumeric(cantidad) Or Val(cantidad) <= 0 Then
            MessageBox.Show("La cantidad debe ser un número válido mayor que cero.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Exit Sub
        End If

        ' Agregar a DataGridView
        DataGridView1.Rows.Add(id, nombre, descripcion, fecha, cantidad)

        ' Guardar en archivo
        Dim linea As String = $"[{fecha}] ID: {id}, Nombre: {nombre}, Descripción: {descripcion}, Cantidad: {cantidad}"
        Dim rutaArchivo As String = "AlmacenVB.txt"
        My.Computer.FileSystem.WriteAllText(rutaArchivo, linea & vbCrLf, append:=True)

        ' Abrir bloc de notas
        Process.Start("notepad.exe", rutaArchivo)

        ' Limpiar campos
        ComboBox1.SelectedIndex = -1
        ComboBox2.SelectedIndex = -1
        TextBox3.Clear()
        TextBox4.Clear()
        TextBox5.Clear()
    End Sub


    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles btnatras.Click
        Me.Close()

    End Sub

    Private Sub DataGridView1_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles DataGridView1.CellContentClick

    End Sub

    Private Sub Label1_Click_1(sender As Object, e As EventArgs) Handles Label1.Click

    End Sub
End Class