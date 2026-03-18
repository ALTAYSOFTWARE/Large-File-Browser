Imports System.Drawing.Drawing2D
Imports System.ComponentModel

Public Class SettingsForm
    Inherits Form

    ' Kontroller
    Private chkMinSize As CheckBox
    Private numMinSize As NumericUpDown
    Private lblMB As Label

    Private grpDelete As GroupBox
    Private rbRecycle As RadioButton
    Private rbPermanent As RadioButton

    ' Güvenlik Grubu Elemanları
    Private grpSafeMode As GroupBox
    Private chkSafeMode As CheckBox ' <--- YENİ EKLENDİ
    Private lstExcluded As ListBox
    Private btnAddExc As Button
    Private btnRemoveExc As Button

    Private btnOk As Button
    Private btnCancel As Button

    Private Sub SettingsForm_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        InitializeCustomComponents()
        LoadSettings()
    End Sub

    Private Sub InitializeCustomComponents()
        ' Form Temel Ayarları
        Me.Text = "Ayarlar"
        Me.Size = New Size(500, 500) ' Yüksekliği biraz artırdık (Checkbox sığsın diye)
        Me.StartPosition = FormStartPosition.CenterParent
        Me.FormBorderStyle = FormBorderStyle.FixedDialog
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Font = New Font("Segoe UI", 9)
        Me.BackColor = Color.White

        ' 1. BOYUT AYARLARI
        Dim grpSize As New GroupBox With {.Text = "Tarama Kriterleri", .Location = New Point(12, 12), .Size = New Size(460, 70)}
        chkMinSize = New CheckBox With {.Text = "Sadece şu boyuttan büyük dosyaları tara:", .Location = New Point(20, 25), .AutoSize = True, .Checked = True}
        numMinSize = New NumericUpDown With {.Location = New Point(300, 23), .Minimum = 10, .Maximum = 100000, .Value = 100, .Size = New Size(60, 25)}
        lblMB = New Label With {.Text = "MB", .Location = New Point(365, 25), .AutoSize = True}
        grpSize.Controls.AddRange({chkMinSize, numMinSize, lblMB})

        ' 2. SİLME YÖNTEMİ
        grpDelete = New GroupBox With {.Text = "Silme Yöntemi", .Location = New Point(12, 90), .Size = New Size(460, 80)}
        rbRecycle = New RadioButton With {.Text = "Geri Dönüşüm Kutusuna kaldır (Önerilen)", .Location = New Point(20, 25), .AutoSize = True}
        rbPermanent = New RadioButton With {.Text = "Kalıcı olarak sil (Geri alınamaz)", .Location = New Point(20, 50), .AutoSize = True}
        grpDelete.Controls.AddRange({rbRecycle, rbPermanent})

        ' 3. GÜVENLİK VE İSTİSNALAR (Burayı Genişlettik)
        grpSafeMode = New GroupBox With {.Text = "Güvenlik ve İstisnalar", .Location = New Point(12, 180), .Size = New Size(460, 220)}

        ' --- YENİ EKLENEN GÜVENLİ MOD CHECKBOX ---
        chkSafeMode = New CheckBox With {
            .Text = "Güvenli Modu Aktif Et (Sistem dosyalarını korur - Önerilen)",
            .Location = New Point(20, 25),
            .AutoSize = True,
            .Font = New Font("Segoe UI", 9, FontStyle.Bold),
            .ForeColor = Color.DarkGreen
        }

        ' Klasör Listesi Başlığı (Konumu aşağı kaydırıldı)
        Dim lblInfo As New Label With {.Text = "Ayrıca şu klasörleri tarama dışı bırak:", .Location = New Point(20, 55), .AutoSize = True, .ForeColor = Color.DimGray}

        ' Liste Kutusu (Konumu aşağı kaydırıldı)
        lstExcluded = New ListBox With {.Location = New Point(20, 80), .Size = New Size(350, 120)}

        ' Ekle/Sil Butonları (Konumu aşağı kaydırıldı)
        btnAddExc = New Button With {.Text = "Ekle", .Location = New Point(380, 80), .Size = New Size(70, 30)}
        btnRemoveExc = New Button With {.Text = "Sil", .Location = New Point(380, 115), .Size = New Size(70, 30)}

        grpSafeMode.Controls.AddRange({chkSafeMode, lblInfo, lstExcluded, btnAddExc, btnRemoveExc})

        ' ALT BUTONLAR (Konumları form boyutuna göre ayarlandı)
        btnOk = New Button With {.Text = "Kaydet", .Location = New Point(270, 415), .Size = New Size(90, 30), .BackColor = Color.DodgerBlue, .ForeColor = Color.White, .FlatStyle = FlatStyle.Flat}
        btnCancel = New Button With {.Text = "İptal", .Location = New Point(370, 415), .Size = New Size(90, 30)}

        ' Olayları Bağla
        AddHandler btnAddExc.Click, AddressOf BtnAddExc_Click
        AddHandler btnRemoveExc.Click, AddressOf BtnRemoveExc_Click
        AddHandler btnOk.Click, AddressOf BtnOk_Click
        AddHandler btnCancel.Click, Sub() Me.Close()

        Me.Controls.AddRange({grpSize, grpDelete, grpSafeMode, btnOk, btnCancel})
    End Sub

    Private Sub LoadSettings()
        ' 1. Boyut
        numMinSize.Value = My.Settings.MinSizeMB

        ' 2. Silme Yöntemi
        If My.Settings.DeletePermanently Then
            rbPermanent.Checked = True
        Else
            rbRecycle.Checked = True
        End If

        ' 3. GÜVENLİ MOD (YENİ)
        chkSafeMode.Checked = My.Settings.SafeMode

        ' 4. Klasörler
        lstExcluded.Items.Clear()
        If My.Settings.ExcludedFolders IsNot Nothing Then
            For Each item In My.Settings.ExcludedFolders
                lstExcluded.Items.Add(item)
            Next
        End If

        ' Varsayılan liste boşsa, kritik klasörleri ekle
        If lstExcluded.Items.Count = 0 Then
            Dim defaults() As String = {"C:\Windows", "C:\Program Files", "C:\Program Files (x86)", "C:\ProgramData"}
            For Each d In defaults
                lstExcluded.Items.Add(d)
            Next
        End If
    End Sub

    Private Sub BtnAddExc_Click(sender As Object, e As EventArgs)
        Dim fbd As New FolderBrowserDialog()
        If fbd.ShowDialog() = DialogResult.OK Then
            If Not lstExcluded.Items.Contains(fbd.SelectedPath) Then lstExcluded.Items.Add(fbd.SelectedPath)
        End If
    End Sub

    Private Sub BtnRemoveExc_Click(sender As Object, e As EventArgs)
        If lstExcluded.SelectedIndex <> -1 Then lstExcluded.Items.RemoveAt(lstExcluded.SelectedIndex)
    End Sub

    Private Sub BtnOk_Click(sender As Object, e As EventArgs)
        ' Değerleri My.Settings içine at
        My.Settings.MinSizeMB = CInt(numMinSize.Value)
        My.Settings.DeletePermanently = rbPermanent.Checked

        ' GÜVENLİ MODU KAYDET (YENİ)
        My.Settings.SafeMode = chkSafeMode.Checked

        ' Listeyi Koleksiyona Çevir
        If My.Settings.ExcludedFolders Is Nothing Then
            My.Settings.ExcludedFolders = New System.Collections.Specialized.StringCollection()
        End If
        My.Settings.ExcludedFolders.Clear()
        For Each item In lstExcluded.Items
            My.Settings.ExcludedFolders.Add(item.ToString())
        Next

        ' Kalıcı Olarak Kaydet
        My.Settings.Save()

        MessageBox.Show("Ayarlar başarıyla kaydedildi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information)
        Me.DialogResult = DialogResult.OK
        Me.Close()
    End Sub
End Class