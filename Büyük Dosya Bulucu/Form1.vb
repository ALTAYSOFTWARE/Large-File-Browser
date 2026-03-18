Imports System.IO
Imports System.Threading
Imports System.Threading.Tasks
Imports System.Windows.Forms.DataVisualization.Charting
Imports System.Drawing.Drawing2D

Public Class Form1

    ' --- DEĞİŞKENLER ---
    Private cts As CancellationTokenSource
    Private foundFiles As New List(Of FileInfo)
    Private Const MIN_SIZE_MB As Long = 50 ' 50 MB üzeri dosyaları yakalayalım (Daha hassas olsun)

    ' İlerleme Takibi
    Private totalBytesToScan As Long = 0
    Private currentBytesScanned As Long = 0
    Private lastUpdate As DateTime = DateTime.Now

    ' --- RENK PALETİ (GELİŞMİŞ) ---
    Private clrVideo As Color = Color.FromArgb(255, 87, 87)    ' Kırmızı
    Private clrComp As Color = Color.FromArgb(155, 89, 182)    ' Mor
    Private clrDocs As Color = Color.FromArgb(46, 204, 113)    ' Yeşil
    Private clrApps As Color = Color.FromArgb(52, 152, 219)    ' Mavi (Uygulamalar - YENİ)
    Private clrImg As Color = Color.FromArgb(230, 126, 34)     ' Turuncu (Resimler - YENİ)
    Private clrOther As Color = Color.FromArgb(149, 165, 166)  ' Gri (Diğerleri)
    Private clrSelBg As Color = Color.FromArgb(235, 245, 255)  ' Seçim Rengi

    ' --- GELİŞMİŞ UZANTI LİSTELERİ ---
    ' Listeleri Hashset yaparak aramayı hızlandırıyoruz
    Private extVideo As New HashSet(Of String)({".mp4", ".mkv", ".avi", ".mov", ".wmv", ".flv", ".mpeg", ".3gp", ".webm", ".m4v"}, StringComparer.OrdinalIgnoreCase)
    Private extComp As New HashSet(Of String)({".zip", ".rar", ".7z", ".iso", ".tar", ".gz", ".cab", ".dmg"}, StringComparer.OrdinalIgnoreCase)
    Private extDocs As New HashSet(Of String)({".pdf", ".doc", ".docx", ".xls", ".xlsx", ".ppt", ".pptx", ".txt", ".odt", ".rtf", ".csv"}, StringComparer.OrdinalIgnoreCase)
    Private extApps As New HashSet(Of String)({".exe", ".msi", ".bat", ".cmd", ".jar", ".bin", ".apk"}, StringComparer.OrdinalIgnoreCase)
    Private extImg As New HashSet(Of String)({".jpg", ".jpeg", ".png", ".bmp", ".tiff", ".raw", ".psd", ".ai", ".webp"}, StringComparer.OrdinalIgnoreCase)

    ' --- FORM YÜKLENİRKEN ---
    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ' 1. Tasarım Ayarlarını Yükle
        SetupListViewDesign()
        CreateDriveCards()
        SetupChartDesign()

        ' 2. Titremeyi Önle
        Me.SetStyle(ControlStyles.OptimizedDoubleBuffer Or ControlStyles.AllPaintingInWmPaint Or ControlStyles.UserPaint, True)


        ' 3. Arka Plan Çizimlerini Bağla
        AddHandler pnlHome.Paint, AddressOf DrawModernBackground
        AddHandler pnlScanning.Paint, AddressOf DrawModernBackground
        AddHandler pnlResults.Paint, AddressOf DrawModernBackground

        ' 4. Yeniden Boyutlandırma Ayarları
        AddHandler pnlHome.Resize, Sub() pnlHome.Invalidate()
        AddHandler pnlScanning.Resize, Sub() pnlScanning.Invalidate()
        AddHandler pnlResults.Resize, Sub() pnlResults.Invalidate()

        ' 5. AYARLAR BUTONU (Bunu kodla oluşturuyoruz, sorun yok)
        Dim btnSettings As New Button With {
            .Text = "🎯 Ayarlar",
            .Font = New Font("Segoe UI", 10),
            .Size = New Size(100, 30),
            .Location = New Point(pnlHome.Width - 130, 20),
            .Anchor = AnchorStyles.Top Or AnchorStyles.Right,
            .BackColor = Color.Transparent,
            .FlatStyle = FlatStyle.Flat,
            .Cursor = Cursors.Hand,
            .ForeColor = Color.Black
                 }
        btnSettings.FlatAppearance.BorderSize = 0

        ' Ayarlar Tıklama Olayı
        AddHandler btnSettings.Click, Sub()
                                          Dim frm As New SettingsForm()
                                          frm.ShowDialog()
                                      End Sub
        pnlHome.Controls.Add(btnSettings)
        btnSettings.BringToFront()

        Dim btnAbout As New Button With {
            .Text = "ℹ Hakkında",
            .Font = New Font("Segoe UI", 10),
            .Size = New Size(100, 30),
            .Location = New Point(pnlHome.Width - 240, 20), ' Ayarlar'ın soluna koyuyoruz
            .Anchor = AnchorStyles.Top Or AnchorStyles.Right,
            .BackColor = Color.Transparent,
            .FlatStyle = FlatStyle.Flat,
            .Cursor = Cursors.Hand
        }
        btnAbout.FlatAppearance.BorderSize = 0

        ' Tıklama Olayı
        AddHandler btnAbout.Click, Sub()
                                       ' Arka planı biraz karartmak için efekt (Opsiyonel ama şık durur)
                                       Me.Opacity = 0.9
                                       Dim frm As New AboutForm()
                                       frm.ShowDialog()
                                       Me.Opacity = 1.0 ' Form kapanınca düzelir
                                   End Sub

        pnlHome.Controls.Add(btnAbout)
        btnAbout.BringToFront()
        ' 6. Başlangıç Görünümü
        pnlHome.Visible = True
        pnlScanning.Visible = False
        pnlResults.Visible = False
    End Sub
    Private Sub DrawModernBackground(sender As Object, e As PaintEventArgs)
        Dim g As Graphics = e.Graphics
        Dim pnl As Panel = DirectCast(sender, Panel)

        ' En yüksek kalite ayarları (Pikselleşmeyi önler)
        g.SmoothingMode = SmoothingMode.HighQuality
        g.PixelOffsetMode = PixelOffsetMode.HighQuality
        g.InterpolationMode = InterpolationMode.HighQualityBicubic

        ' 1. ZEMİN (Ultra Temiz)
        ' Gözü yormayan, kağıt beyazı ile çok açık buz mavisi arasında bir geçiş
        Dim rectFull As New Rectangle(0, 0, pnl.Width, pnl.Height)
        Using brBase As New LinearGradientBrush(rectFull, Color.White, Color.FromArgb(245, 248, 255), 90)
            g.FillRectangle(brBase, rectFull)
        End Using


        ' --- Dalga 1 (Arka Plan): Geniş ve Morumsu Silik Dalga ---
        Dim pathBack As New GraphicsPath()
        Dim h1 As Integer = 220 ' Dalga yüksekliği
        pathBack.StartFigure()
        pathBack.AddLine(0, 0, 0, h1)
        ' CSng kullanımı Double->Single hatasını önler
        pathBack.AddBezier(0, h1,
                           CSng(pnl.Width * 0.35), h1 + 50,
                           CSng(pnl.Width * 0.65), h1 - 80,
                           CSng(pnl.Width), h1 - 20)
        pathBack.AddLine(CSng(pnl.Width), h1 - 20, CSng(pnl.Width), 0)
        pathBack.CloseFigure()

        ' Renk: Çok şeffaf (%15) koyu mavi/mor
        Using brBack As New SolidBrush(Color.FromArgb(40, 100, 149, 237))
            g.FillPath(brBack, pathBack)
        End Using

        ' --- Dalga 2 (Ön Plan): Ana Mavi Dalga ---
        Dim pathFront As New GraphicsPath()
        Dim h2 As Integer = 190
        pathFront.StartFigure()
        pathFront.AddLine(0, 0, 0, h2)
        pathFront.AddBezier(0, h2,
                            CSng(pnl.Width * 0.25), h2 - 60,
                            CSng(pnl.Width * 0.75), h2 + 80,
                            CSng(pnl.Width), h2)
        pathFront.AddLine(CSng(pnl.Width), h2, CSng(pnl.Width), 0)
        pathFront.CloseFigure()

        ' Renk: Yukarıdan aşağıya silinen canlı mavi (%30 -> %0)
        Dim rectWave As New Rectangle(0, 0, pnl.Width, h2 + 100)
        Using brFront As New LinearGradientBrush(rectWave,
                                                 Color.FromArgb(80, 52, 152, 219),
                                                 Color.FromArgb(0, 255, 255, 255), 90)
            g.FillPath(brFront, pathFront)
        End Using

        ' 3. AMBİYANS IŞIKLARI (Bokeh Efekti)

        ' Sağ Alt Köşe: Ferahlık veren silik yeşil/turkuaz ışık
        Using brGlow1 As New SolidBrush(Color.FromArgb(15, 46, 204, 113))
            g.FillEllipse(brGlow1, pnl.Width - 300, pnl.Height - 300, 500, 500)
        End Using

        ' Sol Alt Köşe: Sıcaklık veren silik turuncu/kırmızı ışık
        Using brGlow2 As New SolidBrush(Color.FromArgb(10, 255, 100, 50))
            g.FillEllipse(brGlow2, -100, pnl.Height - 200, 300, 300)
        End Using
    End Sub

    Private Sub CreateDriveCards()
        flpDrives.Controls.Clear()
        ' Arka planı hafif gri yapalım ki beyaz kartlar öne çıksın
        'flpDrives.BackColor = Color.FromArgb(240, 243, 248)
        flpDrives.Padding = New Padding(10)

        For Each drive As DriveInfo In DriveInfo.GetDrives()
            If drive.IsReady Then
                ' Panel Ayarları
                Dim pnlCard As New Panel With {
                    .Size = New Size(220, 110),
                    .BackColor = Color.Transparent, ' Gölge için transparan yapıyoruz
                    .Margin = New Padding(15, 10, 15, 15),
                    .Cursor = Cursors.Hand,
                    .Tag = drive.RootDirectory.FullName
                }

                ' Gizli Checkbox
                Dim chk As New CheckBox With {.Visible = False, .Tag = drive.RootDirectory.FullName}
                If drive.Name.Contains("C") Then chk.Checked = True
                pnlCard.Controls.Add(chk)

                ' --- GÖRSEL ÇİZİM MOTORU ---
                AddHandler pnlCard.Paint, Sub(sender, e)
                                              Dim g As Graphics = e.Graphics
                                              g.SmoothingMode = SmoothingMode.AntiAlias
                                              g.TextRenderingHint = Drawing.Text.TextRenderingHint.ClearTypeGridFit

                                              ' Renkler
                                              Dim clrBlue As Color = Color.FromArgb(52, 152, 219)
                                              Dim clrRed As Color = Color.FromArgb(231, 76, 60)
                                              Dim isSelected As Boolean = chk.Checked

                                              ' Doluluk oranı ve Rengi
                                              Dim usedPercent As Double = 1.0 - (drive.TotalFreeSpace / drive.TotalSize)
                                              Dim progressColor As Color = If(usedPercent > 0.9, clrRed, clrBlue)

                                              ' 1. GÖLGE EFEKTİ (Shadow)
                                              ' Kartın altına yumuşak gri bir gölge çiziyoruz
                                              Dim rectCard As New Rectangle(2, 2, pnlCard.Width - 6, pnlCard.Height - 6)
                                              Dim shadowRect As Rectangle = rectCard
                                              shadowRect.Offset(3, 3) ' Gölgeyi sağ alta kaydır

                                              Using pathShadow As New GraphicsPath()
                                                  pathShadow.AddRoundedRectangle(shadowRect, 10)
                                                  Using bShadow As New PathGradientBrush(pathShadow)
                                                      bShadow.CenterColor = Color.FromArgb(40, 0, 0, 0) ' Koyu merkez
                                                      bShadow.SurroundColors = {Color.Transparent} ' Kenarlar şeffaf
                                                      g.FillPath(bShadow, pathShadow)
                                                  End Using
                                              End Using

                                              ' 2. KARTIN KENDİSİ (Beyaz Kutu)
                                              Using pathCard As New GraphicsPath()
                                                  pathCard.AddRoundedRectangle(rectCard, 10) ' Köşeleri yuvarlat
                                                  Using bBg As New SolidBrush(Color.Bisque)
                                                      g.FillPath(bBg, pathCard)
                                                  End Using

                                                  ' 3. SEÇİM ÇERÇEVESİ
                                                  If isSelected Then
                                                      Using pBorder As New Pen(clrBlue, 2)
                                                          g.DrawPath(pBorder, pathCard)
                                                      End Using
                                                  End If
                                              End Using

                                              ' 4. PROGRESS RING (Halka Grafik)
                                              Dim circleRect As New Rectangle(20, 25, 60, 60)

                                              ' Arka Halka (Çok açık gri)
                                              Using pTrack As New Pen(Color.FromArgb(240, 240, 240), 5)
                                                  g.DrawEllipse(pTrack, circleRect)
                                              End Using

                                              ' Dolu Halka (Renkli)
                                              Dim sweepAngle As Integer = CInt(usedPercent * 360)
                                              Using pProg As New Pen(progressColor, 5)
                                                  pProg.StartCap = LineCap.Round
                                                  pProg.EndCap = LineCap.Round
                                                  g.DrawArc(pProg, circleRect, -90, sweepAngle)
                                              End Using

                                              ' Ortadaki Harf (C)
                                              Dim strLetter As String = drive.Name.Substring(0, 1)
                                              Using fLetter As New Font("Segoe UI", 18, FontStyle.Bold)
                                                  Dim sizeLetter As SizeF = g.MeasureString(strLetter, fLetter)
                                                  Dim posLetter As New PointF(
                                                      circleRect.X + (circleRect.Width - sizeLetter.Width) / 2,
                                                      circleRect.Y + (circleRect.Height - sizeLetter.Height) / 2 + 2)
                                                  g.DrawString(strLetter, fLetter, Brushes.DimGray, posLetter)
                                              End Using

                                              ' 5. YAZILAR (Sağ Taraf)
                                              Dim textLeft As Integer = 100
                                              Dim driveLabel As String = If(String.IsNullOrEmpty(drive.VolumeLabel), "Yerel Disk", drive.VolumeLabel)

                                              ' Sürücü Adı
                                              Using fName As New Font("Segoe UI Semibold", 10)
                                                  g.DrawString(driveLabel, fName, Brushes.Black, textLeft, 30)
                                              End Using

                                              ' Boyutlar
                                              Dim freeGB As Double = drive.TotalFreeSpace / 1024 / 1024 / 1024
                                              Dim totalGB As Double = drive.TotalSize / 1024 / 1024 / 1024

                                              Using fFree As New Font("Segoe UI", 12, FontStyle.Bold)
                                                  g.DrawString($"{freeGB:F1} GB", fFree, New SolidBrush(progressColor), textLeft, 50)
                                              End Using

                                              Using fTotal As New Font("Segoe UI", 8)
                                                  g.DrawString($"Toplam: {totalGB:F0} GB", fTotal, Brushes.Gray, textLeft, 72)
                                              End Using

                                              ' 6. "SEÇİLDİ" İKONU (Sağ Üst Köşe - Şerit Şeklinde)
                                              If isSelected Then
                                                  Dim ribbonPath As New GraphicsPath()
                                                  ' Sağ üst köşeye üçgen çiz
                                                  ribbonPath.AddLine(rectCard.Right - 30, rectCard.Top, rectCard.Right, rectCard.Top)
                                                  ribbonPath.AddLine(rectCard.Right, rectCard.Top + 30, rectCard.Right - 30, rectCard.Top)

                                                  Using bRibbon As New SolidBrush(clrBlue)
                                                      g.FillPath(bRibbon, ribbonPath)
                                                  End Using

                                                  ' İçine Tik At
                                                  Using fTick As New Font("Segoe UI Symbol", 8)
                                                      g.DrawString("✓", fTick, Brushes.White, rectCard.Right - 15, rectCard.Top + 2)
                                                  End Using
                                              End If

                                          End Sub

                ' Hover Animasyonu (Basitçe rengi tazele)
                AddHandler pnlCard.MouseEnter, Sub() pnlCard.Invalidate()

                ' Tıklama
                AddHandler pnlCard.Click, Sub()
                                              chk.Checked = Not chk.Checked
                                              pnlCard.Invalidate()
                                          End Sub

                flpDrives.Controls.Add(pnlCard)
            End If
        Next
    End Sub

    ' ---------------------------------------------------------
    ' BÖLÜM 2: GELİŞMİŞ TARAMA MOTORU
    ' ---------------------------------------------------------

    ' --- OPTİMİZE EDİLMİŞ TARAMA MOTORU (CPU DOSTU) ---
    Private Sub ScanProcess(paths As List(Of String), token As CancellationToken)
        For Each path In paths
            If token.IsCancellationRequested Then Exit For
            RecursiveScan(path, token)
        Next
    End Sub

    ' --- ANA TARAMA MOTORU ---
    Private Sub RecursiveScan(dirPath As String, token As CancellationToken)
        If token.IsCancellationRequested Then Return

        ' --- 1. GÜVENLİ MOD KONTROLÜ ---
        ' Kullanıcı "Güvenli Mod"u AÇIK bıraktıysa VE klasör yasaklı listedeyse girme.
        If My.Settings.SafeMode AndAlso My.Settings.ExcludedFolders IsNot Nothing Then
            For Each excPath In My.Settings.ExcludedFolders
                ' OrdinalIgnoreCase: Büyük/küçük harf duyarsız kıyaslama (c:\windows = C:\Windows)
                If dirPath.StartsWith(excPath, StringComparison.OrdinalIgnoreCase) Then Return
            Next
        End If

        Try
            Dim dirInfo As New DirectoryInfo(dirPath)

            ' Dosyaları Listele (EnumerateFiles RAM dostudur)
            Dim files = dirInfo.EnumerateFiles()
            Dim counter As Integer = 0

            For Each file As FileInfo In files
                If token.IsCancellationRequested Then Return

                ' İstatistik topla
                Interlocked.Add(currentBytesScanned, file.Length)
                counter += 1

                ' --- 2. CPU NEFES ALMA ---
                ' 50 dosyada bir 1ms bekle (Arayüz donmasını engeller)
                If counter Mod 50 = 0 Then Thread.Sleep(1)

                ' --- 3. UI GÜNCELLEME ---
                ' Ekranı çok sık güncelleyip yorma (150ms kuralı)
                If (DateTime.Now - lastUpdate).TotalMilliseconds > 150 Then
                    Dim percent As Double = 0
                    If totalBytesToScan > 0 Then percent = (currentBytesScanned / totalBytesToScan) * 100
                    If percent > 100 Then percent = 99 ' %100 dolmasın (bitince olacak)

                    ' UI thread'ine güvenli erişim
                    Me.Invoke(Sub()
                                  lblCurrentFile.Text = ShortenPath(file.FullName)
                                  lblScanPercent.Text = $"%{Math.Floor(percent)}"
                                  If pbScanAnimation IsNot Nothing Then
                                      pbScanAnimation.Value = CInt(Math.Min(percent, 100))
                                  End If
                              End Sub)
                    lastUpdate = DateTime.Now
                End If

                ' --- 4. BOYUT FİLTRESİ ---
                ' Dosya boyutu ayarlanan MB sınırından büyükse listeye al
                If file.Length > (My.Settings.MinSizeMB * 1024 * 1024) Then
                    foundFiles.Add(file)
                End If
            Next

            ' --- 5. ALT KLASÖRLER (Recursion) ---
            ' Alt klasörlere dal
            For Each subDir In dirInfo.EnumerateDirectories()
                RecursiveScan(subDir.FullName, token)
            Next

        Catch ex As UnauthorizedAccessException
            ' Sistem klasörlerine erişim reddedilirse patlama, devam et.
        Catch ex As Exception
            ' Diğer hataları yut (Dosya silinmiş olabilir vs.)
        End Try
    End Sub



    ' ---------------------------------------------------------
    ' BÖLÜM 3: SONUÇ EKRANI (DÜZELTİLMİŞ MANTIK)
    ' ---------------------------------------------------------
    Private Sub ShowResults()
        pnlScanning.Visible = False
        pnlResults.Visible = True

        ' Dosyaları Kategorilere Ayır (LINQ ile)
        ' Not: Her dosya sadece BİR kategoriye girmeli. Öncelik sırası önemli.

        Dim sizeVideo As Long = 0
        Dim sizeComp As Long = 0
        Dim sizeDocs As Long = 0
        Dim sizeApps As Long = 0
        Dim sizeImg As Long = 0
        Dim sizeOther As Long = 0
        Dim sizeAll As Long = 0

        For Each f In foundFiles
            sizeAll += f.Length
            Dim ext As String = f.Extension

            If extVideo.Contains(ext) Then
                sizeVideo += f.Length
            ElseIf extComp.Contains(ext) Then
                sizeComp += f.Length
            ElseIf extApps.Contains(ext) Then
                sizeApps += f.Length
            ElseIf extDocs.Contains(ext) Then
                sizeDocs += f.Length
            ElseIf extImg.Contains(ext) Then
                sizeImg += f.Length
            Else
                sizeOther += f.Length
            End If
        Next

        ' Sol Menüyü Oluştur
        pnlCategories.Controls.Clear()

        AddCategoryRow("Tüm Dosyalar", FormatSize(sizeAll), Color.Transparent, True)
        AddCategoryRow("Videolar", FormatSize(sizeVideo), clrVideo, False)
        AddCategoryRow("Sıkıştırılmış", FormatSize(sizeComp), clrComp, False)
        AddCategoryRow("Uygulamalar", FormatSize(sizeApps), clrApps, False) ' Yeni Kategori
        AddCategoryRow("Belgeler", FormatSize(sizeDocs), clrDocs, False)
        AddCategoryRow("Resimler", FormatSize(sizeImg), clrImg, False) ' Yeni Kategori
        AddCategoryRow("Diğerleri", FormatSize(sizeOther), clrOther, False)

        UpdateChart(sizeVideo, sizeComp, sizeApps, sizeDocs, sizeImg, sizeOther)
        FilterResults("All")
    End Sub

    ' Menü Satırı Oluşturucu
    Private Sub AddCategoryRow(name As String, size As String, dotColor As Color, isHeader As Boolean)
        Dim pnlRow As New Panel With {.Dock = DockStyle.Top, .Height = 40, .Cursor = Cursors.Hand}
        pnlRow.Padding = New Padding(10, 0, 10, 0)

        Dim clickAction As EventHandler = Sub(sender, e)
                                              ResetRowStyles()
                                              If Not isHeader Then pnlRow.BackColor = clrSelBg
                                              FilterResults(GetFilterKey(name))
                                          End Sub
        AddHandler pnlRow.Click, clickAction

        Dim lblSize As New Label With {.Text = size, .Dock = DockStyle.Right, .AutoSize = True, .TextAlign = ContentAlignment.MiddleRight, .Font = New Font("Segoe UI", 9), .ForeColor = Color.Gray, .Padding = New Padding(0, 10, 0, 0)}
        Dim lblName As New Label With {.Text = name, .Dock = DockStyle.Fill, .TextAlign = ContentAlignment.MiddleLeft, .Font = New Font("Segoe UI", 10, If(isHeader, FontStyle.Bold, FontStyle.Regular)), .ForeColor = If(isHeader, Color.Black, Color.FromArgb(64, 64, 64))}

        AddHandler lblName.Click, clickAction
        AddHandler lblSize.Click, clickAction

        If Not isHeader Then
            Dim pbDot As New PictureBox With {.Size = New Size(14, 14), .Location = New Point(10, 14), .BackColor = Color.Transparent}
            AddHandler pbDot.Paint, Sub(s, e)
                                        e.Graphics.SmoothingMode = SmoothingMode.AntiAlias
                                        Using b As New SolidBrush(dotColor)
                                            e.Graphics.FillEllipse(b, 1, 1, 10, 10)
                                        End Using
                                    End Sub
            AddHandler pbDot.Click, clickAction
            pnlRow.Controls.Add(pbDot)
            lblName.Padding = New Padding(20, 0, 0, 0)
        Else
            pnlRow.BackColor = Color.WhiteSmoke
        End If

        pnlRow.Controls.Add(lblName)
        pnlRow.Controls.Add(lblSize)
        pnlCategories.Controls.Add(pnlRow)
        pnlCategories.Controls.SetChildIndex(pnlRow, 0)
    End Sub

    Private Sub ResetRowStyles()
        For Each ctrl As Control In pnlCategories.Controls
            If TypeOf ctrl Is Panel AndAlso ctrl.BackColor = clrSelBg Then
                ctrl.BackColor = Color.Transparent
            End If
        Next
    End Sub

    Private Function GetFilterKey(name As String) As String
        Select Case name
            Case "Videolar" : Return "Video"
            Case "Sıkıştırılmış" : Return "Comp"
            Case "Uygulamalar" : Return "Apps"
            Case "Belgeler" : Return "Docs"
            Case "Resimler" : Return "Img"
            Case "Diğerleri" : Return "Other"
            Case Else : Return "All"
        End Select
    End Function

    ' --- GRAFİK GÜNCELLEME (YENİ KATEGORİLERLE) ---
    Private Sub SetupChartDesign()
        chartResults.Series.Clear()
        Dim s As New Series With {.ChartType = SeriesChartType.Doughnut}
        chartResults.Series.Add(s)
        chartResults.ChartAreas(0).BackColor = Color.Transparent

        Dim lblCenter As New Label With {.Text = "Tüm" & vbCrLf & "Dosyalar", .TextAlign = ContentAlignment.MiddleCenter, .AutoSize = False, .Size = New Size(80, 40), .BackColor = Color.Transparent, .Font = New Font("Segoe UI", 9, FontStyle.Bold), .ForeColor = Color.DimGray}
        Me.Controls.Add(lblCenter)
        lblCenter.Parent = chartResults
        lblCenter.Location = New Point((chartResults.Width - lblCenter.Width) / 2, (chartResults.Height - lblCenter.Height) / 2)
        lblCenter.BringToFront()
    End Sub

    Private Sub UpdateChart(vid As Long, comp As Long, apps As Long, doc As Long, img As Long, oth As Long)
        Dim s As Series = chartResults.Series(0)
        s.Points.Clear()

        If vid > 0 Then s.Points.Add(vid).Color = clrVideo
        If comp > 0 Then s.Points.Add(comp).Color = clrComp
        If apps > 0 Then s.Points.Add(apps).Color = clrApps
        If doc > 0 Then s.Points.Add(doc).Color = clrDocs
        If img > 0 Then s.Points.Add(img).Color = clrImg
        If oth > 0 Then s.Points.Add(oth).Color = clrOther
    End Sub

    ' --- LİSTELEME VE FİLTRELEME ---
    Private Sub FilterResults(key As String)
        lvFiles.BeginUpdate()
        lvFiles.Items.Clear()
        Dim query As IEnumerable(Of FileInfo) = foundFiles

        Select Case key
            Case "Video" : query = foundFiles.Where(Function(f) extVideo.Contains(f.Extension))
            Case "Comp" : query = foundFiles.Where(Function(f) extComp.Contains(f.Extension))
            Case "Apps" : query = foundFiles.Where(Function(f) extApps.Contains(f.Extension))
            Case "Docs" : query = foundFiles.Where(Function(f) extDocs.Contains(f.Extension))
            Case "Img" : query = foundFiles.Where(Function(f) extImg.Contains(f.Extension))
            Case "Other" : query = foundFiles.Where(Function(f) Not (extVideo.Contains(f.Extension) OrElse extComp.Contains(f.Extension) OrElse extApps.Contains(f.Extension) OrElse extDocs.Contains(f.Extension) OrElse extImg.Contains(f.Extension)))
        End Select

        For Each file As FileInfo In query.OrderByDescending(Function(f) f.Length)
            Dim item As New ListViewItem(file.Name)
            item.SubItems.Add(file.DirectoryName)
            item.SubItems.Add(FormatSize(file.Length))
            item.Tag = file.FullName
            lvFiles.Items.Add(item)
        Next
        lvFiles.EndUpdate()
    End Sub

    ' --- YARDIMCILAR ---
    Private Function FormatSize(bytes As Long) As String
        Dim sizes() As String = {"B", "KB", "MB", "GB", "TB"}
        Dim len As Double = bytes
        Dim order As Integer = 0
        While len >= 1024 And order < sizes.Length - 1
            order += 1
            len = len / 1024
        End While
        Return String.Format("{0:0.##} {1}", len, sizes(order))
    End Function

    Private Function ShortenPath(path As String) As String
        If path.Length > 50 Then Return path.Substring(0, 15) & "..." & path.Substring(path.Length - 30)
        Return path
    End Function

    Private Sub btnBack_Click(sender As Object, e As EventArgs) Handles btnBack.Click
        pnlResults.Visible = False : pnlHome.Visible = True
    End Sub

    Private Sub btnDelete_Click(sender As Object, e As EventArgs) Handles btnDelete.Click
        ' Hiçbir şey seçili değilse işlem yapma
        If lvFiles.CheckedItems.Count = 0 Then
            MessageBox.Show("Lütfen silinecek dosyaları seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        ' --- ONAY MESAJI HAZIRLA ---
        Dim msg As String = $"{lvFiles.CheckedItems.Count} adet dosya silinecek."
        If My.Settings.DeletePermanently Then
            msg &= vbCrLf & vbCrLf & "DİKKAT: Ayarlarınız gereği dosyalar KALICI OLARAK silinecektir (Geri alınamaz)!"
        Else
            msg &= vbCrLf & vbCrLf & "(Dosyalar Geri Dönüşüm Kutusuna gönderilecektir)"
        End If

        ' Kullanıcıya Sor
        If MessageBox.Show(msg, "Silme Onayı", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) = DialogResult.Yes Then

            ' Seçili öğeleri geçici bir listeye al (Döngü hatası olmaması için)
            Dim itemsToDelete As New List(Of ListViewItem)
            For Each item As ListViewItem In lvFiles.CheckedItems
                itemsToDelete.Add(item)
            Next

            Dim errorCount As Integer = 0

            ' --- SİLME DÖNGÜSÜ ---
            For Each item As ListViewItem In itemsToDelete
                Try
                    Dim filePath As String = item.Tag.ToString()

                    ' 1. DİSKTEN SİLME İŞLEMİ (Ayarlara Göre)
                    If My.Settings.DeletePermanently Then
                        ' Yöntem A: Kalıcı Sil
                        File.Delete(filePath)
                    Else
                        ' Yöntem B: Geri Dönüşüm Kutusuna Gönder
                        Microsoft.VisualBasic.FileIO.FileSystem.DeleteFile(
                            filePath,
                            Microsoft.VisualBasic.FileIO.UIOption.OnlyErrorDialogs,
                            Microsoft.VisualBasic.FileIO.RecycleOption.SendToRecycleBin)
                    End If

                    ' 2. HAFIZADAN SİL (Program içi liste)
                    foundFiles.RemoveAll(Function(f) f.FullName = filePath)

                    ' 3. EKRANDAN SİL (Görsel liste)
                    item.Remove()

                Catch ex As Exception
                    ' Silinemeyen dosya olursa sayacı artır (örn: dosya kullanımda)
                    errorCount += 1
                End Try
            Next

            ' --- SONUÇ BİLDİRİMİ ---
            If errorCount > 0 Then
                MessageBox.Show($"İşlem tamamlandı ancak {errorCount} dosya silinemedi (Kullanımda olabilir).", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Else
                MessageBox.Show("Seçilen dosyalar başarıyla silindi.", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information)
            End If

            ' Grafikleri güncelle (İsteğe bağlı, kalan dosyalarla grafiği yeniler)
            ShowResults() ' Eğer grafiklerin anlık güncellenmesini isterseniz bu satırı açabilirsiniz.
        End If
    End Sub

    Private Sub SetupListViewDesign()
        ' Temel Ayarlar
        lvFiles.View = View.Details
        lvFiles.FullRowSelect = True
        lvFiles.GridLines = False ' Modern görünümde çizgiler genelde olmaz (veya çok silik olur)
        lvFiles.OwnerDraw = True  ' Kendi çizimimizi yapacağız (Kontrolü ele alıyoruz)
        lvFiles.BorderStyle = BorderStyle.None ' Kenarlık yok (Panelin içinde yüzecek)
        lvFiles.HeaderStyle = ColumnHeaderStyle.Nonclickable
        lvFiles.BackColor = Color.White

        ' --- SATIR YÜKSEKLİĞİ HİLESİ ---
        ' ListView satır yüksekliğini artırmak için boş bir ImageList atıyoruz.
        ' Bu sayede satırlar 40 piksel yüksekliğinde, ferah olacak.
        Dim imgList As New ImageList()
        imgList.ImageSize = New Size(1, 40)
        lvFiles.SmallImageList = imgList

        ' Olayları Bağla (Eğer Designer'dan bağlamadıysanız buradan otomatik bağlanır)
        RemoveHandler lvFiles.DrawColumnHeader, AddressOf lvFiles_DrawColumnHeader
        RemoveHandler lvFiles.DrawItem, AddressOf lvFiles_DrawItem
        RemoveHandler lvFiles.DrawSubItem, AddressOf lvFiles_DrawSubItem

        AddHandler lvFiles.DrawColumnHeader, AddressOf lvFiles_DrawColumnHeader
        AddHandler lvFiles.DrawItem, AddressOf lvFiles_DrawItem
        AddHandler lvFiles.DrawSubItem, AddressOf lvFiles_DrawSubItem
    End Sub

    ' 1. BAŞLIK ÇİZİMİ (Header) - Düz ve Gri
    Private Sub lvFiles_DrawColumnHeader(sender As Object, e As DrawListViewColumnHeaderEventArgs)
        ' Arka Plan (Hafif Gri - Facebook/Twitter tarzı)
        Using brBack As New SolidBrush(Color.FromArgb(248, 249, 250))
            e.Graphics.FillRectangle(brBack, e.Bounds)
        End Using

        ' Alt Çizgi (Ayırıcı)
        Using pLine As New Pen(Color.FromArgb(230, 230, 230), 1)
            e.Graphics.DrawLine(pLine, e.Bounds.Left, e.Bounds.Bottom - 1, e.Bounds.Right, e.Bounds.Bottom - 1)
        End Using

        ' Başlık Yazısı (Koyu Gri ve Kalın)
        Dim flags As TextFormatFlags = TextFormatFlags.VerticalCenter Or TextFormatFlags.Left
        TextRenderer.DrawText(e.Graphics, e.Header.Text, New Font("Segoe UI", 9, FontStyle.Bold),
                              New Rectangle(e.Bounds.X + 15, e.Bounds.Y, e.Bounds.Width - 15, e.Bounds.Height),
                              Color.FromArgb(100, 100, 100), flags)
    End Sub

    ' 2. SATIR GÖVDESİ (Item) - Boş bırakıyoruz, işi SubItem yapacak
    Private Sub lvFiles_DrawItem(sender As Object, e As DrawListViewItemEventArgs)
        e.DrawDefault = False
    End Sub

    Private Sub lvFiles_DrawSubItem(sender As Object, e As DrawListViewSubItemEventArgs)
        Dim isSelected As Boolean = e.Item.Selected
        Dim isChecked As Boolean = e.Item.Checked

        ' 1. ARKA PLAN
        If isSelected Then
            ' SEÇİLİ: Çok Açık Mavi Zemin
            Using brSel As New SolidBrush(Color.FromArgb(235, 248, 255))
                e.Graphics.FillRectangle(brSel, e.Bounds)
            End Using
        Else
            ' NORMAL: Beyaz Zemin
            Using brBack As New SolidBrush(Color.White)
                e.Graphics.FillRectangle(brBack, e.Bounds)
            End Using
            ' Altına Çok Silik Çizgi
            Using pSep As New Pen(Color.FromArgb(250, 250, 250))
                e.Graphics.DrawLine(pSep, e.Bounds.Left, e.Bounds.Bottom - 1, e.Bounds.Right, e.Bounds.Bottom - 1)
            End Using
        End If

        ' --- 2. CHECKBOX ÇİZİMİ (Sadece 1. Kolon) ---
        Dim textOffset As Integer = 0

        If e.ColumnIndex = 0 AndAlso lvFiles.CheckBoxes Then
            textOffset = 25 ' Yazıyı sağa ötele (Checkbox için yer aç)

            ' Checkbox Kutusu Koordinatları
            Dim boxSize As Integer = 14
            Dim rectBox As New Rectangle(e.Bounds.X + 8, e.Bounds.Y + (e.Bounds.Height - boxSize) \ 2, boxSize, boxSize)

            ' Çerçeve Rengi (Seçiliyse Mavi, Değilse Gri)
            Dim borderCol As Color = If(isChecked Or isSelected, Color.FromArgb(0, 198, 255), Color.Gray)

            Using pBorder As New Pen(borderCol, 1)
                e.Graphics.DrawRectangle(pBorder, rectBox)
            End Using

            ' Eğer işaretliyse içini doldur ve tik at
            If isChecked Then
                ' Mavi Dolgu
                Using brFill As New SolidBrush(Color.FromArgb(0, 198, 255))
                    ' Çerçevenin içini doldur (biraz içeriden)
                    e.Graphics.FillRectangle(brFill, New Rectangle(rectBox.X + 2, rectBox.Y + 2, boxSize - 3, boxSize - 3))
                End Using
            End If
        End If

        ' --- 3. YAZI ÇİZİMİ ---
        ' Yazı rengi ayarı
        Dim textColor As Color = If(isSelected, Color.FromArgb(0, 120, 215), Color.FromArgb(60, 60, 60))
        Dim font As Font = New Font("Segoe UI Semibold", 10, FontStyle.Regular)

        ' Boyut kolonunu gri yap
        If e.ColumnIndex = 2 Then
            textColor = Color.Gray
            font = New Font("Segoe UI", 9, FontStyle.Regular)
        End If

        ' Yazı Alanı (Checkbox varsa sağa kaymış halde)
        Dim rectText As Rectangle = e.Bounds
        rectText.X += (10 + textOffset) ' Checkbox varsa 25px daha ötele
        rectText.Width -= (15 + textOffset)

        Dim flags As TextFormatFlags = TextFormatFlags.VerticalCenter Or TextFormatFlags.Left Or TextFormatFlags.EndEllipsis
        TextRenderer.DrawText(e.Graphics, e.SubItem.Text, font, rectText, textColor, flags)
    End Sub

    Private Async Sub btnScan_Click(sender As Object, e As EventArgs) Handles btnScan.Click
        Dim selectedPaths As New List(Of String)
        totalBytesToScan = 0

        For Each ctrl As Control In flpDrives.Controls
            Dim chk As CheckBox = ctrl.Controls.OfType(Of CheckBox).FirstOrDefault()
            If chk IsNot Nothing AndAlso chk.Checked Then
                Dim path As String = ctrl.Tag.ToString()
                selectedPaths.Add(path)
                Try
                    Dim dInfo As New DriveInfo(path)
                    totalBytesToScan += (dInfo.TotalSize - dInfo.TotalFreeSpace)
                Catch : End Try
            End If
        Next

        If selectedPaths.Count = 0 Then
            MessageBox.Show("Lütfen taranacak bir disk seçin.")
            Return
        End If

        pnlHome.Visible = False
        pnlScanning.Visible = True
        foundFiles.Clear()
        currentBytesScanned = 0
        cts = New CancellationTokenSource()

        Try
            Await Task.Run(Sub() ScanProcess(selectedPaths, cts.Token))
            ShowResults()
        Catch ex As Exception
            MessageBox.Show("Tarama hatası: " & ex.Message)
            ShowResults()
        End Try
    End Sub

    Private Sub btnStop_Click(sender As Object, e As EventArgs) Handles btnStop.Click
        If cts IsNot Nothing Then cts.Cancel()
    End Sub
End Class
' Bu modülü Form1.vb dosyasının en altına, End Class'tan SONRA yapıştırın.
Public Module GraphicsExtensions
    <System.Runtime.CompilerServices.Extension()>
    Public Sub AddRoundedRectangle(ByVal gp As GraphicsPath, ByVal rect As Rectangle, ByVal radius As Integer)
        Dim d As Integer = radius * 2
        gp.AddArc(rect.X, rect.Y, d, d, 180, 90)
        gp.AddArc(rect.X + rect.Width - d, rect.Y, d, d, 270, 90)
        gp.AddArc(rect.X + rect.Width - d, rect.Y + rect.Height - d, d, d, 0, 90)
        gp.AddArc(rect.X, rect.Y + rect.Height - d, d, d, 90, 90)
        gp.CloseFigure()
    End Sub
End Module