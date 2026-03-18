<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Form1
    Inherits System.Windows.Forms.Form

    'Form, bileşen listesini temizlemeyi geçersiz kılar.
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

    'Windows Form Tasarımcısı tarafından gerektirilir
    Private components As System.ComponentModel.IContainer

    'NOT: Aşağıdaki prosedür Windows Form Tasarımcısı için gereklidir
    'Kod düzenleyicisini kullanarak değiştirmeyin.
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Dim ChartArea1 As System.Windows.Forms.DataVisualization.Charting.ChartArea = New System.Windows.Forms.DataVisualization.Charting.ChartArea()
        Dim Legend1 As System.Windows.Forms.DataVisualization.Charting.Legend = New System.Windows.Forms.DataVisualization.Charting.Legend()
        Dim Series1 As System.Windows.Forms.DataVisualization.Charting.Series = New System.Windows.Forms.DataVisualization.Charting.Series()
        Dim DummyAppearance1 As Büyük_Dosya_Bulucu.RoundButton.DummyAppearance = New Büyük_Dosya_Bulucu.RoundButton.DummyAppearance()
        Dim DummyAppearance2 As Büyük_Dosya_Bulucu.RoundButton.DummyAppearance = New Büyük_Dosya_Bulucu.RoundButton.DummyAppearance()
        Dim DummyAppearance3 As Büyük_Dosya_Bulucu.RoundButton.DummyAppearance = New Büyük_Dosya_Bulucu.RoundButton.DummyAppearance()
        Dim DummyAppearance4 As Büyük_Dosya_Bulucu.RoundButton.DummyAppearance = New Büyük_Dosya_Bulucu.RoundButton.DummyAppearance()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Form1))
        Me.pnlHome = New System.Windows.Forms.Panel()
        Me.lblDriveInstruction = New System.Windows.Forms.Label()
        Me.flpDrives = New System.Windows.Forms.FlowLayoutPanel()
        Me.pnlScanning = New System.Windows.Forms.Panel()
        Me.lblScanPercent = New System.Windows.Forms.Label()
        Me.lblCurrentFile = New System.Windows.Forms.Label()
        Me.lblScanningStatus = New System.Windows.Forms.Label()
        Me.pbScanAnimation = New System.Windows.Forms.ProgressBar()
        Me.pnlResults = New System.Windows.Forms.Panel()
        Me.SplitContainer1 = New System.Windows.Forms.SplitContainer()
        Me.chartResults = New System.Windows.Forms.DataVisualization.Charting.Chart()
        Me.pnlCategories = New System.Windows.Forms.Panel()
        Me.lvFiles = New System.Windows.Forms.ListView()
        Me.colName = CType(New System.Windows.Forms.ColumnHeader(), System.Windows.Forms.ColumnHeader)
        Me.colPath = CType(New System.Windows.Forms.ColumnHeader(), System.Windows.Forms.ColumnHeader)
        Me.colSize = CType(New System.Windows.Forms.ColumnHeader(), System.Windows.Forms.ColumnHeader)
        Me.pnlResultBottom = New System.Windows.Forms.Panel()
        Me.lblWarning = New System.Windows.Forms.Label()
        Me.btnScan = New Büyük_Dosya_Bulucu.RoundButton()
        Me.btnStop = New Büyük_Dosya_Bulucu.RoundButton()
        Me.btnDelete = New Büyük_Dosya_Bulucu.RoundButton()
        Me.btnBack = New Büyük_Dosya_Bulucu.RoundButton()
        Me.pnlHome.SuspendLayout()
        Me.pnlScanning.SuspendLayout()
        Me.pnlResults.SuspendLayout()
        CType(Me.SplitContainer1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SplitContainer1.Panel1.SuspendLayout()
        Me.SplitContainer1.Panel2.SuspendLayout()
        Me.SplitContainer1.SuspendLayout()
        CType(Me.chartResults, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.pnlResultBottom.SuspendLayout()
        Me.SuspendLayout()
        '
        'pnlHome
        '
        Me.pnlHome.Controls.Add(Me.btnScan)
        Me.pnlHome.Controls.Add(Me.lblDriveInstruction)
        Me.pnlHome.Controls.Add(Me.flpDrives)
        Me.pnlHome.Dock = System.Windows.Forms.DockStyle.Fill
        Me.pnlHome.Location = New System.Drawing.Point(0, 0)
        Me.pnlHome.Name = "pnlHome"
        Me.pnlHome.Size = New System.Drawing.Size(900, 600)
        Me.pnlHome.TabIndex = 0
        '
        'lblDriveInstruction
        '
        Me.lblDriveInstruction.Anchor = System.Windows.Forms.AnchorStyles.Bottom
        Me.lblDriveInstruction.AutoSize = True
        Me.lblDriveInstruction.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.lblDriveInstruction.ForeColor = System.Drawing.Color.Gray
        Me.lblDriveInstruction.Location = New System.Drawing.Point(318, 253)
        Me.lblDriveInstruction.Name = "lblDriveInstruction"
        Me.lblDriveInstruction.Size = New System.Drawing.Size(336, 23)
        Me.lblDriveInstruction.TabIndex = 2
        Me.lblDriveInstruction.Text = "Taranacak sürücüleri aşağıdan seçebilirsiniz"
        '
        'flpDrives
        '
        Me.flpDrives.Anchor = CType(((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.flpDrives.AutoScroll = True
        Me.flpDrives.BackColor = System.Drawing.Color.Transparent
        Me.flpDrives.Location = New System.Drawing.Point(12, 289)
        Me.flpDrives.Name = "flpDrives"
        Me.flpDrives.Size = New System.Drawing.Size(876, 299)
        Me.flpDrives.TabIndex = 1
        '
        'pnlScanning
        '
        Me.pnlScanning.Controls.Add(Me.btnStop)
        Me.pnlScanning.Controls.Add(Me.lblScanPercent)
        Me.pnlScanning.Controls.Add(Me.lblCurrentFile)
        Me.pnlScanning.Controls.Add(Me.lblScanningStatus)
        Me.pnlScanning.Controls.Add(Me.pbScanAnimation)
        Me.pnlScanning.Dock = System.Windows.Forms.DockStyle.Fill
        Me.pnlScanning.Location = New System.Drawing.Point(0, 0)
        Me.pnlScanning.Name = "pnlScanning"
        Me.pnlScanning.Size = New System.Drawing.Size(900, 600)
        Me.pnlScanning.TabIndex = 3
        Me.pnlScanning.Visible = False
        '
        'lblScanPercent
        '
        Me.lblScanPercent.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.lblScanPercent.Font = New System.Drawing.Font("Segoe UI", 24.0!)
        Me.lblScanPercent.ForeColor = System.Drawing.Color.DodgerBlue
        Me.lblScanPercent.Location = New System.Drawing.Point(350, 364)
        Me.lblScanPercent.Name = "lblScanPercent"
        Me.lblScanPercent.Size = New System.Drawing.Size(200, 45)
        Me.lblScanPercent.TabIndex = 1
        Me.lblScanPercent.Text = "0%"
        Me.lblScanPercent.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'lblCurrentFile
        '
        Me.lblCurrentFile.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.lblCurrentFile.BackColor = System.Drawing.Color.Transparent
        Me.lblCurrentFile.ForeColor = System.Drawing.Color.Gray
        Me.lblCurrentFile.Location = New System.Drawing.Point(100, 328)
        Me.lblCurrentFile.Name = "lblCurrentFile"
        Me.lblCurrentFile.Size = New System.Drawing.Size(700, 23)
        Me.lblCurrentFile.TabIndex = 2
        Me.lblCurrentFile.Text = "Başlatılıyor..."
        Me.lblCurrentFile.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'lblScanningStatus
        '
        Me.lblScanningStatus.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.lblScanningStatus.AutoSize = True
        Me.lblScanningStatus.Font = New System.Drawing.Font("Segoe UI", 16.0!)
        Me.lblScanningStatus.ForeColor = System.Drawing.Color.DimGray
        Me.lblScanningStatus.Location = New System.Drawing.Point(293, 274)
        Me.lblScanningStatus.Name = "lblScanningStatus"
        Me.lblScanningStatus.Size = New System.Drawing.Size(326, 37)
        Me.lblScanningStatus.TabIndex = 3
        Me.lblScanningStatus.Text = "Büyük dosyalar taranıyor..."
        '
        'pbScanAnimation
        '
        Me.pbScanAnimation.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.pbScanAnimation.Location = New System.Drawing.Point(178, 434)
        Me.pbScanAnimation.Name = "pbScanAnimation"
        Me.pbScanAnimation.Size = New System.Drawing.Size(545, 10)
        Me.pbScanAnimation.TabIndex = 4
        '
        'pnlResults
        '
        Me.pnlResults.Controls.Add(Me.SplitContainer1)
        Me.pnlResults.Controls.Add(Me.pnlResultBottom)
        Me.pnlResults.Dock = System.Windows.Forms.DockStyle.Fill
        Me.pnlResults.Location = New System.Drawing.Point(0, 0)
        Me.pnlResults.Name = "pnlResults"
        Me.pnlResults.Size = New System.Drawing.Size(900, 600)
        Me.pnlResults.TabIndex = 4
        Me.pnlResults.Visible = False
        '
        'SplitContainer1
        '
        Me.SplitContainer1.Dock = System.Windows.Forms.DockStyle.Fill
        Me.SplitContainer1.Location = New System.Drawing.Point(0, 0)
        Me.SplitContainer1.Name = "SplitContainer1"
        '
        'SplitContainer1.Panel1
        '
        Me.SplitContainer1.Panel1.Controls.Add(Me.chartResults)
        Me.SplitContainer1.Panel1.Controls.Add(Me.pnlCategories)
        '
        'SplitContainer1.Panel2
        '
        Me.SplitContainer1.Panel2.Controls.Add(Me.lvFiles)
        Me.SplitContainer1.Size = New System.Drawing.Size(900, 530)
        Me.SplitContainer1.SplitterDistance = 250
        Me.SplitContainer1.TabIndex = 1
        '
        'chartResults
        '
        ChartArea1.BackColor = System.Drawing.Color.Transparent
        ChartArea1.Name = "ChartArea1"
        Me.chartResults.ChartAreas.Add(ChartArea1)
        Me.chartResults.Dock = System.Windows.Forms.DockStyle.Fill
        Legend1.Docking = System.Windows.Forms.DataVisualization.Charting.Docking.Bottom
        Legend1.Name = "Legend1"
        Me.chartResults.Legends.Add(Legend1)
        Me.chartResults.Location = New System.Drawing.Point(0, 240)
        Me.chartResults.Name = "chartResults"
        Series1.ChartArea = "ChartArea1"
        Series1.ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Doughnut
        Series1.Legend = "Legend1"
        Series1.Name = "Series1"
        Me.chartResults.Series.Add(Series1)
        Me.chartResults.Size = New System.Drawing.Size(250, 290)
        Me.chartResults.TabIndex = 2
        Me.chartResults.Text = "Chart1"
        '
        'pnlCategories
        '
        Me.pnlCategories.Dock = System.Windows.Forms.DockStyle.Top
        Me.pnlCategories.Location = New System.Drawing.Point(0, 0)
        Me.pnlCategories.Name = "pnlCategories"
        Me.pnlCategories.Size = New System.Drawing.Size(250, 240)
        Me.pnlCategories.TabIndex = 1
        '
        'lvFiles
        '
        Me.lvFiles.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.lvFiles.CheckBoxes = True
        Me.lvFiles.Columns.AddRange(New System.Windows.Forms.ColumnHeader() {Me.colName, Me.colPath, Me.colSize})
        Me.lvFiles.Dock = System.Windows.Forms.DockStyle.Fill
        Me.lvFiles.Font = New System.Drawing.Font("Segoe UI", 9.5!)
        Me.lvFiles.FullRowSelect = True
        Me.lvFiles.HideSelection = False
        Me.lvFiles.Location = New System.Drawing.Point(0, 0)
        Me.lvFiles.Name = "lvFiles"
        Me.lvFiles.Size = New System.Drawing.Size(646, 530)
        Me.lvFiles.TabIndex = 0
        Me.lvFiles.UseCompatibleStateImageBehavior = False
        Me.lvFiles.View = System.Windows.Forms.View.Details
        '
        'colName
        '
        Me.colName.Text = "Dosya Adı"
        Me.colName.Width = 250
        '
        'colPath
        '
        Me.colPath.Text = "Konum"
        Me.colPath.Width = 300
        '
        'colSize
        '
        Me.colSize.Text = "Boyut"
        Me.colSize.Width = 100
        '
        'pnlResultBottom
        '
        Me.pnlResultBottom.Controls.Add(Me.btnDelete)
        Me.pnlResultBottom.Controls.Add(Me.btnBack)
        Me.pnlResultBottom.Controls.Add(Me.lblWarning)
        Me.pnlResultBottom.Dock = System.Windows.Forms.DockStyle.Bottom
        Me.pnlResultBottom.Location = New System.Drawing.Point(0, 530)
        Me.pnlResultBottom.Name = "pnlResultBottom"
        Me.pnlResultBottom.Size = New System.Drawing.Size(900, 70)
        Me.pnlResultBottom.TabIndex = 0
        '
        'lblWarning
        '
        Me.lblWarning.AutoSize = True
        Me.lblWarning.ForeColor = System.Drawing.Color.DarkOrange
        Me.lblWarning.Location = New System.Drawing.Point(20, 25)
        Me.lblWarning.Name = "lblWarning"
        Me.lblWarning.Size = New System.Drawing.Size(505, 20)
        Me.lblWarning.TabIndex = 3
        Me.lblWarning.Text = "Not: Lütfen silmeden önce, gereksiniminiz olmayan dosyaları dikkatle seçin."
        '
        'btnScan
        '
        Me.btnScan.BackColor = System.Drawing.Color.Transparent
        Me.btnScan.BorderColor = System.Drawing.Color.White
        Me.btnScan.BorderSize = 0
        Me.btnScan.Cursor = System.Windows.Forms.Cursors.Hand
        DummyAppearance1.BorderSize = 0
        Me.btnScan.FlatAppearance = DummyAppearance1
        Me.btnScan.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnScan.Font = New System.Drawing.Font("Segoe UI", 19.8!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(162, Byte))
        Me.btnScan.ForeColor = System.Drawing.Color.White
        Me.btnScan.IsCircular = True
        Me.btnScan.Location = New System.Drawing.Point(350, 50)
        Me.btnScan.Name = "btnScan"
        Me.btnScan.Size = New System.Drawing.Size(200, 200)
        Me.btnScan.TabIndex = 0
        Me.btnScan.Text = "TARA"
        Me.btnScan.UseVisualStyleBackColor = True
        '
        'btnStop
        '
        Me.btnStop.BackColor = System.Drawing.Color.Transparent
        Me.btnStop.BorderColor = System.Drawing.Color.White
        Me.btnStop.BorderSize = 0
        Me.btnStop.Cursor = System.Windows.Forms.Cursors.Hand
        DummyAppearance2.BorderSize = 0
        Me.btnStop.FlatAppearance = DummyAppearance2
        Me.btnStop.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnStop.Font = New System.Drawing.Font("Segoe UI", 16.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(162, Byte))
        Me.btnStop.ForeColor = System.Drawing.Color.White
        Me.btnStop.IsCircular = True
        Me.btnStop.Location = New System.Drawing.Point(375, 80)
        Me.btnStop.Name = "btnStop"
        Me.btnStop.Size = New System.Drawing.Size(150, 150)
        Me.btnStop.TabIndex = 0
        Me.btnStop.Text = "DURDUR"
        Me.btnStop.UseVisualStyleBackColor = True
        '
        'btnDelete
        '
        Me.btnDelete.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnDelete.BackColor = System.Drawing.Color.Transparent
        Me.btnDelete.BorderColor = System.Drawing.Color.White
        Me.btnDelete.BorderSize = 0
        Me.btnDelete.Cursor = System.Windows.Forms.Cursors.Hand
        DummyAppearance3.BorderSize = 0
        Me.btnDelete.FlatAppearance = DummyAppearance3
        Me.btnDelete.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnDelete.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.btnDelete.ForeColor = System.Drawing.Color.White
        Me.btnDelete.IsCircular = False
        Me.btnDelete.Location = New System.Drawing.Point(770, 15)
        Me.btnDelete.Name = "btnDelete"
        Me.btnDelete.Size = New System.Drawing.Size(110, 35)
        Me.btnDelete.TabIndex = 2
        Me.btnDelete.Text = "SİL"
        Me.btnDelete.UseVisualStyleBackColor = True
        '
        'btnBack
        '
        Me.btnBack.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnBack.BackColor = System.Drawing.Color.Transparent
        Me.btnBack.BorderColor = System.Drawing.Color.White
        Me.btnBack.BorderSize = 0
        Me.btnBack.Cursor = System.Windows.Forms.Cursors.Hand
        DummyAppearance4.BorderSize = 0
        Me.btnBack.FlatAppearance = DummyAppearance4
        Me.btnBack.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnBack.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.btnBack.ForeColor = System.Drawing.Color.DimGray
        Me.btnBack.IsCircular = False
        Me.btnBack.Location = New System.Drawing.Point(650, 15)
        Me.btnBack.Name = "btnBack"
        Me.btnBack.Size = New System.Drawing.Size(110, 35)
        Me.btnBack.TabIndex = 1
        Me.btnBack.Text = "GERİ"
        Me.btnBack.UseVisualStyleBackColor = True
        '
        'Form1
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 20.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.White
        Me.ClientSize = New System.Drawing.Size(900, 600)
        Me.Controls.Add(Me.pnlHome)
        Me.Controls.Add(Me.pnlScanning)
        Me.Controls.Add(Me.pnlResults)
        Me.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.MaximizeBox = False
        Me.Name = "Form1"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Büyük Dosya Bulucu - Pro"
        Me.pnlHome.ResumeLayout(False)
        Me.pnlHome.PerformLayout()
        Me.pnlScanning.ResumeLayout(False)
        Me.pnlScanning.PerformLayout()
        Me.pnlResults.ResumeLayout(False)
        Me.SplitContainer1.Panel1.ResumeLayout(False)
        Me.SplitContainer1.Panel2.ResumeLayout(False)
        CType(Me.SplitContainer1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.SplitContainer1.ResumeLayout(False)
        CType(Me.chartResults, System.ComponentModel.ISupportInitialize).EndInit()
        Me.pnlResultBottom.ResumeLayout(False)
        Me.pnlResultBottom.PerformLayout()
        Me.ResumeLayout(False)

    End Sub

    ' --- NESNE TANIMLAMALARI (DECLARATIONS) ---
    Friend WithEvents pnlHome As Panel
    Friend WithEvents flpDrives As FlowLayoutPanel
    Friend WithEvents lblDriveInstruction As Label
    Friend WithEvents btnScan As RoundButton ' ARTIK BURADA

    Friend WithEvents pnlScanning As Panel
    Friend WithEvents btnStop As RoundButton ' ARTIK BURADA
    Friend WithEvents pbScanAnimation As ProgressBar
    Friend WithEvents lblScanPercent As Label
    Friend WithEvents lblCurrentFile As Label
    Friend WithEvents lblScanningStatus As Label

    Friend WithEvents pnlResults As Panel
    Friend WithEvents pnlResultBottom As Panel
    Friend WithEvents btnDelete As RoundButton ' ARTIK BURADA
    Friend WithEvents btnBack As RoundButton   ' ARTIK BURADA
    Friend WithEvents lblWarning As Label
    Friend WithEvents SplitContainer1 As SplitContainer
    Friend WithEvents chartResults As System.Windows.Forms.DataVisualization.Charting.Chart
    Friend WithEvents pnlCategories As Panel
    Friend WithEvents lvFiles As ListView
    Friend WithEvents colName As ColumnHeader
    Friend WithEvents colPath As ColumnHeader
    Friend WithEvents colSize As ColumnHeader
End Class