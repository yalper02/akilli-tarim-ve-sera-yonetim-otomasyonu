# Fırat Üniversitesi Dönem Projesi

## 1. Kapak
**Ad:** Yiğit Alper

**Soyad:** Ayhan

**Numara:** 250542014

**Proje Adı:** Akıllı Tarım ve Sera Yönetim Otomasyonu

## 2. Projenin Özeti ve Amacı 
Bu proje, modern seralardaki ve tarım alanlarındaki çevresel koşulları izlemek ve otomatize etmek amacıyla geliştirilen bir dönem projesidir. Tarım süreçlerini dijitalleştirerek kaynak verimliliğini artırmak, sera içi iklimlendirme ve sulama süreçlerini optimize etmek.

## 3. Kullanılan Teknolojiler
- **Geliştirme Ortamı & Dil:** Visual Studio, C#, .NET (Windows Forms)
- **Arayüz Bileşenleri:** DevExpress WinForms Controls
- **Veritabanı & ORM:** SQLite ve Entity Framework Core
- **Yapay Zeka:** Google Gemini API (`HttpClient`), çoklu model fallback ve yerel ziraat analiz motoru
- **Sürüm Kontrolü:** Git & GitHub

## 4. Veritabanı Tasarımı

### Tablolar ve İlişkiler
| Tablo Adı | Sınıf | Temel Alanlar | Foreign Key / İlişki Alanları |
| :--- | :--- | :--- | :--- |
| Greenhouses | `Greenhouse` | `Id` (PK), `Name`, `Location`, `TargetTemperature` | `Devices` (`ICollection<Device>`), `SensorLogs` (`ICollection<SensorLog>`) |
| Devices | `Device` | `Id` (PK), `DeviceName`, `IsActive` | `GreenhouseId` (FK -> Greenhouses.Id), `Greenhouse` |
| SensorLogs | `SensorLog` | `Id` (PK), `Temperature`, `Humidity`, `Timestap` | `GreenhouseId` (FK -> Greenhouses.Id), `Greenhouse` |
| Users | `User` | `Id` (PK), `Username`, `PasswordHash`, `Role` | Doğrudan 1:N bağ yok (bağımsız kullanıcı tablosu) |

**Greenhouses — Devices (1 : N Bire-Çok İlişki):** Bir serada birden fazla cihaz (Device) bulunabilir; her cihaz tek bir Greenhouse kaydına aittir (Devices.GreenhouseId -> Greenhouses.Id).

**Greenhouses — SensorLogs (1 : N Bire-Çok İlişki):** Bir seraya ait birden fazla sensör ölçüm kaydı (SensorLog) tutulabilir; her log kaydı bir Greenhouse ile ilişkilidir (SensorLogs.GreenhouseId -> Greenhouses.Id).

**Users (Bağımsız Varlık Tablosu):** Sistem kullanıcılarının (Yönetici, Operatör vb.) kimlik ve yetki bilgilerini tutar; BaseEntity kalıtımını diğer varlıklarla paylaşır.

**Silme Davranışı (DeleteBehavior):** Bir sera silindiğinde bağlı cihaz ve log kayıtlarının nasıl davranacağı EF Core OnModelCreating içinde Cascade veya Restrict ile belirlenebilir; sensör geçmişini korumak istersen Restrict (veya iş katmanında kontrollü silme) tercih edilebilir.

### ER Şeması
```text
+-----------------------+         1          N         +-----------------------+
|      Greenhouses      |--------------------------->|        Devices        |
+-----------------------+                            +-----------------------+
| PK Id (INTEGER)       |                            | PK Id (INTEGER)       |
|    Name (TEXT)        |                            | FK GreenhouseId (INT) |
|    Location (TEXT)    |                            |    DeviceName (TEXT)  |
|    TargetTemp... (REAL)|                            |    IsActive (INTEGER) |
|    [BaseEntity cols]  |                            |    [BaseEntity cols]  |
+-----------------------+                            +-----------------------+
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
|    [BaseEntity cols]  |                            +-----------------------+
+-----------------------+
```

## 5. Sınıf Yapısı ve Mimari

