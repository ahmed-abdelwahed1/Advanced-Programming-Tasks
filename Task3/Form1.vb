Public Class Form1

    Private lblNews2 As New Label
    Private gap As Integer = 100

    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        lblNews.Text = "BREAKING NEWS: Global stock markets hit record highs today | WEATHER UPDATE: Sunny skies expected this weekend | TECH: AI is changing the world | SPORTS: Local team wins championship."
        lblNews.AutoSize = True
        lblNews.Font = New Font("Arial", 14, FontStyle.Bold)

        lblNews2.Text = lblNews.Text
        lblNews2.AutoSize = True
        lblNews2.Font = lblNews.Font
        lblNews2.ForeColor = lblNews.ForeColor
        lblNews2.BackColor = lblNews.BackColor
        lblNews2.Top = lblNews.Top

        Me.Controls.Add(lblNews2)


        lblNews.Left = Me.ClientSize.Width
        lblNews2.Left = lblNews.Left + lblNews.Width + gap

        tmrMove.Interval = 30
        tmrMove.Enabled = True
    End Sub

    Private Sub tmrMove_Tick(sender As Object, e As EventArgs) Handles tmrMove.Tick
        lblNews.Left -= 5
        lblNews2.Left -= 5


        If lblNews.Right < 0 Then
            lblNews.Left = lblNews2.Right + gap
        End If

        If lblNews2.Right < 0 Then
            lblNews2.Left = lblNews.Right + gap
        End If

        If lblNews.Right < Me.ClientSize.Width AndAlso lblNews2.Left > lblNews.Right + gap Then
            lblNews2.Left = lblNews.Right + gap
        End If

    End Sub

End Class