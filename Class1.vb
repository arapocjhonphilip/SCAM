Imports MySql.Data.MySqlClient
Public Class DbConn
    Private connectionString As String = "server=localhost;port=3306;userid=root;password=;database=appointment system"

    Public Function GetConnection() As MySqlConnection
        Return New MySqlConnection(connectionString)
    End Function

End Class
