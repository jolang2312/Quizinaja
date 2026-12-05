# QuizinAja

Aplikasi desktop kuis interaktif berbasis C# WinForms & Entity Framework 6 dengan fitur pembuatan kuis, kode ruang kuis, pengerjaan soal, dan laporan hasil peserta.

## Fitur Utama
- **Manajemen Kuis & Soal:** Membuat kuis baru beserta bank pertanyaan dan kode kuis unik.
- **Mode Pengerjaan Kuis:** Peserta dapat bergabung dengan kode kuis dan menjawab soal secara interaktif.
- **Laporan Hasil Kuis:** Rekapitulasi jawaban dan skor peserta melalui QuizReport.

## Tech Stack
- **Bahasa & Framework:** C#, .NET Framework WinForms
- **Database / Backend:** SQL Server, Entity Framework 6 (Database First / EDMX)
- **Autentikasi & Tools:** Visual Studio, WinForms UserControls

## Struktur Projek
```text
Quizinaja/
├── Form1.cs / MainForm.cs      # Login & dashboard utama
├── AddQuizForm.cs / quizForm.cs# Pembuatan & pengerjaan kuis
├── QuizReport.cs               # Laporan hasil kuis
├── Model1.edmx                 # Entitas EF6 (Quiz, Question, Participant, User)
├── App.config                  # Konfigurasi koneksi database
└── QuizinAja.csproj
```

## Cara Menjalankan / Build
1. Buka file `.sln` / `.slnx` atau `.csproj` menggunakan **Visual Studio** (dengan workload *.NET Desktop Development*).
2. Jika projek terhubung ke SQL Server, siapkan database lokal dan sesuaikan connection string di `App.config` atau kelas koneksi.
3. Jalankan **Restore NuGet Packages** jika diperlukan, lalu tekan **F5** atau klik **Start** untuk mem-build dan menjalankan aplikasi.
