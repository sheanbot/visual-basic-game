Public Class Form1

    Dim VSpeed As Single = 2
    Dim HSpeed As Single = 2
    Dim Rows As Integer = 3
    Dim Cols As Integer = 5
    Dim TopRow As Single = 0.1
    Dim RowHeight As Single = 0.05
    Dim Score As Integer = 0
    Dim HighScore As Integer = 0

    'Ball Bounce
    Private Sub Timer1_Tick(sender As System.Object, e As EventArgs) Handles Timer1.Tick

        'When Hit Top Of Screen, The Ball Bounce Back
        If Ball.Top < 0 Then
            VSpeed = -VSpeed
        End If

        'When Hit Left Side Of Screen, The Ball Bounce Back
        If Ball.Left < 0 Then
            HSpeed = -HSpeed
        End If

        'When Hit Right Side Of Screen, The Ball Bounce Back
        If Ball.Right > Me.ClientRectangle.Width Then
            HSpeed = -HSpeed
        End If

        'When Hit Bottom Of Screen, Game Over
        If Ball.Bottom > Me.ClientRectangle.Height Then
            Timer1.Enabled = False
            If Score > HighScore Then
                HighScore = Score
                HighScoreMessage.Text = "High Score: " & HighScore
            End If
            ScoreMessage.Text = "Game Over"
                My.Computer.Audio.Play(My.Resources.Dead, AudioPlayMode.Background)
                MsgBox("Game Over - The Ball Has Reached The Goal")
                PlayAgain()
            End If

            'Level Complete
            If Score = 30 Then
            Timer1.Enabled = False
            If Score > HighScore Then
                HighScore = Score
                HighScoreMessage.Text = "High Score: " & HighScore
            End If
            ScoreMessage.Text = "Completed"
            My.Computer.Audio.Play(My.Resources.Win, AudioPlayMode.Background)
            MsgBox("Congratulations, You have completed!")
            PlayAgain()
        End If

        Dim C As Single = Ball.Left + Ball.Width / 2

        'When Hit At The Paddle, The Ball Bounce Upwards
        If C > Paddle.Left And C < Paddle.Right And VSpeed > 0 And Ball.Bottom > Paddle.Top And Ball.Top < Paddle.Top Then
            VSpeed = -VSpeed

            'Curve The Paddle
            Dim Offset As Single = (Ball.Left + Ball.Width / 2) / (Paddle.Left + Paddle.Width / 2)
            Dim Ratio As Single = Offset / (Paddle.Width / 2)
            HSpeed += 5 * Ratio
        End If

        For Each Cnt As Control In Me.Controls
            If Cnt.Name = "Brick" Then
                CheckBrick(Cnt, Ball)
            End If
        Next

        Ball.Left += HSpeed
        Ball.Top += VSpeed

    End Sub

    'Brick, Score and Difficulty
    Private Sub CheckBrick(Brick As Button, Ball As Button)

        If Brick.Visible Then
            Dim Hit As Boolean = False

            Dim C As Single = Ball.Left + Ball.Width / 2
            'Check Bottom of the Brick
            If VSpeed < 0 And C > Brick.Left And C < Brick.Right And Ball.Top < Brick.Bottom And Ball.Bottom > Brick.Bottom Then
                VSpeed = -VSpeed
                Hit = True
            End If

            'Check Top of the Brick
            If VSpeed > 0 And C > Brick.Left And C < Brick.Right And Ball.Bottom > Brick.Top And Ball.Top < Brick.Top Then
                VSpeed = -VSpeed
                Hit = True
            End If

            C = Ball.Top + Ball.Height / 2

            'Check Left Side of the Brick
            If HSpeed < 0 And C > Brick.Top And C < Brick.Bottom And Ball.Right > Brick.Left And Ball.Left < Brick.Left Then
                HSpeed = -HSpeed
                Hit = True
            End If

            'Check Right Side of the Brick
            If HSpeed < 0 And C > Brick.Top And C < Brick.Bottom And Ball.Left < Brick.Right And Ball.Right > Brick.Right Then
                HSpeed = -HSpeed
                Hit = True
            End If

            'Score Count
            If Hit Then
                Brick.Visible = False
                Score += Brick.Tag
                ScoreMessage.Text = ("Score: " & Score)
                My.Computer.Audio.Play(My.Resources.Hit, AudioPlayMode.Background)
            End If

            'Difficulty The Higher The Score The Faster The Speed
            If Score > 5 Then
                If VSpeed < 0 Then VSpeed = -4
                If VSpeed > 0 Then VSpeed = 4

            Else
                If VSpeed < 0 Then VSpeed = -2
                If VSpeed > 0 Then VSpeed = 2
            End If

            If Score > 10 Then
                If VSpeed < 0 Then VSpeed = -6
                If VSpeed > 0 Then VSpeed = 6

            Else
                If VSpeed < 0 Then VSpeed = -4
                If VSpeed > 0 Then VSpeed = 4
            End If

        End If

    End Sub

    'Load Bricks
    Private Sub MakeBricks()

        'Reset Old Bricks
        For i As Integer = Me.Controls.Count - 1 To 0 Step -1
            If Me.Controls(i).Name = "Brick" Then
                Me.Controls.RemoveAt(i)
            End If
        Next

        For R As Integer = 0 To Rows - 1
            For C As Integer = 0 To Cols - 1
                Dim B As New Button
                Me.Controls.Add(B)
                B.Visible = True
                B.Name = "Brick"
                B.Tag = Rows - R
                B.Width = Me.ClientRectangle.Width / Cols
                B.Height = Me.ClientRectangle.Height * RowHeight
                B.Left = C * B.Width
                B.Top = Me.ClientRectangle.Height * (TopRow + R * RowHeight)
                If (R + C) Mod 2 = 0 Then
                    B.BackColor = Color.Cyan
                Else
                    B.BackColor = Color.Violet
                End If
            Next
        Next

        With Ball
            .Left = Me.ClientRectangle.Width / 2
            .Top = Me.ClientRectangle.Height * 0.9
            VSpeed = -3
            HSpeed = 1
        End With

        Timer1.Enabled = True

    End Sub

    'Game Load
    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles Me.Load
        My.Computer.Audio.Play(My.Resources.Intro, AudioPlayMode.Background)
        MakeBricks()
    End Sub

    'Mouse Cursor
    Private Sub Form1_MouseMove(sender As Object, e As MouseEventArgs) Handles Me.MouseMove
        Paddle.Width = 0.3 * Me.ClientRectangle.Width
        Paddle.Height = 0.05 * Me.ClientRectangle.Height
        Paddle.Top = 0.95 * Me.ClientRectangle.Height
        Paddle.Left = e.X - (0.15 * Me.ClientRectangle.Width)
    End Sub

    'Restart Menu
    Private Sub PlayAgain()
        Dim Result = MsgBox("Play Again?", MsgBoxStyle.YesNo)

        If Result = MsgBoxResult.Yes Then
            MakeBricks()
            Score = 0
        Else
            Me.Close()
        End If
    End Sub

End Class
