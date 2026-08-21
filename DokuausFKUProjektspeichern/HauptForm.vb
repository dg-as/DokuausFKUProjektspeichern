

Imports Dapper
Imports Microsoft.Data.SqlClient
Imports Microsoft.VisualBasic.ApplicationServices

Public Class HauptForm
    Inherits MetroFramework.Forms.MetroForm

    Dim Pfad = "Z:\92_IT\0_intern\Dokumente_gekündigteProjekte"
    Dim ffprojekt = New dbffprojekt
    Dim name
    Dim PfadzumArbN
    Dim _blob As FFBlob
    Dim _AD As FFAdresse

    Dim connectionString As String = "Data Source=Overmind\Instanz2;Persist Security Info=True;Initial Catalog=FFMAGUS;User ID=sa;Password=Darmverschlu55;Timeout=120;TrustServerCertificate=True;"

    Private Async Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Try


            Dim _pdsn = ffprojekt.findProjekt("{1DDCF5E9-CD51-42EC-9D19-9DFB537D29C6}")

            Dim pfadzumArbG = ffprojekt.Pfadanlegen(Pfad, _pdsn.STICHWORT)

            Dim _Aktivitäten As List(Of FFAkt) = ffprojekt.FindAkt(_pdsn.DSN.ToString)




            For Each item As FFAkt In _Aktivitäten
                If item.AD_DSN.HasValue Then


                    If item.AD_DSN = Guid.Empty Then

                    Else
                        _AD = ffprojekt.FindAdresse(item.AD_DSN.ToString)

                        If Not IsNothing(_AD.NAME) Then
                            name = _AD.NAME
                            PfadzumArbN = ffprojekt.Pfadanlegen(pfadzumArbG, _AD.NAME)
                            _blob = ffprojekt.FindBlob(item.DSN.ToString)
                            If Not IsNothing(_blob) Then
                                If Not _blob.DSN = Guid.Empty Then
                                    ffprojekt.Entbloppen(_blob, PfadzumArbN)
                                Else
                                    MsgBox("ja")
                                End If
                            End If
                        Else
                            name = _AD.IDX_FIRMA
                            PfadzumArbN = ffprojekt.Pfadanlegen(pfadzumArbG, "")
                            _blob = ffprojekt.FindBlob(item.DSN.ToString)
                            If Not IsNothing(_blob) Then
                                If Not _blob.DSN = Guid.Empty Then
                                    ffprojekt.Entbloppen(_blob, PfadzumArbN)
                                Else
                                    MsgBox("ja")
                                End If
                            End If
                        End If

                    End If
                Else
                    If Not IsNothing(item.AD_DSN) Then
                        name = _AD.IDX_FIRMA
                        PfadzumArbN = ffprojekt.Pfadanlegen(pfadzumArbG, "")
                        _blob = ffprojekt.FindBlob(item.DSN.ToString)
                        If Not IsNothing(_blob) Then
                            If Not _blob.DSN = Guid.Empty Then
                                ffprojekt.Entbloppen(_blob, PfadzumArbN)
                            Else
                                MsgBox("ja")
                            End If
                        End If

                     Else
                        PfadzumArbN = ffprojekt.Pfadanlegen(pfadzumArbG, "")
                        _blob = ffprojekt.FindBlob(item.DSN.ToString)
                        If Not IsNothing(_blob) Then
                            If Not _blob.DSN = Guid.Empty Then
                                ffprojekt.Entbloppen(_blob, PfadzumArbN)
                            Else
                                MsgBox("ja")
                            End If
                        End If
                    End If

                End If
            Next




        Catch ex As Exception

            MessageBox.Show(
                ex.Message,
                "Datenbankfehler",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error)

        End Try
        Me.Close()
    End Sub

End Class
