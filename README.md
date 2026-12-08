Hafta-2:
Cihaz sınıfı ikinci haftada abstract sınıfa dönüştürüldü. Cihazların ortak özellikleri ve açma, kapatma metotları bu sınıfta tutulmaya devam edildi.
Lamba, Klima ve GuvenlikSistemi farklı özelliklere sahip oldukları için ayrı sınıflara ayrıldı. Lambaya parlaklık, klimaya hedef sıcaklık özelliği eklendi. Güvenlik sistemi ise yalnızca açılıp kapatılabilir.
IAyarlanabilir interface'i yalnızca lamba ve klimada kullanıldı çünkü bu cihazların ayarlanabilir özellikleri bulunmaktadır. Güvenlik sisteminin ayarlanabilir bir özelliği olmadığı için bu interface kullanılmadı.

Hafta-3:
CihazYoneticisi sınıfı, cihazlarla ilgili işlemleri Program sınıfından ayırmak için oluşturuldu.
Farklı bildirim yöntemlerinin kullanılabilmesi için CihazYoneticisi doğrudan KonsolBildirimServisine değil IBildirimServisi interface’ine bağlandı.
Bildirim servisi constructor üzerinden verilerek sınıflar arasındaki bağımlılık azaltıldı ve bildirim servisinin kolayca değiştirilmesi sağlandı.
SOLID prensiplerinden SRP, sınıfların sorumluluklarını ayırmak için kullanıldı. OCP, mevcut cihaz yöneticisini değiştirmeden yeni bildirim servisleri ekleyebilmek için kullanıldı. LSP sayesinde alt sınıflar Cihaz sınıfı üzerinden kullanılabildi. ISP prensibine uygun olarak IAyarlanabilir interface’i sadece lamba ve klima sınıflarında kullanıldı. DIP ise cihaz yöneticisinin doğrudan bildirim sınıfına değil interface’e bağlı olması için kullanıldı.
