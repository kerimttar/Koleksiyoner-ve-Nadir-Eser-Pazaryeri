# 🕰️ RetroLab — Antika, Koleksiyon ve Nadir Eser Pazaryeri Platformu

**RetroLab**, antika, koleksiyon ve nadir eserlerin güvenli bir şekilde alınıp satılabildiği; **açık artırma (müzayede)**, **pazarlık**, **emanet (Escrow) ödeme güvencesi** ve **çok aşamalı moderasyon** altyapısına sahip masaüstü e-ticaret ve pazaryeri uygulamasıdır.

---

## 🚀 Öne Çıkan Özellikler

* **Çoklu Satış Modelleri:**
  * **Sabit Fiyatlı Satış:** Doğrudan sepete ekleme, ödeme anında **15 dakikalık stok kilitleme** ve bekleme süresi koruması.
  * **3 Turlu Pazarlık Sistemi:** Alıcı ve satıcı arasında en fazla 3 turluk teklif/karşı teklif süreci ve kabul edilen tekliflerde **24 saatlik özel rezervasyon**.
  * **Canlı Müzayede (Açık Artırma):** Otomatik maksimum pey, son 5 dakikada teklif gelirse süre uzatma, rezerv fiyat kontrolü, **%10 katılım teminatı blokesi** ve 2. teklif sahibine devir mekanizması.
* **Escrow (Emanet) Ödeme & Satıcı Finans Yönetimi:**
  * Alıcı ödemesi ürün teslim edilene kadar **Escrow havuzunda** tutulur; teslimat onayıyla satıcı bakiyesine aktarılır.
  * Standart satışlarda **%8**, müzayede satışlarında **%12** otomatik platform komisyonu hesaplaması.
  * Satıcılar için detaylı kazanç dökümü, **IBAN ödeme talebi** ve teslimat sonrası iadelerde otomatik mahsup takibi.
* **Nadir Eser & Orijinallik Sertifikasyonu:**
  * Nadir eser başvurularının eksper onayından geçerek otomatik benzersiz sertifika kodu (**RL-CERT-...**) ile vitrine çıkması.
* **Anlaşmazlık Çözümü & Dört Göz (4-Eye) Moderasyon İlkesi:**
  * Alıcı itirazı, satıcı savunması ve kanıt sunumu süreçleri.
  * İade ve hakem kararlarının tek bir yönetici yerine **iki farklı admin onayıyla** yürürlüğe girmesi ve tüm işlemlerin denetim kayıtlarına işlenmesi.
* **Rol Tabanlı Yönetim (RBAC):**
  * **User** (Alıcı / Onaylı Mağaza), **SuperAdmin**, **CuratorAdmin** (Eksper), **AuctionAdmin** (Müzayede), **AccountingAdmin** (Muhasebe) ve **ModerationAdmin** rolleri.

---

## 🛠️ Kullanılan Teknolojiler

* **Programlama Dili & Arayüz:** C# (.NET Framework — Windows Forms)
* **Veritabanı:** PostgreSQL
* **Veri Erişimi:** Npgsql (ADO.NET / Parameterized Queries & Transaction Yönetimi)
* **Mimari Yapı:** Katmanlı Form ve Servis Yapısı (**Forms**, **Data**, **Services**)

---

## ⚙️ Kurulum ve Çalıştırma

### 1. Veritabanı Kurulumu (PostgreSQL)
1. PostgreSQL üzerinde **retrolab** adında yeni bir veritabanı oluşturun.
2. Proje içerisindeki **schema_and_seed.sql** dosyasını pgAdmin Query Tool veya psql üzerinden çalıştırarak tüm tabloları, tetikleyicileri, sistem parametrelerini ve örnek kullanıcı/ürün verilerini yükleyin.

### 2. Bağlantı Ayarı
**Data/DbHelper.cs** dosyası içerisindeki PostgreSQL bağlantı dizesini (**Host**, **Port**, **Database**, **Username**, **Password**) kendi yerel sunucu bilgilerinize göre güncelleyin.

### 3. Uygulamayı Başlatma
1. Projeyi Visual Studio ile açın (**RetroLab.slnx**).
2. NuGet paketlerinin (**Npgsql**) yüklü olduğundan emin olun ve çözümü derleyin (**Ctrl + Shift + B**).
3. Uygulamayı başlatın (**F5**).

---

## 🔑 Hazır Test Hesapları

| Rol | E-Posta | Şifre | Açıklama |
| :--- | :--- | :--- | :--- |
| **Genel Yönetici (SuperAdmin)** | admin@retrolab.com | 1234 | Tüm moderasyon, onay, finans ve sistem ayarları |
| **Eksper (CuratorAdmin)** | eksper@retrolab.com | 1234 | Nadir eser ve sertifika inceleme |
| **Müzayede Yöneticisi** | muzayede@retrolab.com | 1234 | Açık artırma ve şüpheli pey denetimi |
| **Muhasebe Yöneticisi** | muhasebe@retrolab.com | 1234 | IBAN onayları ve satıcı ödemeleri |
| **Moderasyon Yöneticisi** | moderasyon@retrolab.com | 1234 | Anlaşmazlık, şikayet ve kullanıcı denetimi |
| **Onaylı Satıcı** | satici@retrolab.com | 1234 | Kadıköy Antika Evi — Ürün, kargo ve finans yönetimi |
| **Alıcı** | alici@retrolab.com | 1234 | Alışveriş, pazarlık, müzayede ve sipariş takibi |

---

## 📂 Proje Dizin Yapısı

* **Data/** — Veritabanı bağlantısı, oturum ve parametre servisleri
* **Forms/** — Kullanıcı, Satıcı, Müzayede, Finans ve Admin ekranları
* **Services/** — Teklif, müzayede yaşam döngüsü, bildirim ve ihlal motorları
* **database.sql** — PostgreSQL tam veritabanı şeması ve başlangıç verileri

---

### 👨‍💻 Proje Ekibi (Yapanlar)
* **İbrahim Kerim Tatar**
* **Tuana Civil**
* **Çağdaş Doğan**
