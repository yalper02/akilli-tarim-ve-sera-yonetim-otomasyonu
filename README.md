# Fırat Üniversitesi Dönem Projesi

## 1. Kapak
**Ad:** Yiğit Alper

**Soyad:** Ayhan

**Numara:** 250542014

**Proje Adı:** Akıllı Tarım ve Sera Yönetim Otomasyonu

## 2. Projenin Özeti ve Amacı
Bu proje, modern seralardaki ve tarım alanlarındaki çevresel koşulları izlemek ve yönetmek amacıyla geliştirilen bir dönem projesidir. Tarım süreçlerini dijitalleştirerek kaynak verimliliğini artırmak, hedef sıcaklık (`TargetTemperature`) takibini kolaylaştırmak, yapay zeka destekli öneriler sunmak ve sera kayıtlarını PDF olarak dışa aktarmak amacıyla tasarlanmıştır.

## 3. Kullanılan Teknolojiler
- **Geliştirme Ortamı & Dil:** Visual Studio, C#, .NET 8.0 (Windows Forms)
- **Arayüz Bileşenleri:** DevExpress WinForms Controls (`RibbonForm`, `RibbonControl`, `RibbonStatusBar`, `BarButtonItem`, `GridControl`, `GridView`, `TextEdit`, `SpinEdit`, `MemoEdit`, `PanelControl`, `LabelControl`, `SimpleButton`, `XtraMessageBox`)
- **Veritabanı & ORM:** SQLite ve Entity Framework Core (`AppDbContext`)
- **Yapay Zeka:** Google Gemini API (`GeminiAiService`, `HttpClient`), çoklu model fallback ve yerel ziraat analiz motoru (`GetOfflineAgronomicFallback`)
- **Raporlama:** DevExpress `GridControl.ExportToPdf` ile PDF dışa aktarım
- **Kurulum ve Paketleme:** Inno Setup (`SmartAgriSystem.iss`, sürüm `1.1`, `SmartAgriSystem_Setup.exe`)
- **Sürüm Kontrolü:** Git & GitHub

## 4. Veritabanı Tasarımı

### Tablolar ve İlişkiler
| Tablo Adı | Sınıf | Temel Alanlar | Foreign Key / İlişki Alanları |
| :--- | :--- | :--- | :--- |
| Greenhouses | `Greenhouse` | `Id` (PK), `Name`, `Location`, `TargetTemperature` | `Devices` (`ICollection<Device>`), `SensorLogs` (`ICollection<SensorLog>`) |
| Devices | `Device` | `Id` (PK), `DeviceName`, `IsActive` | `GreenhouseId` (FK -> Greenhouses.Id), `Greenhouse` |
| SensorLogs | `SensorLog` | `Id` (PK), `Temperature`, `Humidity`, `Timestap` | `GreenhouseId` (FK -> Greenhouses.Id), `Greenhouse` |
| Users | `User` | `Id` (PK), `Username`, `PasswordHash`, `Role` | Doğrudan 1:N bağ yok (bağımsız kullanıcı tablosu) |

**Greenhouses — Devices (1 : N Bire-Çok İlişki):** Bir serada birden fazla cihaz (`Device`) bulunabilir; her cihaz tek bir `Greenhouse` kaydına aittir (`Devices.GreenhouseId` -> `Greenhouses.Id`).

**Greenhouses — SensorLogs (1 : N Bire-Çok İlişki):** Bir seraya ait birden fazla sensör ölçüm kaydı (`SensorLog`) tutulabilir; her log kaydı bir `Greenhouse` ile ilişkilidir (`SensorLogs.GreenhouseId` -> `Greenhouses.Id`).

**Users (Bağımsız Varlık Tablosu):** Sistem kullanıcılarının (Yönetici, Operatör vb.) kimlik ve yetki bilgilerini tutar; `BaseEntity` kalıtımını diğer varlıklarla paylaşır.

**Silme Davranışı (DeleteBehavior):** Bir sera silindiğinde bağlı cihaz ve log kayıtlarının nasıl davranacağı EF Core `OnModelCreating` içinde `Cascade` veya `Restrict` ile belirlenebilir; sensör geçmişini korumak için `Restrict` (veya iş katmanında kontrollü silme) tercih edilebilir.

