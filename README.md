# ⚡ WinHizliMenu - Windows 11 Hızlı Menü & Başlatıcı

Windows 11 için geliştirilmiş, Fluent Dark temalı, Görev Çubuğuna doğrudan entegre olan gelişmiş kategori menüsü ve Spotlight tipi arama başlatıcısı.

<p align="center">
  <img src="assets/screenshot.png" alt="Windows 11 Hızlı Menü ve Spotlight Arama" width="460" />
</p>

---

## ✨ Öne Çıkan Özellikler

- 🔍 **Spotlight Arama Çubuğu & Yönetici Başlatıcı:**
  - Tek tıkla veya Enter ile anında program başlatma.
  - **⚡ Sağ Tık Yönetici Olarak Çalıştır:** Arama sonuçlarındaki herhangi bir uygulamaya (`cmd`, PowerShell, `.exe`, `.lnk`, `.msc`, `.cpl` vb.) sağ tıklayarak doğrudan Yönetici (Administrator) yetkileriyle başlatabilme.
  - **⌨️ Hızlı Kısayol:** `Ctrl + Shift + Enter` veya `Apps` tuşuyla anında yönetici çalıştırma desteği.
  - Sağ tık menüsünde *Yönetici Olarak Çalıştır*, *Normal Çalıştır*, *Dosya Konumunu Aç* ve *Hedef Yolu Kopyala* seçenekleri.
  - Hızlı klavye navigasyonu (Yukarı/Aşağı oklar, Enter, Esc).
  - F1 ile Klasik Kategori Menüsüne, F2 ile Düzenle/Ayarlar ekranına geçiş.
  - Fareyle gezinirken otomatik vurgulama ve el imleci desteği.

- 📁 **Hiyerarşik Kategori Menüsü:**
  - Windows 11 Fluent Dark tasarım diliyle pürüzsüz koyu tema.
  - Sürükle-bırak veya ayarlar ekranından kategori ve kısayol yönetimi.
  - Akıllı fare algılama, menüden çıkıldığında gecikmeli otomatik kapanma.

- 📌 **Temiz Masaüstü & Görev Çubuğu Entegrasyonu:**
  - Masaüstünü gereksiz kısayollarla doldurmaz; doğrudan Görev Çubuğuna (Taskbar) sabitlenir.
  - İstenilen kategoriler tek tıkla doğrudan görev çubuğuna özel ikonlarıyla eklenebilir.

- ⌨️ **Global Klavye Kısayolu (Hotkey):**
  - Özelleştirilebilir tuş kombinasyonu (Varsayılan: `Ctrl + Shift + Q`).
  - Arka planda minimum RAM (<15MB) tüketen bağımsız hafif sistem tepsisi (Tray) servisi.

- 🎨 **İkon & Kategori Yöneticisi:**
  - Dahili **Windows 11 Dark Studio** yönetim ekranı.
  - EXE, LNK, ICO ve internet kısayollarından otomatik yüksek çözünürlüklü ikon çıkarma.
  - Tek tıkla tüm menüyü ZIP olarak yedekleme ve geri yükleme.

- 🛡️ **Geniş Uygulama & Sistem Uyumluluğu:**
  - Windows Store / UWP / MSIX paketleri (WhatsApp vb.).
  - Microsoft Yönetim Konsolu (`.msc` - Hizmetler, Aygıt Yöneticisi vb.).
  - Denetim Masası eklentileri (`.cpl`) ve Windows 11 Ayarlar (`ms-settings:`).
  - Özel kabuk klasörleri (`shell:::{...}` - Aygıtlar ve Yazıcılar vb.).
  - Windows 11 Smart App Control / WDAC güvenlik ilkeleriyle tam uyumlu mimari.

---

## 🚀 Kurulum ve Çalıştırma

Projeyi derlemek ve bilgisayarınıza kurmak için harici bir IDE yüklemenize gerek yoktur.

1. Depoyu klonlayın veya ZIP olarak indirin:
   ```bash
   git clone https://github.com/azkin16/WindowsHizliMenu.git
   ```
2. Klasör içindeki **`DerleVeKur.bat`** dosyasına çift tıklayın (veya PowerShell ile `DerleVeKur.ps1` betiğini çalıştırın).
3. Betik kaynak kodu otomatik derleyecek, görev çubuğu kısayollarını hazırlayacak ve arka plan kısayol servisini başlatacaktır.

---

## 🛠️ Proje Mimarisi

- **`KaynakKod.cs`**: Tüm menü, arama motoru, Win32 API çağrıları, ikon dönüştürücü ve ayarlar formunu içeren tek parça, modüler C# kaynak kodu.
- **`DerleVeKur.ps1`**: Windows SDK / Roslyn C# derleyicisini bularak derleme, kısayol oluşturma ve başlatma adımlarını otomatikleştiren PowerShell betiği.
- **`DerleVeKur.bat`**: PowerShell betiğini tek tıkla çalıştıran başlatıcı dosya.
- **`HizliMenu.vbs`**: Konsol penceresi yanıp sönmesini engelleyen sessiz arka plan başlatıcısı.

---

## 📄 Lisans

Bu proje [MIT Lisansı](LICENSE) ile lisanslanmıştır.
