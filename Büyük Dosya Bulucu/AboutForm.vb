Imports System.Drawing.Drawing2D
Imports System.ComponentModel

Public Class AboutForm
    Inherits Form

    Private btnClose As RoundButton

    Public Sub New()
        ' --- FORM AYARLARI ---
        Me.FormBorderStyle = FormBorderStyle.None ' Kenarlıksız
        Me.Size = New Size(400, 450)
        Me.StartPosition = FormStartPosition.CenterParent
        Me.BackColor = Color.White
        Me.DoubleBuffered = True

        ' Yuvarlak Köşeler
        Me.Region = Region.FromHrgn(CreateRoundRectRgn(0, 0, Width, Height, 20, 20))

        InitializeUI()
    End Sub

    Private Sub InitializeUI()
        ' 1. LOGO ALANI (Basit bir daire çizimi yerine harf)
        Dim lblIcon As New Label With {
            .AutoSize = False,
            .Size = New Size(80, 80),
            .Location = New Point((Me.Width - 80) \ 2, 40),
            .BackColor = Color.FromArgb(0, 198, 255), ' Tema Mavisi
            .ForeColor = Color.White,
            .Text = "🚀", ' Büyük Dosya Bulucu'nun B'si
            .Font = New Font("Segoe UI", 36, FontStyle.Bold),
            .TextAlign = ContentAlignment.MiddleCenter
        }
        ' İkonu Yuvarlak Yap
        Dim path As New GraphicsPath()
        path.AddEllipse(0, 0, 80, 80)
        lblIcon.Region = New Region(path)

        ' 2. UYGULAMA ADI
        Dim lblTitle As New Label With {
            .AutoSize = False,
            .Size = New Size(Me.Width, 40),
            .Location = New Point(0, 130),
            .Text = "Büyük Dosya Bulucu",
            .Font = New Font("Segoe UI", 16, FontStyle.Bold),
            .ForeColor = Color.FromArgb(60, 60, 60),
            .TextAlign = ContentAlignment.MiddleCenter
        }

        ' 3. VERSİYON
        Dim lblVersion As New Label With {
            .AutoSize = False,
            .Size = New Size(Me.Width, 30),
            .Location = New Point(0, 165),
            .Text = "Versiyon 1.0.0 Pro",
            .Font = New Font("Segoe UI", 10, FontStyle.Regular),
            .ForeColor = Color.Gray,
            .TextAlign = ContentAlignment.MiddleCenter
        }

        ' 4. AÇIKLAMA METNİ
        Dim lblDesc As New Label With {
            .AutoSize = False,
            .Size = New Size(300, 80),
            .Location = New Point(50, 210),
            .Text = "Bu yazılım, bilgisayarınızdaki gereksiz yer kaplayan büyük dosyaları tespit edip temizlemenize yardımcı olmak için tasarlanmıştır." & vbCrLf & vbCrLf & "Hızlı, Güvenli ve Modern.",
            .Font = New Font("Segoe UI", 9, FontStyle.Regular),
            .ForeColor = Color.DimGray,
            .TextAlign = ContentAlignment.TopCenter
        }

        ' 5. GELİŞTİRİCİ BİLGİSİ (COPYRIGHT)
        Dim lblCopyright As New Label With {
            .AutoSize = False,
            .Size = New Size(Me.Width, 30),
            .Location = New Point(0, 300),
            .Text = "© 2026 ALTAY Software" & vbCrLf & "Mail:sedat.altay@hotmail.com",
            .Font = New Font("Segoe UI", 9, FontStyle.Bold),
            .ForeColor = Color.FromArgb(0, 120, 215),
            .TextAlign = ContentAlignment.MiddleCenter
        }

        ' 6. KAPAT BUTONU (Bizim RoundButton)
        btnClose = New RoundButton With {
            .Text = "TAMAM",
            .Size = New Size(140, 45),
            .Location = New Point((Me.Width - 140) \ 2, 360),
            .IsCircular = False, ' Dikdörtgen olsun
            .BackColor = Color.Transparent,
            .Font = New Font("Segoe UI", 10, FontStyle.Bold)
        }
        AddHandler btnClose.Click, Sub() Me.Close()

        ' Kontrolleri Ekle
        Me.Controls.Add(lblIcon)
        Me.Controls.Add(lblTitle)
        Me.Controls.Add(lblVersion)
        Me.Controls.Add(lblDesc)
        Me.Controls.Add(lblCopyright)
        Me.Controls.Add(btnClose)
    End Sub

    ' --- ÇİZİM VE GÖLGE EFEKTLERİ ---
    Protected Overrides Sub OnPaint(e As PaintEventArgs)
        MyBase.OnPaint(e)
        Dim g As Graphics = e.Graphics
        g.SmoothingMode = SmoothingMode.AntiAlias

        ' İnce bir çerçeve çiz
        Using p As New Pen(Color.LightGray, 1)
            Dim rect As New Rectangle(0, 0, Width - 1, Height - 1)
            g.DrawPath(p, GetRoundPath(rect, 20))
        End Using
    End Sub

    ' Yuvarlak Köşe Yardımcısı (Windows API)
    <Runtime.InteropServices.DllImport("Gdi32.dll", EntryPoint:="CreateRoundRectRgn")>
    Private Shared Function CreateRoundRectRgn(nLeftRect As Integer, nTopRect As Integer, nRightRect As Integer, nBottomRect As Integer, nWidthEllipse As Integer, nHeightEllipse As Integer) As IntPtr
    End Function

    Private Function GetRoundPath(rect As Rectangle, radius As Integer) As GraphicsPath
        Dim path As New GraphicsPath()
        Dim d As Integer = radius * 2
        path.AddArc(rect.X, rect.Y, d, d, 180, 90)
        path.AddArc(rect.X + rect.Width - d, rect.Y, d, d, 270, 90)
        path.AddArc(rect.X + rect.Width - d, rect.Y + rect.Height - d, d, d, 0, 90)
        path.AddArc(rect.X, rect.Y + rect.Height - d, d, d, 90, 90)
        path.CloseFigure()
        Return path
    End Function
End Class