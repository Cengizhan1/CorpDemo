# NetStarter

Clean Architecture ile hazirlanmis .NET starter projesi. Yeni projelerde tekrar tekrar yazilan altyapi kodlarini hazir sunarak hizli baslangic saglar.

## Ozellikler

- **Clean Architecture** - Domain, Application, Infrastructure, Api katmanlari
- **Generic CRUD** - `CrudController` + `CrudService` ile tek satirda tam CRUD
- **Generic Repository** - `IRepository<T>` ve `IRepository<T, TKey>` ile esnek veri erisimi
- **Soft Delete** - Tum entity'ler icin otomatik soft delete, global query filter
- **JWT Authentication** - Access token + refresh token, Identity entegrasyonu
- **Coklu Dil (Localization)** - Entity bazinda translation destegi, `ITranslatable<T>` pattern'i
- **Redis Cache** - `ICacheable` interface ile entity bazinda otomatik cache
- **File Upload** - Cloudflare R2 / Local storage, `IFileStorageService` abstraction
- **Slug/SEO** - `ISeoable` interface ile URL-friendly slug, meta title/description. Otomatik slug uretimi (Turk karakter destegi)
- **Siralama** - `ISortable` interface ile DisplayOrder destegi. Otomatik DESC siralama
- **Ayarlar (Settings)** - Key-value site ayarlari. Grup bazli (General, Contact, Social). Coklu dil ve cache destegi
- **AutoMapper** - Entity-DTO donusumleri
- **FluentValidation** - Request dogrulama
- **Serilog** - Yapilandirilmis loglama (Console + File)
- **Exception Handling** - Merkezi hata yakalama middleware'i
- **CORS** - Yapilandirmadan okunan origin ayarlari
- **Rate Limiting** - Fixed window rate limiting
- **Health Checks** - Veritabani + Redis baglanti kontrolu (`/health`)
- **Multi-DB** - PostgreSQL ve SQL Server destegi
- **Pagination** - Hazir sayfalama altyapisi

## Proje Yapisi

```
NetStarter/
├── NetStarter.Api/
│   ├── Controllers/
│   │   ├── Admin/           # [Authorize] CRUD endpoint'leri
│   │   └── RestApi/         # [AllowAnonymous] Read-only endpoint'ler
│   ├── Services/            # HttpLanguageContext
│   └── Middleware/           # Exception handling
├── NetStarter.Application/
│   ├── DTOs/                # Request/Response modelleri
│   ├── Helpers/             # SlugHelper (slug uretimi)
│   ├── Interfaces/          # Servis interface'leri
│   ├── Services/            # Is mantigi (CrudService, FileService, vb.)
│   ├── Mappings/            # AutoMapper profilleri
│   ├── Validators/          # FluentValidation kurallari
│   └── Settings/            # Strongly-typed ayarlar
├── NetStarter.Domain/
│   ├── Common/              # BaseEntity, ITranslatable, ICacheable, ISortable, ISeoable
│   ├── Entities/            # Entity siniflari
│   ├── Exceptions/          # Ozel exception siniflari
│   └── Interfaces/          # IRepository
└── NetStarter.Infrastructure/
    ├── Context/             # AppDbContext, SeedData
    ├── Configurations/      # EF Core entity konfigurasyonlari
    ├── Repositories/        # Repository implementasyonu
    ├── Services/            # Redis, Cloudflare R2, Local storage, Auth
    └── Identity/            # AppUser, RefreshToken
```

## Baslangic

### Gereksinimler

- .NET 10 SDK
- PostgreSQL (veya SQL Server)
- Redis (opsiyonel, cache icin)

### Kurulum

1. Repoyu klonlayin
2. `appsettings.json` icindeki ayarlari guncelleyin
3. Migration olusturun ve calistirin:

```bash
dotnet ef migrations add Init -p NetStarter.Infrastructure -s NetStarter.Api
dotnet ef database update -p NetStarter.Infrastructure -s NetStarter.Api
```

4. Uygulamayi calistirin:

```bash
dotnet run --project NetStarter.Api
```

Seed data ile otomatik olusturulan veriler:
- Admin: `admin@netstarter.com` / `Admin123!`
- Diller: TR (varsayilan), EN
- Roller: Admin, Editor
- Ayarlar: General (site_title, site_description, logo_url, favicon_url), Contact (phone, email, address), Social (facebook_url, instagram_url, twitter_url, linkedin_url, youtube_url)

## API Endpoint'leri

### Admin (Authorize)

