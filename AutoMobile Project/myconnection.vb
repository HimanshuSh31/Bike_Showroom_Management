Imports System.Data.OleDb

Module connection
    Public cmd As OleDbCommand
    Public con As OleDbConnection
    Public dr As OleDbDataReader
    Public Function myconnection() As Boolean
        con = New OleDbConnection
        con.ConnectionString = "Provider=Microsoft.ACE.OLEDB.12.0;  Data Source=" & Application.StartupPath & "\Automobile.accdb"
        con.Open()
        cmd = New OleDbCommand
        cmd.Connection = con
        con.Close()
    End Function

End Module
