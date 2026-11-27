# ☕ NiceCoffeeStore

تطبيق ويب متكامل لإدارة متجر قهوة مبني باستخدام **ASP.NET Core 10.0 MVC** و **Entity Framework Core** و **MySQL**، مع تطبيق معايير هندسة البرمجيات الحديثة.

---

## ✨ المميزات الرئيسية

- **المصادقة والصلاحيات (ASP.NET Identity):**
  - تشفير كلمات المرور عبر **PBKDF2** (بدون SHA256).
  - حماية جميع الصفحات بـ `[Authorize]` و `[ValidateAntiForgeryToken]`.
  - دعم الأدوار (`Admin`, `Customer`) وسياسات قفل الحساب (Lockout).
- **إدارة الأسرار بأمان:**
  - دعم **User Secrets** ومتغيرات البيئة لسلاسل الاتصال وبيانات المدير (لا توجد كلمات مرور مكشوفة).
- **بنية معمارية نظيفة (Clean Layered Architecture):**
  - فصل الطبقات: `Controllers` ← `Services (Interfaces + Implementations)` ← `Data (EF Core)` ← `Models (Entities + ViewModels)`.
- **سلة التسوق ونظام الدفع:**
  - سلة تسوق معتمدة على Session (`ICartService`).
  - نظام دفع يدعم الدفع عند الاستلام وبطاقات الائتمان مع التحقق عبر خوارزمية **Luhn**.
- **الترقيم (Pagination):** عرض طلبات المستخدم مقسمة لصفحات (`PaginatedList<T>`).
- **تسجيل الأحداث (Logging):** تكامل كامل مع **Serilog** (Console + Rolling Daily Files).
- **الاختبارات الآلية:** اختبارات وحدة شاملة باستخدام **xUnit** و **EF Core InMemory**.
- **DevOps:** دعم **Docker / Docker Compose** و **GitHub Actions CI/CD**.

---

## 📁 هيكل المشروع

```text
NiceCoffeeStore/
├── .github/workflows/ci.yml      # CI/CD Pipeline
├── src/
│   └── NiceCoffee/
│       ├── Controllers/          # Account, Menu, Orders, Cart, Home
│       ├── Data/                 # ApplicationDbContext & DbInitializer
│       ├── Models/
│       │   ├── Entities/         # ApplicationUser, MenuItem, Order, OrderStatus
│       │   └── ViewModels/       # Login, Register, Order, Cart, Checkout, PaginatedList
│       ├── Services/             # MenuService, OrderService, CartService, PaymentService
│       ├── Views/                # Razor Views + _ValidationScriptsPartial
│       ├── wwwroot/              # css/, js/, img/
│       ├── Program.cs
│       └── appsettings.json
├── tests/
│   └── NiceCoffee.Tests/         # Unit Tests (xUnit)
├── Dockerfile
├── docker-compose.yml
├── NiceCoffee.slnx
└── README.md
```

---

## 🚀 التشغيل المحلي (Local Development)

### 1. المتطلبات
- [.NET 10.0 SDK](https://dotnet.microsoft.com/download)
- MySQL Server 8.0+ / 9.x

### 2. إعداد User Secrets
لا تضع كلمات المرور في `appsettings.json`. استخدم `dotnet user-secrets`:

```bash
cd src/NiceCoffee
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "server=localhost;port=3306;database=nicecoffeedb;user=root;password=YOUR_DB_PASSWORD;"
dotnet user-secrets set "AdminSeed:Email" "admin@nicecoffee.com"
dotnet user-secrets set "AdminSeed:Password" "YourStrong@Pass123"
```

### 3. إنشاء/تطبيق الترحيلات وتشغيل المشروع

```bash
dotnet restore NiceCoffee.slnx
dotnet build NiceCoffee.slnx
dotnet test NiceCoffee.slnx
dotnet run --project src/NiceCoffee/NiceCoffee.csproj
```

---

## 🐳 التشغيل عبر Docker

```bash
export MYSQL_ROOT_PASSWORD="YourStrongDbPassword!"
export ADMIN_PASSWORD="YourStrongAdminPassword!"
docker compose up --build
```

سيعمل التطبيق على `http://localhost:8080`.
