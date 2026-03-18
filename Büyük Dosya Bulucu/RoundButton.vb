Imports System.Drawing.Drawing2D
Imports System.ComponentModel

Public Class RoundButton
    Inherits Control

    ' Hover Durumları
    Private IsHovered As Boolean = False
    Private IsPressed As Boolean = False

    ' --- ÖZELLİKLER ---
    Private _isCircular As Boolean = False
    Private _borderColor As Color = Color.White
    Private _borderSize As Integer = 0

    ' 1. IsCircular
    <Category("Görünüm"), Description("True: Tam Daire, False: Dikdörtgen")>
    Public Property IsCircular As Boolean
        Get
            Return _isCircular
        End Get
        Set(value As Boolean)
            _isCircular = value
            Me.Invalidate()
        End Set
    End Property

    ' 2. BorderColor
    <Category("Görünüm")>
    Public Property BorderColor As Color
        Get
            Return _borderColor
        End Get
        Set(value As Color)
            _borderColor = value
            Me.Invalidate()
        End Set
    End Property

    ' 3. BorderSize
    <Category("Görünüm")>
    Public Property BorderSize As Integer
        Get
            Return _borderSize
        End Get
        Set(value As Integer)
            _borderSize = value
            Me.Invalidate()
        End Set
    End Property

    ' Tasarımcı Hatalarını Önleyen Sahte Özellikler
    <Browsable(False)> Public Property FlatStyle As FlatStyle = FlatStyle.Flat
    <Browsable(False)> Public Property UseVisualStyleBackColor As Boolean = True
    <Browsable(False)> Public Property FlatAppearance As New DummyAppearance()

    Public Sub New()
        ' --- TIKLAMA SORUNUNU ÇÖZEN AYARLAR ---
        Me.SetStyle(ControlStyles.StandardClick, True) ' Standart Tıklamayı Aç
        Me.SetStyle(ControlStyles.StandardDoubleClick, False)
        Me.SetStyle(ControlStyles.SupportsTransparentBackColor, True)
        Me.SetStyle(ControlStyles.UserPaint, True)
        Me.SetStyle(ControlStyles.AllPaintingInWmPaint, True)
        Me.SetStyle(ControlStyles.ResizeRedraw, True)
        Me.SetStyle(ControlStyles.Selectable, True) ' Odaklanabilir Yap
        Me.DoubleBuffered = True

        Me.Size = New Size(200, 200)
        Me.Cursor = Cursors.Hand
        Me.Text = "TARA"
        Me.Font = New Font("Segoe UI", 12, FontStyle.Bold)
        Me.ForeColor = Color.White

        ' Güvenli Arka Plan
        MyBase.BackColor = Color.Transparent
    End Sub

    ' --- ŞEKİL KESME ---
    Protected Overrides Sub OnResize(e As EventArgs)
        MyBase.OnResize(e)
        If Me.DesignMode Then Return

        Try
            Using path As New GraphicsPath()
                If _isCircular Then
                    path.AddEllipse(0, 0, Me.Width, Me.Height)
                Else
                    Dim rect As New Rectangle(0, 0, Me.Width, Me.Height)
                    AddRoundedRect(path, rect, 10)
                End If
                Me.Region = New Region(path)
            End Using
        Catch
        End Try
    End Sub

    ' --- ÇİZİM MOTORU ---
    Protected Overrides Sub OnPaint(e As PaintEventArgs)
        Dim g As Graphics = e.Graphics
        g.SmoothingMode = SmoothingMode.AntiAlias
        g.PixelOffsetMode = PixelOffsetMode.HighQuality
        g.TextRenderingHint = Drawing.Text.TextRenderingHint.ClearTypeGridFit

        ' 1. RENK BELİRLEME
        Dim clrTop, clrBottom As Color
        Dim txt As String = If(Me.Text, "").ToUpper()

        Select Case txt
            Case "DURDUR"
                clrTop = Color.FromArgb(255, 85, 85) : clrBottom = Color.FromArgb(200, 0, 0)
            Case "SİL"
                clrTop = Color.FromArgb(231, 76, 60) : clrBottom = Color.FromArgb(192, 57, 43)
            Case "GERİ"
                clrTop = Color.FromArgb(189, 195, 199) : clrBottom = Color.FromArgb(149, 165, 166)
            Case Else
                clrTop = Color.FromArgb(52, 152, 219) : clrBottom = Color.FromArgb(41, 128, 185)
        End Select

        If IsPressed Then
            Dim temp As Color = clrTop : clrTop = clrBottom : clrBottom = temp
        ElseIf IsHovered Then
            clrTop = ControlPaint.Light(clrTop, 0.1F)
        End If

        ' 2. ÇİZİM
        Dim rectDraw As New Rectangle(0, 0, Me.Width - 1, Me.Height - 1)
        Using path As New GraphicsPath()
            If _isCircular Then
                path.AddEllipse(rectDraw)
            Else
                AddRoundedRect(path, rectDraw, 6)
            End If

            Using br As New LinearGradientBrush(rectDraw, clrTop, clrBottom, 90)
                g.FillPath(br, path)
            End Using

            ' Parlama
            If _isCircular Then
                Dim rectGloss As New Rectangle(rectDraw.X + 20, rectDraw.Y + 5, rectDraw.Width - 40, rectDraw.Height \ 2)
                Using pathGloss As New GraphicsPath()
                    pathGloss.AddEllipse(rectGloss)
                    Using brGloss As New LinearGradientBrush(rectGloss, Color.FromArgb(80, 255, 255, 255), Color.Transparent, 90)
                        g.FillPath(brGloss, pathGloss)
                    End Using
                End Using
            End If

            If _borderSize > 0 Then
                Using pBorder As New Pen(_borderColor, _borderSize)
                    pBorder.Alignment = PenAlignment.Inset
                    g.DrawPath(pBorder, path)
                End Using
            End If
        End Using

        ' 3. YAZI
        Dim flags As TextFormatFlags = TextFormatFlags.HorizontalCenter Or TextFormatFlags.VerticalCenter
        TextRenderer.DrawText(g, Me.Text, Me.Font, New Rectangle(0, 0, Me.Width, Me.Height), Me.ForeColor, flags)
    End Sub

    Private Sub AddRoundedRect(ByVal path As GraphicsPath, ByVal rect As Rectangle, ByVal radius As Integer)
        Dim d As Integer = radius * 2
        path.AddArc(rect.X, rect.Y, d, d, 180, 90)
        path.AddArc(rect.X + rect.Width - d, rect.Y, d, d, 270, 90)
        path.AddArc(rect.X + rect.Width - d, rect.Y + rect.Height - d, d, d, 0, 90)
        path.AddArc(rect.X, rect.Y + rect.Height - d, d, d, 90, 90)
        path.CloseFigure()
    End Sub

    ' --- EVENTLER ---
    Protected Overrides Sub OnMouseEnter(e As EventArgs)
        MyBase.OnMouseEnter(e) : IsHovered = True : Me.Invalidate()
    End Sub
    Protected Overrides Sub OnMouseLeave(e As EventArgs)
        MyBase.OnMouseLeave(e) : IsHovered = False : Me.Invalidate()
    End Sub

    Protected Overrides Sub OnMouseDown(e As MouseEventArgs)
        MyBase.OnMouseDown(e)
        IsPressed = True
        Me.Invalidate()
    End Sub

    Protected Overrides Sub OnMouseUp(e As MouseEventArgs)
        MyBase.OnMouseUp(e)
        IsPressed = False
        Me.Invalidate()
        ' Not: StandardClick=True olduğu için burada OnClick çağırmaya gerek yok.
        ' Sistem otomatik çağıracaktır.
    End Sub

    <Browsable(False)>
    Public Overrides Property BackColor As Color
        Get
            Return Color.Transparent
        End Get
        Set(value As Color)
            MyBase.BackColor = Color.Transparent
        End Set
    End Property

    Public Class DummyAppearance
        Public Property BorderSize As Integer = 0
    End Class
End Class