# YMH219 - Key Event Logger

Nesne Tabanlı Programlama (YMH219) dersi kapsamında geliştirilen, klavye olaylarını (`KeyDown`, `KeyPress`, `KeyUp`) yakalayıp listeleyen ve isteğe bağlı olarak `.txt` dosyasına aktaran Windows Forms uygulaması.

## Özellikler
- Form düzeyinde `KeyPreview = true` ile tuş basma/bırakma ve karakter olaylarını yakalama
- Zaman damgası, olay tipi, `KeyCode`, `KeyValue` ve `KeyChar` bilgilerini `KeyEventRecord` modeliyle listeleme
- Tek tıkla olay listesini temizleme (`btnClear`) ve UTF-8 `.txt` dosyası olarak dışa aktarma (`btnExport`)

## Kullanılan Teknolojiler
- **Dil:** C#
- **Çerçeve:** .NET / Windows Forms
- **IDE:** Visual Studio

## Ekran Görüntüleri

### Klavye Olaylarının Listelenmesi
![Klavye Olaylarının Listelenmesi](screenshots/events-list.png)

### TXT Olarak Dışa Aktarma
![TXT Olarak Dışa Aktarma](screenshots/export-txt.png)

## Kurulum ve Çalıştırma
1. Depoyu bilgisayarına klonla:
   ```bash
   git clone https://github.com/yalper02/YMH219-KeyLogger.git

## Öğrenci Bilgileri
* **Ad Soyad:** Yiğit Alper Ayhan
* **Öğrenci Numarası:** 250542014