| Metod | Yol | Aciklama |
|-------|-----|----------|
| GET | `/api/admin/{entity}` | Paginated liste |
| GET | `/api/admin/{entity}/{id}` | Tek kayit (tum cevirilerle) |
| POST | `/api/admin/{entity}` | Olustur |
| PUT | `/api/admin/{entity}/{id}` | Guncelle |
| DELETE | `/api/admin/{entity}/{id}` | Sil (soft delete) |
| GET | `/api/admin/setting/group/{group}` | Grup bazli ayar listesi |
| POST | `/api/admin/file/upload` | Dosya yukle |
| DELETE | `/api/admin/file/{id}` | Dosya sil (hard delete) |

### RestApi (Public)

| Metod | Yol | Aciklama |
|-------|-----|----------|
| GET | `/api/restapi/{entity}` | Paginated liste (istenen dilde) |
| GET | `/api/restapi/{entity}/{id}` | Tek kayit (istenen dilde) |
| GET | `/api/restapi/setting/key/{key}` | Tek ayar, key ile (dil bazli) |
| GET | `/api/restapi/setting/group/{group}` | Grup bazli ayar listesi (dil bazli) |

### Auth

| Metod | Yol | Aciklama |
|-------|-----|----------|
| POST | `/api/auth/login` | Giris |
| POST | `/api/auth/register` | Kayit |
| POST | `/api/auth/refresh-token` | Token yenile |

## Yeni Entity Ekleme

### Temel Entity

