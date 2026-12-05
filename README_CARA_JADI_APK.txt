=========================================================================
3 KINGDOMS ONLINE (3KO) - FULL UNITY PROJECT + OTOMATIS BUILD APK
=========================================================================

Paket ini adalah PROYEK UNITY LENGKAP (sudah termasuk ProjectSettings,
Packages, Assets, 1-Klik Builder, dan Workflow Cloud GitHub Actions).

PILIH SALAH SATU CARA UNTUK MENGHASILKAN FILE .APK NATIVE:

-------------------------------------------------------------------------
CARA A: BUILD APK DI PC / LAPTOP (PALING CEPAT - 2 KLIK DI UNITY)
-------------------------------------------------------------------------
1. Instal Unity Hub + Unity 2022.3 LTS (centang Android Build Support).
2. Ekstrak ZIP ini, lalu di Unity Hub klik "Open -> Add project from disk"
   dan pilih folder "3KO_Native_Unity_FullProject".
3. Setelah Unity terbuka, klik menu atas:
   - "3KO Tools -> 1. Bangun Scene 3K Online Otomatis"
   - "3KO Tools -> 2. Build APK Android Langsung"
4. Pilih lokasi simpan -> file "3KO_Native_Android.apk" langsung jadi!
   Pindahkan ke HP Android & install.

-------------------------------------------------------------------------
CARA B: BUILD APK DI CLOUD GRATIS VIA GITHUB (TIDAK PERLU PC KUAT!)
-------------------------------------------------------------------------
Jika laptop tidak kuat instal Unity (atau hanya pegang HP Android):
1. Buat repository baru di GitHub.com (gratis).
2. Upload seluruh isi folder "3KO_Native_Unity_FullProject" ke repo tersebut
   (pastikan folder ".github/workflows/build-android-apk.yml" ikut terupload).
3. Di menu Repo GitHub -> Settings -> Secrets and variables -> Actions,
   tambahkan lisensi Unity Personal gratis (UNITY_LICENSE, UNITY_EMAIL,
   UNITY_PASSWORD sesuai panduan game.ci/docs/github/activation).
4. Buka tab "Actions" -> pilih "Build 3KO Native Android APK" -> klik "Run workflow".
5. Tunggu ~8 menit, lalu unduh file "3KO_Native_Android_APK" (isi file .apk asli)
   langsung ke HP Android Anda dan install!
