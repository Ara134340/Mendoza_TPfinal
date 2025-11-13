Imports MySql.Data.MySqlClient

Public Class BASEDEDATOS

    Public conexion As New MySqlConnection("server=localhost;user id=root;password=;database=sistema_ventas")
    Public comando As MySqlCommand
    Public Sub abrirConexion()
        If conexion.State = ConnectionState.Closed Then
            conexion.Open()
        End If
    End Sub

    Public Sub cerrarConexion()
        If conexion.State = ConnectionState.Open Then
            conexion.Close()
        End If
    End Sub

End Class
