Imports System.IO
Imports Dapper
Imports Microsoft.Data.SqlClient

Public Class dbffprojekt
    Dim connectionString As String = "Data Source=Overmind\Instanz2;Persist Security Info=True;Initial Catalog=FFMAGUS;User ID=sa;Password=Darmverschlu55;Timeout=120;TrustServerCertificate=True;"

    Public Function findProjekt(dsn As String) As FFProjekte
        Try

            Using connection As New SqlConnection(connectionString)


                Dim _projekt As FFProjekte = connection.Query(Of FFProjekte)("Select * from Projekte  where DSN = '" & dsn & "'").FirstOrDefault



                Return _projekt
            End Using
        Catch ex As Exception
            Return New FFProjekte
        End Try

        Return New FFProjekte
    End Function

    Public Function FindAkt(dsn As String) As List(Of FFAkt)
        Try


            Using connection As New SqlConnection(connectionString)
                Dim akt As List(Of FFAkt) = connection.Query(Of FFAkt)(
                    "SELECT * FROM Akt WHERE Projekte_DSN = @dsn",
                    New With {.dsn = dsn}
                ).ToList()

                Return akt
            End Using

        Catch ex As Exception
            Return New List(Of FFAkt)
        End Try
        Return New List(Of FFAkt)
    End Function

    Public Function FindBlob(dsn As String) As FFBlob
        Try


            Using connection As New SqlConnection(connectionString)

                Dim blob As FFBlob = connection.Query(Of FFBlob)("Select * from Blob  where UIDLINK_DSN = '" & dsn & "'").FirstOrDefault
                Return blob
            End Using

        Catch ex As Exception
            Return New FFBlob
        End Try
        Return New FFBlob
    End Function

    Public Function FindAdresse(dsn As String) As FFAdresse
        Try


            Using connection As New SqlConnection(connectionString)

                Dim Adr As FFAdresse = connection.Query(Of FFAdresse)("Select * from AD  where DSN = '" & dsn & "'").FirstOrDefault
                Return Adr
            End Using

        Catch ex As Exception
            Return New FFAdresse
        End Try
        Return New FFAdresse
    End Function

    Public Function Entbloppen(blob As FFBlob, pfadarbN As string) As String
        Try
        'If Not Directory.Exists(Path.Combine(pfadarbN, aktVertrag.ID.ToString)) Then
        '    Dim di As New DirectoryInfo(Path.Combine(IO.Path.GetTempPath, aktVertrag.ID.ToString))
        '    di.Create()
        'End If
        Dim DokuName = blob.strSourceFilename
            Dim BlobArray() As Byte
            Dim fs As New FileStream(Path.Combine(pfadarbN, DokuName), FileMode.Create, FileAccess.Write)
             Dim bw As New BinaryWriter(fs)

            BlobArray = blob.Blob
       
        bw.Write(BlobArray)
        bw.Flush()
        bw.Close()
        Return Path.Combine(Path.Combine(pfadarbN, DokuName))
        Catch ex As Exception
        'no action
        Return String.Empty
        End Try

    End Function

    Public Function Pfadanlegen(Pfad As String, Name As String) As String

        If Not Directory.Exists(Path.Combine(Pfad, Name)) Then
            Dim di As New DirectoryInfo(Path.Combine(Pfad, Name))
            di.Create()
            'Return di.ToString()
        End If
        Return Path.Combine(Pfad, Name)
    End Function

End Class
