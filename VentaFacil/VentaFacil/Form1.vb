Public Class Form1
    Private Sub btnFormClientes_Click(sender As Object, e As EventArgs) Handles btnFormClientes.Click
        Dim formClientes As New FormClientes()
        formClientes.Show()
        Me.Hide()
    End Sub

    Private Sub btnFormVentas_Click(sender As Object, e As EventArgs) Handles btnFormVentas.Click
        Dim formProductos As New FormProductos()
        formProductos.Show()
        Me.Hide()
    End Sub

    Private Sub btnFormProductos_Click(sender As Object, e As EventArgs) Handles btnFormProductos.Click
        Dim formVentas As New FormVentas()
        formVentas.Show()
        Me.Hide()
    End Sub

    Private Sub btnSalir1_Click(sender As Object, e As EventArgs) Handles btnSalir1.Click
        End
    End Sub
End Class