### Katmanlı Mimari
Uygulama; sorumlulukların ayrılması ilkesine göre arayüz, iş mantığı, veri erişimi ve varlık katmanları şeklinde kurgulanmıştır:

**Varlık Katmanı (SmartAgri.Entities):** Veritabanı tablolarına karşılık gelen domain modelleri (BaseEntity, Greenhouse, Device, SensorLog, User) ve aralarındaki navigasyon/ilişki tanımlarını barındırır.

**Veri Erişimi / Kalıcılık Katmanı (EF Core + SQLite):** DbContext ve SQLite sağlayıcısı üzerinden varlıkları kalıcı depolamaya aktarır; CRUD işlemlerinin veritabanı karşılığını sağlar.

**İş Mantığı ve Yapay Zeka Katmanı (Business):** Sera yönetimi kurallarını ve işlemlerini yürüten GreenhouseManager ile asenkron HttpClient üzerinden Gemini API çağrıları, çoklu model geçişi ve çevrimdışı ziraat kural motoru (GetOfflineAgronomicFallback) sunan GeminiAiService sınıflarını içerir.

**Arayüz Katmanı (UI):** DevExpress WinForms kontrolleri (GridControl, MemoEdit vb.) ile kullanıcı etkileşimini yöneten MainForm yapısını barındırır; iş katmanını çağırır ve kullanıcıya anlaşılır geri bildirim/uyarı mesajları sunar.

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