### ER Şeması
```text
+------------------------+         1          N       +-----------------------+
|      Greenhouses       |--------------------------->|        Devices        |
+------------------------+                            +-----------------------+
| PK Id (INTEGER)        |                            | PK Id (INTEGER)       |
|    Name (TEXT)         |                            | FK GreenhouseId (INT) |
|    Location (TEXT)     |                            |    DeviceName (TEXT)  |
|    TargetTemp... (REAL)|                            |    IsActive (INTEGER) |
|    [BaseEntity cols]   |                            |    [BaseEntity cols]  |
+------------------------+                            +-----------------------+
            |
            | 1
            |
            | N
+-----------------------+                            +-----------------------+
|      SensorLogs       |                            |         Users         |
+-----------------------+                            +-----------------------+
| PK Id (INTEGER)       |                            | PK Id (INTEGER)       |
| FK GreenhouseId (INT) |                            |    Username (TEXT)    |
|    Temperature (REAL) |                            |    PasswordHash (TEXT)|
|    Humidity (REAL)    |                            |    Role (TEXT)        |
|    Timestap (TEXT/DT) |                            |    [BaseEntity cols]  |
+-----------------------+                            +-----------------------+
```

## 5. Sınıf Yapısı ve Mimari

### Katmanlı Mimari
Uygulama; sorumlulukların ayrılması ilkesine göre arayüz, iş mantığı, veri erişimi ve varlık katmanları şeklinde kurgulanmıştır:

**Varlık Katmanı (SmartAgri.Entities):** Veritabanı tablolarına karşılık gelen domain modelleri (`BaseEntity`, `Greenhouse`, `Device`, `SensorLog`, `User`) ve aralarındaki navigasyon/ilişki tanımlarını barındırır.

**Veri Erişimi / Kalıcılık Katmanı (EF Core + SQLite):** `AppDbContext` ve SQLite sağlayıcısı üzerinden varlıkları kalıcı depolamaya aktarır; CRUD işlemlerinin veritabanı karşılığını sağlar.

**İş Mantığı ve Yapay Zeka Katmanı (SmartAgri.Business):** Sera yönetimi kurallarını ve işlemlerini yürüten `GreenhouseManager` ile asenkron `HttpClient` üzerinden Gemini API çağrıları, çoklu model geçişi ve çevrimdışı ziraat kural motoru (`GetOfflineAgronomicFallback`) sunan `GeminiAiService` sınıflarını içerir.

**Arayüz Katmanı (SmartAgri.UI):** `RibbonForm` türevi `DashBoardRibbonForm` sınıfında Designer (`InitializeComponent`) ile tanımlanan `RibbonControl` (`ribbon`, `ribbonStatusBar`, `bbiList`, `bbiAdd`, `bbiUpdate`, `bbiDelete`, `bbiAiAnalyze`, `bbiExportPdf`) ve çalışma zamanında `SetupComponents()` ile oluşturulan giriş/panel kontrollerini (`txtGreenhouseName`, `txtLocation`, `txtTargetTemp`, `gridControl1`, `gridView1`, `memoAiResult`, `lblSelectedGreenhouse`, sol hızlı erişim paneli) bir araya getirir.

