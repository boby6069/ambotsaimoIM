Imports MySql.Data.MySqlClient

Module DatabaseConnection
    Public Function GetConnection() As MySqlConnection
        ' 🔧 Change these details to match your own database setup
        Dim connectionString As String = "server=localhost;user id=root;password=;database=parking;"
        Return New MySqlConnection(connectionString)
    End Function
End Module