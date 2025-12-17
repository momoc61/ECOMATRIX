@echo off
REM Tüm formları otomatik olarak tasarım sistemiyle güncelle

setlocal enabledelayedexpansion

REM Admin klasöründeki formları işle
cd "c:\Users\ilker\OneDrive\Masaüstü\ECOMATRIX(2.12.2025)\görsel\ECOMATRIX\ECOMATRIX\Admin"

for /r %%F in (*.cs) do (
    if not "%%~nxF"=="AdminDashboard.cs" (
        if not "%%~nxF"=="AdminRaporlastirma.cs" (
            if not "%%~nxF"=="Emisyonlar.cs" (
                if not "%%~nxF"=="AtıkVerileri.cs" (
                    if not "%%~nxF"=="TuketimVerileri.cs" (
                        if not "%%~nxF"=="KullaniciListesi.cs" (
                            if not "%%~nxF"=="AdminRaporlama.cs" (
                                if not "%%~nxF"=="Bildirimler.cs" (
                                    if not "%%~nxF"=="AdminOnayKuyrugu.cs" (
                                        if not "%%~nxF"=="AdminMakineVerileri.cs" (
                                            if not "%%~nxF"=="KullaniciProfil.cs" (
                                                if not "%%~nxF"=="LogKayitlari.cs" (
                                                    if not "%%~nxF"=="TedarkiciYonetim.cs" (
                                                        if not "%%~nxF"=="KullaniciProfilDuzenleme.cs" (
                                                            echo Processing: %%F
                                                        )
                                                    )
                                                )
                                            )
                                        )
                                    )
                                )
                            )
                        )
                    )
                )
            )
        )
    )
)

endlocal
pause