### UML / Sınıf Yapısı Diyagramı
```text
+-----------------------------------+
|            BaseEntity             |
+-----------------------------------+
| + Id : int                        |
+-----------------------------------+
                  ^
                  | (Kalıtım / Inheritance)
    +-------------+-------------+-------------+-------------+---------------------------+
    |                           |                           |                           |
+---------------+       +---------------+       +---------------+       +---------------+
|  Greenhouse   |1    N |    Device     |       |   SensorLog   |       |     User      |
+---------------+------>+---------------+       +---------------+       +---------------+
| + Name        |       | + GreenhouseId|       | + GreenhouseId|       | + Username    |
| + Location    |       | + DeviceName  |       | + Temperature |       | + PasswordHash|
| + TargetTemp..|       | + IsActive    |       | + Humidity    |       | + Role        |
| + Devices     |       +---------------+       | + Timestap    |       +---------------+
| + SensorLogs  |                               +---------------+
+---------------+                                       ^
        |                                               |
        +----------------------- 1 : N -----------------+

+------------------------------------+           +-------------------------------------------------------+
|         GreenhouseManager          |           |          GeminiAiService                              |
+------------------------------------+           +-------------------------------------------------------+
| + GetAllGreenhouses() : List<...>  |           | - _apiKey : string                                    |
| + AddGreenhouse(Greenhouse) : bool |           | - _httpClient : HttpClient                            |
| + DeleteGreenhouse(int) : bool     |           | - models : string[]                                   |
| + UpdateGreenhouse(Greenhouse):bool|           | + GetGreenhouseAdviceAsync(Greenhouse) : Task<string> |
+------------------------------------+           | - GetOfflineAgronomicFallback(...) : string           |
        |                                        +-------------------------------------------------------+
        | (AppDbContext ile CRUD)                                 ^
        v                                                         |
+-----------------------------------+                             |
|           AppDbContext            |                             |
+-----------------------------------+                             |
| + Greenhouses : DbSet<Greenhouse> |                             |
| + Devices : DbSet<Device>         |                             |
| + SensorLogs : DbSet<SensorLog>   |                             |
| + Users : DbSet<User>             |                             |
+-----------------------------------+                             |
                                                                  |
        +---------------------------------------------------------+
        | (Kullanır / Calls)
+------------------------------------------+
|       DashBoardRibbonForm                |
+------------------------------------------+
| - _greenhouseManager : GreenhouseManager |
| - _aiService : GeminiAiService           |
| - _selectedGreenhouseId : int            |
| - _aiBarButton : BarButtonItem?          |
| - gridControl1 : GridControl             |
| - gridView1 : GridView                   |
| - txtGreenhouseName : TextEdit           |
| - txtLocation : TextEdit                 |
| - txtTargetTemp : SpinEdit               |
| - lblSelectedGreenhouse : LabelControl   |
| - memoAiResult : MemoEdit                |
| + simpleButton1_Click(...)               |
| + btnSave_Click(...)                     |
| + btnUpdate_Click(...)                   |
| + btnDelete_Click(...)                   |
| + btnAiAnalyze_Click(...) : async        |
| + btnExportPdf_Click(...)                |
| - SetupComponents()                      |
| - WireRibbonEvents()                     |
| - RefreshGrid()                          |
| - gridControl1_Click(...)                |
+------------------------------------------+
```

### Sınıf ve Bileşen Açıklamaları
**BaseEntity:** Tüm varlık sınıflarının ortak kimlik (`Id`) ve ortak meta alanlarını tek merkezde toplayan temel sınıftır.

**Greenhouse:** Seranın ad (`Name`), konum (`Location`) ve hedef sıcaklık (`TargetTemperature`) bilgilerini tutar; `Devices` ve `SensorLogs` koleksiyonları üzerinden bağlı cihaz ve ölçüm kayıtlarıyla bire-çok (1:N) ilişki kurar.

**Device:** Bir seraya (`GreenhouseId`) bağlı kontrol veya sensör cihazının adını (`DeviceName`) ve çalışma durumunu (`IsActive`) temsil eder.

**SensorLog:** İlgili seraya (`GreenhouseId`) ait sıcaklık (`Temperature`), nem (`Humidity`) ve ölçüm zamanı (`Timestap`) verilerini saklar.

**User:** Sistem kullanıcılarına ait `Username`, `PasswordHash` ve `Role` (Yönetici, Operatör vb.) alanlarını barındırır.

**GreenhouseManager:** Sera kayıtlarının eklenmesi, listelenmesi, güncellenmesi ve silinmesi gibi iş kurallarını ve CRUD akışını yönetir; arayüzü doğrudan veritabanı detaylarından izole eder.

**GeminiAiService:** `HttpClient` aracılığıyla Gemini modellerine asenkron istek atar; yanıt alınamaması veya yoğunluk/kota durumlarında yedek modellere geçer ve tüm uzak denemeler başarısız olursa `GetOfflineAgronomicFallback` ile yerel ziraat önerisi üretir.

**DashBoardRibbonForm:** `RibbonForm` tabanlı ana arayüzdür. `WireRibbonEvents()` ile `bbiList`, `bbiAdd`, `bbiUpdate`, `bbiDelete`, `bbiAiAnalyze` ve `bbiExportPdf` öğelerini sırasıyla `simpleButton1_Click`, `btnSave_Click`, `btnUpdate_Click`, `btnDelete_Click`, `btnAiAnalyze_Click` ve `btnExportPdf_Click` olaylarına bağlar; sol paneldeki hızlı erişim butonları da aynı işleyicileri kullanır.

