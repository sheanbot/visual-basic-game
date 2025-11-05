<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Form1
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Me.components = New System.ComponentModel.Container()
        Me.Timer1 = New System.Windows.Forms.Timer(Me.components)
        Me.Paddle = New System.Windows.Forms.Button()
        Me.ScoreMessage = New System.Windows.Forms.Label()
        Me.Ball = New System.Windows.Forms.Button()
        Me.HighScoreMessage = New System.Windows.Forms.Label()
        Me.SuspendLayout()
        '
        'Timer1
        '
        Me.Timer1.Enabled = True
        Me.Timer1.Interval = 10
        '
        'Paddle
        '
        Me.Paddle.Location = New System.Drawing.Point(-60, 708)
        Me.Paddle.Margin = New System.Windows.Forms.Padding(4)
        Me.Paddle.Name = "Paddle"
        Me.Paddle.Size = New System.Drawing.Size(1140, 31)
        Me.Paddle.TabIndex = 1
        Me.Paddle.UseVisualStyleBackColor = True
        '
        'ScoreMessage
        '
        Me.ScoreMessage.Dock = System.Windows.Forms.DockStyle.Top
        Me.ScoreMessage.Font = New System.Drawing.Font("Arial", 20.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.ScoreMessage.ForeColor = System.Drawing.SystemColors.Control
        Me.ScoreMessage.Location = New System.Drawing.Point(0, 0)
        Me.ScoreMessage.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.ScoreMessage.Name = "ScoreMessage"
        Me.ScoreMessage.Size = New System.Drawing.Size(1013, 47)
        Me.ScoreMessage.TabIndex = 2
        Me.ScoreMessage.Text = "Score: 0"
        Me.ScoreMessage.TextAlign = System.Drawing.ContentAlignment.TopCenter
        '
        'Ball
        '
        Me.Ball.BackColor = System.Drawing.Color.Gold
        Me.Ball.Location = New System.Drawing.Point(488, 478)
        Me.Ball.Margin = New System.Windows.Forms.Padding(4)
        Me.Ball.Name = "Ball"
        Me.Ball.Size = New System.Drawing.Size(32, 30)
        Me.Ball.TabIndex = 0
        Me.Ball.UseVisualStyleBackColor = False
        '
        'HighScoreMessage
        '
        Me.HighScoreMessage.AutoSize = True
        Me.HighScoreMessage.Font = New System.Drawing.Font("Arial", 19.8!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.HighScoreMessage.ForeColor = System.Drawing.Color.White
        Me.HighScoreMessage.Location = New System.Drawing.Point(0, 1)
        Me.HighScoreMessage.Name = "HighScoreMessage"
        Me.HighScoreMessage.Size = New System.Drawing.Size(208, 40)
        Me.HighScoreMessage.TabIndex = 3
        Me.HighScoreMessage.Text = "High Score:"
        '
        'Form1
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.SystemColors.ActiveCaptionText
        Me.BackgroundImage = Global.game.My.Resources.Resources.Background1
        Me.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.ClientSize = New System.Drawing.Size(1013, 737)
        Me.Controls.Add(Me.HighScoreMessage)
        Me.Controls.Add(Me.ScoreMessage)
        Me.Controls.Add(Me.Paddle)
        Me.Controls.Add(Me.Ball)
        Me.DoubleBuffered = True
        Me.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Margin = New System.Windows.Forms.Padding(4)
        Me.Name = "Form1"
        Me.Text = "BreakOut"
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents Ball As Button
    Friend WithEvents Timer1 As Timer
    Friend WithEvents Paddle As Button
    Friend WithEvents ScoreMessage As Label
    Friend WithEvents ToolStripMenuItem1 As ToolStripMenuItem
    Friend WithEvents HighScoreMessage As Label
End Class