1. **Domain:** `Entities/` altinda entity olustur (`BaseEntity`'den ture)
2. **Infrastructure:** `Configurations/` altinda EF config, `AppDbContext`'e DbSet
3. **Application:** DTO'lar, Validator, AutoMapper profile, Service + Interface
4. **Application:** `Registration/ServiceRegistration.cs`'e DI kaydi
5. **Api:** `Controllers/Admin/` ve `Controllers/RestApi/` altinda controller

```csharp
// Entity
public class Product : BaseEntity
{
    public string Name { get; set; } = default!;
    public decimal Price { get; set; }
}

// Service (bos turemeyle tam CRUD)
public interface IProductService
    : ICrudService<Product, ProductDto, CreateProductRequest, UpdateProductRequest> { }

public class ProductService
    : CrudService<Product, ProductDto, CreateProductRequest, UpdateProductRequest>,
      IProductService
{
    public ProductService(IRepository<Product> repository, IMapper mapper,
        IServiceProvider serviceProvider, ILanguageContext languageContext)
        : base(repository, mapper, serviceProvider, languageContext) { }
}

// Admin Controller (tek satirda tam CRUD)
public class ProductController
    : CrudController<Product, ProductDto, CreateProductRequest, UpdateProductRequest>
{
    public ProductController(IProductService service) : base(service) { }
}
```

### Ceviri Destegi Ekleme

Entity'ye `ITranslatable<T>` ekle:

```csharp
public class Product : BaseEntity, ITranslatable<ProductTranslation>
{
    public string Name { get; set; } = default!;
    public ICollection<ProductTranslation> Translations { get; set; } = [];
}

public class ProductTranslation : BaseTranslation
{
    public string Name { get; set; } = default!;
    public Product Entity { get; set; } = default!;
}
```

Service'te `BuildQuery` ve `MapToDto` override et (SampleEntityService ornegi).

Admin tarafta tum ceviriler donulur. RestApi tarafta `Accept-Language` header'ina gore tek dil donulur.

### Cache Destegi Ekleme

Entity'ye `ICacheable` ekle:

```csharp
public class Product : BaseEntity, ICacheable
{
    public string Name { get; set; } = default!;
    public static int CacheExpirationMinutes => 15;
}
```

Baska bir sey yapmaniza gerek yok. CrudService otomatik olarak:
- GET isteklerinde cache'e bakar, yoksa DB'den alir ve cache'e yazar
- CREATE/UPDATE/DELETE islemlerinde ilgili cache'i temizler
- Redis yoksa veya baglanamiyorsa hicbir sey degismez, DB akisi aynen devam eder

### Slug/SEO Destegi Ekleme

Entity'ye `ISeoable` ekle:

```csharp
public class Product : BaseEntity, ISeoable
{
    public string Name { get; set; } = default!;
    public string Slug { get; set; } = default!;
    public string? MetaTitle { get; set; }
    public string? MetaDescription { get; set; }
}
```

CrudService otomatik olarak:
- CreateAsync'te Name'den slug uretir (Slug bos ise)
- Slug doluysa slugify eder (ozel karakterleri temizler)
- Turk karakter destegi: ş→s, ç→c, ğ→g, ı→i, ö→o, ü→u

ITranslatable ile birlikte kullanildiginda translation tablosuna da Slug, MetaTitle, MetaDescription eklenebilir.

### Siralama Destegi Ekleme

Entity'ye `ISortable` ekle:

```csharp
public class Product : BaseEntity, ISortable
{
    public string Name { get; set; } = default!;
    public int DisplayOrder { get; set; }
}
```

CrudService otomatik olarak GetAllAsync'te `DisplayOrder DESC, CreatedDate DESC` siralar.

## Yapilandirma

### Veritabani

```json
{
  "DatabaseSettings": { "Provider": "postgresql" },
  "ConnectionStrings": {
    "DefaultConnection": "Host=localhost;Port=5432;Database=MyDb;Username=postgres;Password=postgres"
  }
}
```

Desteklenen degerler: `postgresql`, `sqlserver`

### JWT

```json
{
  "JwtSettings": {
    "SecretKey": "EnAz32KarakterUzunlugundaGizliAnahtar!",
    "Issuer": "NetStarter",
    "Audience": "NetStarter",
    "AccessTokenExpirationMinutes": 30,
    "RefreshTokenExpirationDays": 7
  }
}
```

### Redis Cache

```json
{
  "CacheSettings": {
    "ConnectionString": "localhost:6379",
    "InstanceName": "NetStarter:",
    "DefaultExpirationMinutes": 30
  }
}
```

`ConnectionString` bos birakilirsa cache devre disi kalir.

### Dosya Yukleme

```json
{
  "FileStorageSettings": {
    "Provider": "cloudflare",
    "MaxFileSizeInMB": 10,
    "AllowedExtensions": [".jpg", ".jpeg", ".png", ".gif", ".webp", ".pdf", ".doc", ".docx"],
    "Cloudflare": {
      "AccountId": "",
      "AccessKey": "",
      "SecretKey": "",
      "BucketName": "",
      "PublicUrl": ""
    },
    "Local": {
      "UploadPath": "wwwroot/uploads"
    }
  }
}
```

Desteklenen degerler: `cloudflare` (Cloudflare R2), `local` (wwwroot/uploads/)

### CORS

```json
{
  "CorsSettings": {
    "AllowedOrigins": ["https://example.com"]
  }
}
```

`["*"]` tum originlere izin verir (varsayilan).

### Rate Limiting

```json
{
  "RateLimitSettings": {
    "PermitLimit": 100,
    "WindowInSeconds": 60
  }
}
```

## Exception Kullanimi

Ozel exception siniflari otomatik olarak uygun HTTP status code'a donusturulur:

```csharp
throw new NotFoundException("Product", productId);     // 404
throw new BadRequestException("Gecersiz istek");        // 400
throw new ValidationException(errors);                  // 422
throw new ConflictException("Kayit zaten mevcut");      // 409
throw new UnauthorizedException("Yetkisiz erisim");     // 401
throw new ForbiddenException("Erisim engellendi");      // 403
```

## API Response Formati

Tum endpoint'ler `ApiResponse<T>` ile sarilir:

```json
{
  "success": true,
  "statusCode": 200,
  "data": { },
  "message": null,
  "errors": null,
  "timestamp": "2025-01-01T00:00:00Z"
}
```

## Interface Tabanlı Ozellik Sistemi

NetStarter'da entity'lere ozellik eklemek icin interface pattern kullanilir. Entity'ye ilgili interface'i ekleyin, CrudService gerisini otomatik halleder:

| Interface | Ozellik | Otomatik Davranis |
|-----------|---------|-------------------|
| `ICacheable` | Redis cache | GET: cache'den oku, CUD: cache temizle |
| `ITranslatable<T>` | Coklu dil | Admin: tum ceviriler, RestApi: Accept-Language'a gore |
| `ISortable` | Siralama | GetAll: DisplayOrder DESC, CreatedDate DESC |
| `ISeoable` | Slug/SEO | Create/Update: otomatik slug uretimi |

Birden fazla interface birlikte kullanilabilir:

```csharp
public class Product : BaseEntity, ITranslatable<ProductTranslation>, ICacheable, ISortable, ISeoable
{
    public string Name { get; set; } = default!;
    public string Slug { get; set; } = default!;
    public string? MetaTitle { get; set; }
    public string? MetaDescription { get; set; }
    public int DisplayOrder { get; set; }
    public ICollection<ProductTranslation> Translations { get; set; } = [];
    public static int CacheExpirationMinutes => 30;
}
```
