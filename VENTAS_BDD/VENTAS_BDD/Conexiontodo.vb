Imports MySql.Data.MySqlClient

Public Class Conexiontodo
    Private Shared _cadenaConexion As String = "server=localhost;user id=root;password=;database=sistema_ventas"

    Public Shared Function ObtenerConexion() As MySqlConnection
        Return New MySqlConnection(_cadenaConexion)
    End Function


End Class
