
# PowerShell Script: Tüm formların Load event'ine FormStylingService.ApplyModernTheme ekleme

$rootPath = "c:\Users\ilker\OneDrive\Masaüstü\ECOMATRIX(2.12.2025)\görsel\ECOMATRIX\ECOMATRIX"
$adminPath = Join-Path $rootPath "Admin"
$kullaniciPath = Join-Path $rootPath "Kullanici"

$formsToProcess = @(
    (Join-Path $rootPath "Form1.cs"),
    (Join-Path $rootPath "GirisSayfasi.cs"),
    (Join-Path $rootPath "YesilSkorKarti.cs"),
    (Join-Path $adminPath "YeniKullaniciListesi.cs"),
    (Join-Path $adminPath "YeniMakineZimmetleme.cs"),
    (Join-Path $adminPath "YeniTedarikciYonetim.cs"),
    (Join-Path $kullaniciPath "KullaniciDashboard.cs"),
    (Join-Path $kullaniciPath "KullaniciAtikVerileri.cs"),
    (Join-Path $kullaniciPath "KullaniciEmisyonlar.cs"),
    (Join-Path $kullaniciPath "KullaniciTuketimVerileri.cs"),
    (Join-Path $kullaniciPath "KullaniciBildirimler.cs"),
    (Join-Path $kullaniciPath "KullaniciDestek.cs"),
    (Join-Path $kullaniciPath "KullaniciKullaniciProfilDuzenleme.cs"),
    (Join-Path $kullaniciPath "KullaniciKullaniciProfili.cs"),
    (Join-Path $kullaniciPath "KullaniciMakineVeriGiris.cs"),
    (Join-Path $kullaniciPath "KullaniciRaporlama.cs"),
    (Join-Path $kullaniciPath "YeniKullaniciAtıkVerileri.cs"),
    (Join-Path $kullaniciPath "YeniKullaniciEmisyonlar.cs"),
    (Join-Path $kullaniciPath "YeniKullaniciTüketimVerileri.cs"),
    (Join-Path $kullaniciPath "Hakkimizda.cs")
)

foreach ($formPath in $formsToProcess) {
    if (Test-Path $formPath) {
        $content = Get-Content $formPath -Raw
        
        # Eğer Load event'i varsa ve FormStylingService yoksa ekle
        if ($content -match "_Load\(object sender, EventArgs e\)" -and -not ($content -match "FormStylingService\.ApplyModernTheme")) {
            # Load event'i bulup FormStylingService ekle
            $pattern = "(_Load\(object sender, EventArgs e\)\s*\{[\s\n]*)"
            $replacement = "`$1// Modern tasarımı uygula`n            FormStylingService.ApplyModernTheme(this);`n            `n            "
            
            $newContent = [regex]::Replace($content, $pattern, $replacement)
            
            # Dosyayı kaydet
            Set-Content -Path $formPath -Value $newContent -Encoding UTF8
            Write-Host "Güncellenmiş: $(Split-Path -Leaf $formPath)"
        }
    }
}

Write-Host "Tümü tamamlandı!"
