Public Class Form1

    Private Sub btnChangeOpacity_Click(sender As Object, e As EventArgs) Handles btnChangeOpacity.Click
        Do While Me.Opacity > 0.2

            Me.Opacity -= 0.1

            Application.DoEvents()

            Dim result As DialogResult = MessageBox.Show(
                "The Opacity now is: " & (Me.Opacity * 100).ToString("0") & "%" & vbCrLf &
                "Is this enough?" & vbCrLf &
                "Press Yes to Stop, and No to continue",
                "Change Opacity",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question)

            If result = DialogResult.Yes Then
                Exit Do
            End If

        Loop

        If Me.Opacity <= 0.2 Then
            MessageBox.Show("The maximum level of transparency has been achieved so that the window does not disappear completely!", "Wainning")
        End If

    End Sub

    Private Sub btnReset_Click(sender As Object, e As EventArgs) Handles btnReset.Click
        Me.Opacity = 1.0
    End Sub

End Class