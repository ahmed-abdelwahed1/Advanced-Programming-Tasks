Imports System.Threading

Public Class Form1

    Private Sub btnFadeEffect_Click(sender As Object, e As EventArgs) Handles btnFadeEffect.Click


        For i As Double = Me.Opacity To 0.0 Step -0.05
            Me.Opacity = i
            Application.DoEvents()
            Thread.Sleep(50)
        Next


        Thread.Sleep(500)


        For i As Double = Me.Opacity To 1.0 Step 0.05
            Me.Opacity = i
            Application.DoEvents()
            Thread.Sleep(50)
        Next

        MessageBox.Show("The opacity is 100% agine", "Done")

    End Sub

End Class