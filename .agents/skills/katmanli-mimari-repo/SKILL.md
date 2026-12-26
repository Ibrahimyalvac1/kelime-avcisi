---
name: katmanli-mimari-repo
description: N-Tier mimari katman sınırları, Generic Repository, Unit of Work ve Dependency Injection (DI) kayıt desenlerini tanımlar.
---

# Katmanlı Mimari ve Generic Repository Rehberi

Bu skill, **KelimeAvcisi** arka ucunda `Entity`, `DataAccess`, `Business` ve `API` katmanlarının kurulumu ve birbiriyle haberleşme standartlarını belirler.

## 1. Katman Bağımlılık Kuralları

- **`KelimeAvcisi.Entity`**: Harici ORM veya Web paketi bağımlılığı içermez (yalnızca Identity kullanılacaksa `Microsoft.AspNetCore.Identity` temel paketleri veya sadeleştirilmiş soyutlamalar).
- **`KelimeAvcisi.DataAccess`**: Yalnızca `KelimeAvcisi.Entity` katmanına referans verir.
- **`KelimeAvcisi.Business`**: `KelimeAvcisi.Entity` ve `KelimeAvcisi.DataAccess` katmanlarına referans verir.
- **`KelimeAvcisi.API`**: Yalnızca `KelimeAvcisi.Business` katmanına referans verir (DI kayıtları için `Business` içinde `AddBusinessServices` / `AddDataAccessServices` extension metotları kullanılır).

## 2. Generic Repository ve Unit of Work

- Ortak CRUD işlemleri için `IRepository<T>` arayüzü (`GetByIdAsync`, `GetAllAsync`, `FindAsync`, `AddAsync`, `Update`, `Remove`) tanımlanır.
- Varlığa özel sorgular (örneğin `IWordRepository` veya `IGameSessionRepository`) `IRepository<T>` arayüzünden türetilir.
- Çoklu yazma işlemlerinde veri tutarlılığı için `IUnitOfWork` (`SaveChangesAsync`) kullanılır.
- Sorgularda yalnızca okuma yapılıyorsa `.AsNoTracking()` tercih edilir.

## 3. Dependency Injection (DI)

- Her katman kendi servis kayıtlarını bir `DependencyInjection.cs` extension sınıfı üzerinden dışa açar.
- Servis yaşam süreleri: Repository ve Business servisleri `Scoped`, konfigürasyon/yardımcı stateless bileşenler `Singleton` veya `Scoped` olarak kaydedilir.
