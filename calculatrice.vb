Public Class Form1

    Dim nombre1 As Double
    Dim nombre2 As Double
    Dim resultat As Double

    Private Sub btnCalculer_Click(sender As Object, e As EventArgs) Handles btnCalculer.Click
        nombre1 = Val(txtNombre1.Text)
        nombre2 = Val(txtNombre2.Text)
        Select Case cboOperation.Text
            Case "+"
                resultat = nombre1 + nombre2
            Case "-"
                resultat = nombre1 - nombre2
            Case "*"
                resultat = nombre1 * nombre2
            Case "/"
                If nombre2 = 0 Then
                    MessageBox.Show("Erreur")
                    Exit Sub
                End If
                resultat = nombre1 / nombre2
            Case Else
                MessageBox.Show("Erreur")
                Exit Sub
        End Select
        txtResultat.Text = resultat.ToString()
    End Sub
    Private Sub btnEffacer_Click(sender As Object, e As EventArgs) Handles btnEffacer.Click
        txtNombre1.Clear()
        txtNombre2.Clear()
        txtResultat.Clear()
        cboOperation.SelectedIndex = -1
    End Sub
End Class


