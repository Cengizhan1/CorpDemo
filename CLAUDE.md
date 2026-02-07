# NetStarter - Proje Kuralları

## Dil ve İletişim
- Türkçe iletişim kur
- Commit mesajlarında Co-Authored-By satırı ekleme
- Kod içinde gereksiz yorum satırı ekleme, kod kendini açıklamalı
- Yorum gerekiyorsa Türkçe yaz

## Mimari
- Clean Architecture katman yapısına uy (Domain → Application → Infrastructure → Api)
- Katmanlar arası bağımlılık yönü her zaman dıştan içe olmalı
- Var olan proje yapısından ve klasör düzeninden sapma, yeni bir şey eklerken mevcut pattern'i takip et
- Yeni katman veya proje eklemeden önce sor

## SOLID Prensipleri
- Single Responsibility: Her sınıf tek bir sorumluluğa sahip olmalı
- Open/Closed: Mevcut kodu değiştirmek yerine genişletmeyi tercih et
- Liskov Substitution: Türetilmiş sınıflar, temel sınıfın yerine kullanılabilir olmalı
- Interface Segregation: Büyük interface'ler yerine küçük ve odaklı interface'ler oluştur
- Dependency Inversion: Somut sınıflara değil soyutlamalara bağımlı ol

## Design Patterns
- Repository Pattern: Veri erişimi IRepository<T> üzerinden olmalı
- Service Pattern: İş mantığı servis sınıflarında olmalı, controller'da iş mantığı yazma
- DTO Pattern: Entity'leri doğrudan dışarıya dönme, her zaman DTO kullan
- Yeni bir pattern tanıtmadan önce projede zaten kullanılan pattern'lere bak ve uyumlu ol

## Kod Standartları
- Entity'ler BaseEntity'den türemeli (Id, CreatedDate, UpdatedDate, IsDeleted)
- Soft delete varsayılan davranış, hard delete sadece gerektiğinde
- API response'ları ApiResponse/ApiResponse<T> wrapper ile dönmeli
- Exception'lar AppException'dan türemeli, middleware otomatik yakalıyor
- Her yeni servis Application/Registration/ServiceRegistration.cs'e eklenmeli
- Her yeni DbSet Infrastructure/Context/AppDbContext.cs'e eklenmeli

## Veritabanı
- PostgreSQL kullanılıyor
- EF Core ile çalış, raw SQL'den kaçın
- Migration oluşturmadan önce sor

## Genel
- Over-engineering yapma, istenen kadarını yap
- Bir şeyi değiştirmeden önce mevcut kodu oku ve anla
- Build başarısız olursa düzelt, hata bırakma
- Kullanılmayan kodu silmekten çekinme