### OOP Kavramlarının Kullanıldığı Yerler
**Sınıflar ve Nesneler:** `Greenhouse`, `Device`, `SensorLog`, `User`, `GreenhouseManager`, `GeminiAiService` ve `DashBoardRibbonForm` sınıfları tanımlanmış, çalışma zamanında nesneler üzerinden yönetilmiştir.

**Kalıtım (Inheritance):** Varlık sınıfları `BaseEntity` sınıfından; `DashBoardRibbonForm` ise DevExpress `RibbonForm` sınıfından türetilmiştir.

**Kapsülleme (Encapsulation):** `_greenhouseManager`, `_aiService`, `_selectedGreenhouseId` ve `_aiBarButton` gibi alanlar `private`/`readonly` olarak tanımlanmış; `gridView1.OptionsBehavior.Editable = false` ve `memoAiResult.Properties.ReadOnly = true` ile doğrudan kontrol müdahalesi sınırlandırılmıştır.

**Koleksiyonlar ve Generic Yapılar:** `Greenhouse` içinde `ICollection<Device>` ve `ICollection<SensorLog>` koleksiyonları; asenkron analiz akışında `Task<string>` kullanılmıştır.

**Çok Biçimlilik (Polymorphism) / Soyutlama:** `BaseEntity` üzerinden ortak temel tip davranışı sağlanırken, `GeminiAiService` tarafında bulut yanıtı ile `GetOfflineAgronomicFallback` motorunun aynı analiz akışında farklı stratejilerle sonuç üretmesi esnek tasarım yaklaşımını destekler.

**İstisna Yönetimi (try/catch) ve Katmanlı Ayrım:** Listeleme, ekleme, güncelleme, silme, AI analizi ve PDF dışa aktarma metotlarında `try/catch` blokları ve `XtraMessageBox` uyarıları kullanılarak kullanıcı hataları ve çalışma zamanı istisnaları kontrollü biçimde yönetilir.

## 6. Ekran Görüntüleri ile Uygulamanın Tanıtımı

### 6.1. Ana Ekran ve Sera Listeleme (GridControl)
Uygulama açıldığında başlığı `"Akıllı Tarım ve Sera Yönetim Otomasyonu - Dashboard"` olan, tam ekran (`WindowState = FormWindowState.Maximized`) `DashBoardRibbonForm` görüntülenir. Üst şeritte `Seralar` sekmesi altında **Sera İşlemleri** (`bbiList`, `bbiAdd`, `bbiUpdate`, `bbiDelete`) ve **Analiz ve Rapor** (`bbiAiAnalyze`, `bbiExportPdf`) grupları; sol dikey panelde hızlı erişim butonları; üst giriş şeridinde `txtGreenhouseName`, `txtLocation` ve `-10` ile `60` arası (`0.5` adım) `txtTargetTemp` (`SpinEdit`); ortada `gridControl1` (`gridView1`); sağda ise `memoAiResult` ve `lblSelectedGreenhouse` yer alır. `simpleButton1_Click` çalıştırıldığında veritabanı boşsa test amaçlı `"A Blok Otomatik Sera"` (`"Merkez Kampüs"`) kaydı eklenip tablo yenilenir.

![Ana Ekran](docs/screenshots/01-ana-ekran.png)
![Seraları Listeleme](docs/screenshots/02-seraları-listeleme.png)

### 6.2. CRUD İşlemleri (Ekleme, Güncelleme, Silme) ve PDF Rapor
`btnSave_Click` sera adı ve konum doğrulamasından sonra `TargetTemperature` değeriyle kayıt ekler; `gridControl1_Click` seçili satırı giriş alanlarına ve `lblSelectedGreenhouse` etiketine taşır; `btnUpdate_Click` onay mesajı sonrası kaydı günceller; `btnDelete_Click` `XtraMessageBox` onayıyla siler. `btnExportPdf_Click` ise `SaveFileDialog` ile `Sera_Raporu.pdf` olarak `gridControl1.ExportToPdf` üzerinden dışa aktarım yapar.

![Seraları Ekleme](docs/screenshots/03-seraları-ekleme.png)
![Seraları Güncelleme](docs/screenshots/04-seraları-güncelleme.png)
![Seraları Silme](docs/screenshots/05-seraları-silme.png)

