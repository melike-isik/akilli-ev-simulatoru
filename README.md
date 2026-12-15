# Akıllı Ev Simülatörü

## Projenin Amacı

Bu projede bir evdeki lamba, klima ve güvenlik sistemi gibi cihazlar konsoldaki bir menü üzerinden yönetilmektedir. Cihazlar tek tek açılıp kapatılabilir, ayarları değiştirilebilir veya hazır senaryolarla birden fazla cihaz tek seferde kontrol edilebilir. Yapılan işlemler bir dosyaya kaydedilir.

## Temel Özellikler

- Cihazları listeleme, ekleme, açma ve kapatma
- Lamba parlaklığını (1-100) ve klima sıcaklığını (16-30) ayarlama
- Evden Çıkış senaryosu: lambalar ve klima kapanır, güvenlik sistemi açılır
- Gece senaryosu: lambalar kapanır, klima 22 dereceye ayarlanır, güvenlik sistemi açılır
- İşlemlerin islem_gecmisi.txt dosyasına kaydedilmesi ve işlem geçmişinin görüntülenmesi
- Hatalı girişlerde programın kapanmadan kullanıcıyı bilgilendirmesi

## Kullanılan OOP Kavramları

Cihaz sınıfı abstract olarak tanımlandı ve Lamba, Klima ve GuvenlikSistemi bu sınıftan türetildi (kalıtım, soyutlama). Cihaz bilgileri dışarıdan doğrudan değiştirilemez, durum sadece Ac, Kapat ve Ayarla metotlarıyla değişir (kapsülleme). BilgileriGoster metodu her cihazda override edildi ve senaryolar ISenaryo interface'i üzerinden çalıştırıldı (çok biçimlilik). Projede IAyarlanabilir, IBildirimServisi, IKayitServisi ve ISenaryo interface'leri ile CihazTuru enum'u kullanıldı.

## Kullanılan SOLID Prensipleri

SRP: Her sınıfın tek bir görevi vardır. CihazYoneticisi cihaz işlemlerini, KonsolBildirimServisi bildirimleri, DosyaKayitServisi dosya işlemlerini yapar.

OCP: Yeni bir senaryo veya bildirim yöntemi eklemek için mevcut sınıfları değiştirmeden yeni bir sınıf yazmak yeterlidir.

LSP: Cihaz beklenen her yerde Lamba, Klima veya GuvenlikSistemi kullanılabilir.

ISP: IAyarlanabilir interface'i sadece lamba ve klimada kullanıldı, güvenlik sistemi bu metodu uygulamak zorunda kalmadı.

DIP: CihazYoneticisi somut sınıflara değil interface'lere bağlıdır ve servisler constructor üzerinden verilir.

## Nasıl Çalıştırılır

Final sürüm ProjeDort klasöründedir. Bu klasörde dotnet run komutu ile çalıştırılabilir. Önceki haftaların kodları repoda korunmaktadır.

## Programın Çalışma Görüntüleri

Lamba açıldı ve parlaklık %70 yapıldı:

![](ProjeDort/calisma_goruntuleri/lamba_acildi_70.png)

Klima açıldı ve sıcaklık 22 derece yapıldı:

![](ProjeDort/calisma_goruntuleri/klima_acildi_22.png)

Klimaya 35 derece girildi, değer kabul edilmedi:

![](ProjeDort/calisma_goruntuleri/klima_22.png)

Lamba kapatılıp açıldı, parlaklık %70 olarak kaldı:

![](ProjeDort/calisma_goruntuleri/lamba_70.png)

Evden Çıkış senaryosu çalıştırıldı:

![](ProjeDort/calisma_goruntuleri/evden_cikis.png)

Lamba ve klima kapandı, güvenlik sistemi açıldı:

![](ProjeDort/calisma_goruntuleri/cihazlari_listele.png)

İşlem geçmişi görüntülendi:

![](ProjeDort/calisma_goruntuleri/islem_gecmisi.png)

Program kapatılıp tekrar açıldı, önceki kayıtlar korundu:

![](ProjeDort/calisma_goruntuleri/islem_gecmisi_korunuyor.png)

## Haftalık Notlar

Hafta-2:
Cihaz sınıfı ikinci haftada abstract sınıfa dönüştürüldü. Cihazların ortak özellikleri ve açma, kapatma metotları bu sınıfta tutulmaya devam edildi.
Lamba, Klima ve GuvenlikSistemi farklı özelliklere sahip oldukları için ayrı sınıflara ayrıldı. Lambaya parlaklık, klimaya hedef sıcaklık özelliği eklendi. Güvenlik sistemi ise yalnızca açılıp kapatılabilir.
IAyarlanabilir interface'i yalnızca lamba ve klimada kullanıldı çünkü bu cihazların ayarlanabilir özellikleri bulunmaktadır. Güvenlik sisteminin ayarlanabilir bir özelliği olmadığı için bu interface kullanılmadı.

Hafta-3:
CihazYoneticisi sınıfı, cihazlarla ilgili işlemleri Program sınıfından ayırmak için oluşturuldu.
Farklı bildirim yöntemlerinin kullanılabilmesi için CihazYoneticisi doğrudan KonsolBildirimServisine değil IBildirimServisi interface’ine bağlandı.
Bildirim servisi constructor üzerinden verilerek sınıflar arasındaki bağımlılık azaltıldı ve bildirim servisinin kolayca değiştirilmesi sağlandı.
SOLID prensiplerinden SRP, sınıfların sorumluluklarını ayırmak için kullanıldı. OCP, mevcut cihaz yöneticisini değiştirmeden yeni bildirim servisleri ekleyebilmek için kullanıldı. LSP sayesinde alt sınıflar Cihaz sınıfı üzerinden kullanılabildi. ISP prensibine uygun olarak IAyarlanabilir interface’i sadece lamba ve klima sınıflarında kullanıldı. DIP ise cihaz yöneticisinin doğrudan bildirim sınıfına değil interface’e bağlı olması için kullanıldı.