+-----------------------------------+           +-----------------------------------+
|         GreenhouseManager         |           |          GeminiAiService          |
+-----------------------------------+           +-----------------------------------+
| + GetAllGreenhouses() : List<...> |           | - _apiKey : string                |
| + AddGreenhouse(Greenhouse) : bool|           | - _httpClient : HttpClient        |
| + DeleteGreenhouse(int) : bool    |           | - models : string[]               |
| + UpdateGreenhouse(Greenhouse):bool|           | + GetGreenhouseAdviceAsync(Greenhouse) : Task<string> |
+-----------------------------------+           | - GetOfflineAgronomicFallback(...) : string |
        |                                       +-----------------------------------+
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
+-----------------------------------+
|             MainForm              |
+-----------------------------------+
| - _greenhouseManager : GreenhouseManager |
| - _aiService : GeminiAiService    |
| - _selectedGreenhouseId : int     |
| - gridControl1 : GridControl      |
| - gridView1 : GridView            |
| - memoAiResult : MemoEdit         |
| + simpleButton1_Click(...)        |
| + btnSave_Click(...)              |
| + btnUpdate_Click(...)            |
| + btnDelete_Click(...)            |
| + btnAiAnalyze_Click(...) : async |
| - SetupComponents()               |
+-----------------------------------+
```

### Sınıf Açıklamaları
**BaseEntity:** Tüm varlık sınıflarının ortak kimlik (Id) ve ortak meta alanlarını tek merkezde toplayan temel sınıftır.

**Greenhouse:** Seranın ad (Name), konum (Location) ve hedef sıcaklık (TargetTemperature) bilgilerini tutar; Devices ve SensorLogs koleksiyonları üzerinden bağlı cihaz ve ölçüm kayıtlarıyla bire-çok (1:N) ilişki kurar.

**Device:** Bir seraya (GreenhouseId) bağlı kontrol veya sensör cihazının adını (DeviceName) ve çalışma durumunu (IsActive) temsil eder.

**SensorLog:** İlgili seraya (GreenhouseId) ait sıcaklık (Temperature), nem (Humidity) ve ölçüm zamanı (Timestap) verilerini saklar.

**User:** Sistem kullanıcılarına ait Username, PasswordHash ve Role (Yönetici, Operatör vb.) alanlarını barındırır.

**GreenhouseManager:** Sera kayıtlarının eklenmesi, listelenmesi, güncellenmesi ve silinmesi gibi iş kurallarını ve CRUD akışını yönetir; arayüzü doğrudan veritabanı detaylarından izole eder.

**GeminiAiService:** GEMINI_API_KEY ortam değişkenini okuyarak HttpClient aracılığıyla Gemini modellerine istek atar; yanıt alınamaması veya 503/429 gibi durumlarda sıradaki modele geçer ve tüm uzak denemeler başarısız olursa GetOfflineAgronomicFallback ile yerel ziraat önerisi üretir.

**MainForm:** DevExpress bileşenleri üzerinden verileri listeler, kullanıcı girdilerini doğrular, GreenhouseManager ve GeminiAiService çağrılarını yönetir ve olası hataları try/catch bloklarıyla yakalayarak kullanıcıya anlamlı mesajlar gösterir.

### OOP Kavramlarının Kullanıldığı Yerler
**Sınıflar ve Nesneler:** Greenhouse, Device, SensorLog, User, GreenhouseManager, GeminiAiService ve MainForm gibi gerçek dünya ve sistem kavramlarını temsil eden sınıflar tanımlanmış, çalışma zamanında nesneler üzerinden yönetilmiştir.

**Kalıtım (Inheritance):** Greenhouse, Device, SensorLog ve User sınıfları BaseEntity sınıfından türetilerek ortak özelliklerin tekrarı önlenmiştir.

**Kapsülleme (Encapsulation):** Varlık sınıflarında özellikler (get/set) ve navigasyon alanları tanımlanmış; servis ve yöneticilerde iç bağımlılıklar/alanlar (private / kapsüllenmiş yapı) dış müdahalelere karşı korunmuş ve veri erişimi/iş kuralları ilgili sınıflar içinde toplanmıştır.

**Koleksiyonlar ve Generic Yapılar:** Greenhouse içinde ICollection<Device> ve ICollection<SensorLog> gibi generic koleksiyonlarla ilişkili kayıtlar yönetilmiş; servis katmanında model listeleri (string[] / generic koleksiyonlar) ve asenkron Task<T> yapıları kullanılmıştır.

**Çok Biçimlilik (Polymorphism) / Soyutlama & Arayüz Kullanımı:** BaseEntity üzerinden ortak temel tip davranışı sağlanırken, yapay zeka analizinde bulut servisi yanıtı ile yerel ziraat fallback motorunun aynı analiz akışı içinde farklı stratejilerle sonuç üretmesi çok biçimli/esnek tasarım yaklaşımını destekler (projende IRepository veya IAiService gibi arayüz/soyut sınıf tanımladıysan burada ayrıca belirtip örnekleyebilirsin).

**İstisna Yönetimi (try/catch) ve Katmanlı Ayrım:** Ağ kesintisi, API yanıt hataları, geçersiz kullanıcı girdileri veya veritabanı hataları try/catch blokları ve kontrollü fallback akışıyla yakalanarak uygulamanın çökmesi engellenmiş; arayüz, iş mantığı ve veri katmanları birbirinden ayrılmıştır.

## 6. Ekran Görüntüleri ile Uygulamanın Tanıtımı

### 6.1. Ana Ekran ve Sera Listeleme (GridControl)
Uygulama başlatıldığında DevExpress XtraForm tabanlı ana pencere açılır. Üst panelde listeleme, ekleme, silme, güncelleme ve yapay zeka analiz butonları ile sera adı/konum giriş alanları; sol-orta alanda sera kayıtlarını gösteren GridControl (GridView); sağ alanda ise analiz sonuçlarını gösteren MemoEdit bileşeni yer alır. Seraları Listele butonuna tıklandığında veritabanındaki sera kayıtları çekilir (kayıt yoksa test amaçlı varsayılan sera eklenerek listelenir) ve tabloya aktarılır.

![Ana Ekran](docs/screenshots/01-ana-ekran.png)
![Seraları Listeleme](docs/screenshots/02-seraları-listeleme.png)

### 6.2. CRUD İşlemleri (Ekleme, Güncelleme ve Silme) ve Doğrulama
Kullanıcı, sera adı ve konum alanlarını doldurup Sera Ekle ile yeni sera kaydı oluşturabilir; tablodan seçtiği kaydı Sera Güncelle ile düzenleyebilir veya Sera Sil ile onay penceresi üzerinden silebilir. Boş alan bırakılması veya kayıt seçilmeden işlem yapılması gibi durumlarda kullanıcıya XtraMessageBox ile anlamlı uyarı mesajları gösterilir ve işlemler try/catch blokları ile güvenli biçimde yönetilir.

![Seraları Ekleme](docs/screenshots/03-seraları-ekleme.png)
![Seraları Güncelleme](docs/screenshots/04-seraları-güncelleme.png)
![Seraları Silme](docs/screenshots/05-seraları-silme.png)

### 6.3. Yapay Zeka (Gemini AI) ile Sera Analizi
Tablodan bir sera seçilip AI ile Analiz Et butonuna basıldığında buton geçici olarak pasif hale getirilir, MemoEdit alanında bekleme bilgisi gösterilir ve seçilen seranın adı, konumu ve hedef sıcaklığına göre asenkron olarak bakım, sulama ve iklimlendirme önerileri üretilir.

![Yapay Zeka Önerisi](docs/screenshots/06-yapay-zeka-önerisi.png)

### 6.4. Çoklu Model Geçişi ve Çevrimdışı / Yedek Ziraat Analiz Motoru
Uzak model servisinde yoğunluk (503 / 429), ağ kesintisi veya API anahtarı eksikliği gibi durumlarda sistem hata verip kapanmak yerine yedek modellere geçer ya da yerel kural tabanlı ziraat analiz motorunu (GetOfflineAgronomicFallback) devreye alarak hedef sıcaklığa göre kural bazlı öneriler üretir.

![Çevrimdışı Yedek (Fallback) Motoru](docs/screenshots/07-çevrimdışı-yedek-motoru.png)

## 7. Karşılaşılan zorluklar ve çözümler
Geliştirme, veritabanı entegrasyonu, yapay zeka servisi bağlama ve arayüz tasarımı aşamalarında karşılaşılan başlıca sorunlar ve uygulanan çözümler aşağıda özetlenmiştir.

### 7.1. Katmanlı Mimari ve Sorumluluk Ayrımının Kurulması
**Karşılaşılan Zorluk:** Arayüz (MainForm), iş kuralları (GreenhouseManager), yapay zeka servisi (GeminiAiService) ve veri erişimi (AppDbContext + SmartAgri.Entities) tek bir yerde toplandığında kodun okunması, test edilmesi ve güncellenmesi zorlaşabilmektedir.

**Çözüm:** Proje Entities, DataAccess, Business ve UI katmanlarına ayrıldı. CRUD işlemleri ve doğrulamalar GreenhouseManager içinde, AI çağrıları GeminiAiService içinde, arayüz etkileşimleri ise MainForm içinde izole edildi.

### 7.2. SQLite ve Entity Framework Core ile İlişkisel Veri Modeli
**Karşılaşılan Zorluk:** Kurulum gerektirmeyen hafif bir ilişkisel veritabanı üzerinde BaseEntity kalıtımı ve Greenhouse ile Device / SensorLog arasındaki bire-çok (1:N) ilişkilerin ve foreign key bağlarının tutarlı biçimde yönetilmesi gerekiyordu.

**Çözüm:** Ortak alanlar BaseEntity sınıfında toplandı; navigasyon özellikleri ve GreenhouseId yabancı anahtarları tanımlanarak SQLite ve Entity Framework Core (AppDbContext) üzerinden veri kalıcılığı sağlandı.

### 7.3. Harici AI API Çağrılarında Ağ Hataları, Kota/Yoğunluk ve Çevrimdışı Çalışma
**Karşılaşılan Zorluk:** Harici yapay zeka servisine yapılan HttpClient isteklerinde API anahtarının tanımlı olmaması, internet kesintisi veya 503 / 429 gibi yoğunluk/kota durumlarında uygulamanın hata vermesi ya da yanıtsız kalması riski vardı.

**Çözüm:** GeminiAiService içinde çoklu model geçişi (gemini-3.8-flash, gemini-3.8-flash-lite, gemini-3.8-pro) kurgulandı; uzak çağrıların başarısız olduğu veya anahtar bulunmadığı senaryolarda ise GetOfflineAgronomicFallback ile hedef sıcaklığa (< 18°C, 18–26°C, > 26°C) göre çalışan çevrimdışı ziraat analiz motoru devreye alındı.

### 7.4. API Anahtarının ve Hassas Dosyaların Güvenli Yönetimi
**Karşılaşılan Zorluk:** Gemini API anahtarının kaynak kod içine sabit yazılması (hardcode) veya yerel ortam/build dosyalarının kontrolsüz şekilde GitHub'a gönderilmesi güvenlik riski oluşturuyordu.

**Çözüm:** API anahtarı GEMINI_API_KEY ortam değişkeni üzerinden okunacak şekilde yapılandırıldı ve hassas yapılandırma/yerel dosyaların repoya sızmasını önlemek için .gitignore kullanıldı.

### 7.5. DevExpress WinForms Bileşenleri ve Sürüm / Deneme Ortamı Uyumu
**Karşılaşılan Zorluk:** Arayüzde XtraForm, GridControl (GridView), SimpleButton, TextEdit ve MemoEdit bileşenlerinin programatik kurulumu (SetupComponents()) sırasında olay bağlamaları ve farklı DevExpress sürüm/deneme penceresi durumlarının yönetilmesi dikkat gerektiriyordu.

**Çözüm:** Bileşen yerleşimleri ve olay tanımları MainForm içinde merkezi olarak düzenlendi, kullanıcı hataları XtraMessageBox ve try/catch bloklarıyla yakalandı; teslim ve ekran görüntüsü çekimleri deneme süresi dolmadan tamamlanacak şekilde planlandı.

### 7.6. Git / GitHub İş Akışı ve Dokümantasyon Senkronizasyonu
**Karşılaşılan Zorluk:** Kod güncellemeleri, README.md (ER şeması, sınıf diyagramı, ekran görüntüsü bağlantıları) ve yazılı raporun birbirinden kopuk kalması teslim aşamasında tutarsızlıklara yol açabilmektedir.

**Çözüm:** Kod, README.md ve ekran görüntüleri (docs/screenshots/) aynı yapı içinde tutularak main dalı ile senkronize edildi.

## 8. Sonuç, GitHub Repo Bağlantısı ve Kaynaklar

### 8.1. Sonuç ve Değerlendirme
SmartAgriSystem projesi kapsamında; sera, cihaz, sensör ölçümü ve kullanıcı varlıklarını kapsayan nesne yönelimli bir veri modeli oluşturulmuş, katmanlı mimari (Varlıklar, Veri Erişimi, İş Mantığı ve Arayüz) üzerinde SQLite ve Entity Framework Core ile kalıcı veri yönetimi sağlanmıştır. DevExpress WinForms kontrolleri kullanılarak listeleme, ekleme, güncelleme ve silme (CRUD) işlemleri ile kullanıcı doğrulamaları tamamlanmıştır.

Yapay zeka entegrasyonunda GeminiAiService aracılığıyla GEMINI_API_KEY ortam değişkeni üzerinden Gemini modellerine asenkron erişim kurulmuş; olası servis yoğunlukları, bağlantı sorunları veya anahtar eksikliklerinde çoklu model geçişi ve çevrimdışı ziraat yedek motoru (GetOfflineAgronomicFallback) ile kesintisiz çalışma hedeflenmiştir. İlerleyen sürümlerde sensör verisi (SensorLog) ve cihaz (Device) ekranlarının arayüze tam entegrasyonu, gerçek zamanlı veri akışı ve gelişmiş raporlama ekranları ile sistem daha da genişletilebilir.

### 8.2. GitHub Repo Bağlantısı
**Proje Deposu (main dalı):**

https://github.com/yalper02/akilli-tarim-ve-sera-yonetim-otomasyonu

### 8.3. Kaynaklar
Microsoft .NET ve C# Dokümantasyonu (Windows Forms, HttpClient, System.Text.Json, Asenkron Programlama)

Entity Framework Core Dokümantasyonu (SQLite Sağlayıcısı, Varlık İlişkileri ve DbContext)

DevExpress WinForms Dokümantasyonu (XtraForm, GridControl / GridView, SimpleButton, TextEdit, MemoEdit, XtraMessageBox)

Google Gemini API Dokümantasyonu (generateContent Uç Noktası ve Ortam Değişkeni Yönetimi)

Git ve GitHub Sürüm Kontrolü Dokümantasyonu