### 6.3. Yapay Zeka (Gemini AI) ile Sera Analizi
Tablodan bir sera seçilip `btnAiAnalyze_Click` tetiklendiğinde `_aiBarButton` geçici olarak pasif hale getirilir, `memoAiResult` içinde bekleme mesajı gösterilir ve `await _aiService.GetGreenhouseAdviceAsync(selected)` sonucu ekrana yazdırılır; `finally` bloğunda buton tekrar aktif edilir.

![Yapay Zeka Önerisi](docs/screenshots/06-yapay-zeka-önerisi.png)

### 6.4. Çoklu Model Geçişi ve Çevrimdışı / Yedek Ziraat Analiz Motoru
Uzak model servisinde yoğunluk, ağ kesintisi veya API anahtarı eksikliği durumunda sistem yedek modellere geçer ya da `GetOfflineAgronomicFallback` ile yerel kural tabanlı öneri üretir.

![Çevrimdışı Yedek (Fallback) Motoru](docs/screenshots/07-çevrimdışı-yedek-motoru.png)

## 7. Kurulum, Dağıtım ve Karşılaşılan Zorluklar

### 7.1. Inno Setup ile Kurulum Paketi (v1.1)
`SmartAgriSystem.iss` üzerinde sürüm `1.1`, çıktı dosyası `Output\SmartAgriSystem_Setup.exe` olarak yapılandırılmıştır. Kurulum dosyası depo boyutunu korumak için `.gitignore` kapsamında `Output/` altında tutulur.

### 7.2. SQLite Dosya Erişimi ve Yazma İzni (`SQLite Error 14`)
**Karşılaşılan Zorluk:** Uygulama `C:\Program Files\SmartAgriSystem` altına kurulduğunda normal kullanıcı yetkisiyle SQLite veritabanı açılışında `SQLite Error 14: 'unable to open database file'` hatası gözlemlenmiştir.

**Çözüm:** Kurulum paketinde `PrivilegesRequired=lowest` seçeneğinin değerlendirilmesi ve veritabanı yolunun kullanıcıya ait yazılabilir dizine (`LocalApplicationData`) taşınması planlanmıştır.

### 7.3. Katmanlı Mimari, API Güvenliği ve Dokümantasyon Senkronizasyonu
Proje `SmartAgri.Entities`, `DataAccess`, `SmartAgri.Business` ve `SmartAgri.UI` katmanlarına ayrılmış; `README.md`, ekran görüntüleri ve `main` dalı birlikte güncel tutulmuştur.

## 8. Sonuç, GitHub Repo Bağlantısı ve Kaynaklar

### 8.1. Sonuç ve Değerlendirme
Akıllı Tarım ve Sera Yönetim Otomasyonu (`SmartAgriSystem`), `.NET 8.0`, DevExpress `RibbonForm` arayüzü, SQLite/EF Core, PDF dışa aktarım ve çoklu model/çevrimdışı fallback destekli Gemini AI entegrasyonu ile tamamlanmıştır. İlerleyen sürümlerde `SensorLog` ve `Device` ekranlarının entegrasyonu ile veritabanı yolunun `LocalApplicationData` üzerinde sabitlenmesi hedeflenmektedir.

### 8.2. GitHub Repo Bağlantısı
**Proje Deposu (main dalı):**
https://github.com/yalper02/akilli-tarim-ve-sera-yonetim-otomasyonu

### 8.3. Kaynaklar
- Microsoft .NET ve C# Dokümantasyonu (Windows Forms, `HttpClient`, `Task<T>`, Asenkron Programlama)
- Entity Framework Core Dokümantasyonu (SQLite Sağlayıcısı, Varlık İlişkileri ve `AppDbContext`)
- DevExpress WinForms Dokümantasyonu (`RibbonForm`, `RibbonControl`, `GridControl` / `GridView`, `SpinEdit`, `MemoEdit`, `XtraMessageBox`)
- Google Gemini API Dokümantasyonu (`generateContent` Uç Noktası ve Ortam Değişkeni Yönetimi)
- Inno Setup Dokümantasyonu (Kurulum Betikleri, Dizin ve Yetki Ayarları)
- Git ve GitHub Sürüm Kontrolü Dokümantasyonu