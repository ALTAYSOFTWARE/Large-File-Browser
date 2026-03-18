Public Module AppSettings
    ' Varsayılan Ayarlar
    Public MinSizeMB As Integer = 100 ' Varsayılan 100 MB
    Public DeletePermanently As Boolean = False ' True ise kalıcı siler, False ise Çöp Kutusuna atar

    ' Güvenli Mod (Taranmayacak Klasörler)
    Public ExcludedFolders As New List(Of String) From {
        "C:\Windows",
        "C:\Program Files",
        "C:\Program Files (x86)",
        "C:\ProgramData"
    }

    ' Bu fonksiyon bir klasörün yasaklı olup olmadığını kontrol eder
    Public Function IsExcluded(dirPath As String) As Boolean
        For Each exc In ExcludedFolders
            If dirPath.StartsWith(exc, StringComparison.OrdinalIgnoreCase) Then Return True
        Next
        Return False
    End Function
End Module