# Online Bookstore - ASP.NET Core MVC + EF Core + Web API

هذا المشروع معمول ليتوافق مع أفكار محاضرات ASP.NET Core MVC و EF Core و LINQ و Web API.

## لماذا هذا المشروع مناسب للمحاضرات؟

- يستخدم بنية MVC: Models / Controllers / Views.
- يستخدم Razor Views و Bootstrap.
- يستخدم Forms بطريقة GET للبحث والتصفية، وطريقة POST للحفظ والتعديل والتسجيل.
- يستخدم Model Binding و Validation باستخدام DataAnnotations.
- يستخدم Entity Framework Core Code First مع SQL Server LocalDB.
- يحتوي علاقة One-To-Many بين Category و Book.
- يستخدم LINQ مثل Where و Include و OrderBy و Count و Any و FirstOrDefault.
- يحتوي Web API Controller يرث من ControllerBase ويرجع JSON باستخدام Ok و NotFound و CreatedAtAction.
- يمكن اختبار الـ API على Postman.
- يحتوي Authentication باستخدام Cookies.
- يحتوي Register / Login / Logout.
- يحتوي Password Hashing باستخدام PasswordHasher.
- يحتوي Role Assignment: Admin و User.
- يحتوي صفحات محمية بـ Authorize: إنشاء وتعديل وحذف الكتب ولوحة التحكم للأدمن.

## قاعدة البيانات

اسم قاعدة البيانات:

```text
OnlineBookstoreUniversityDb_Final2026
```

مكان الاتصال:

```text
appsettings.json
```

الجداول:

```text
Books
Categories
Users
```

العلاقة:

```text
Category 1 ---- * Books
```

يعني كل تصنيف يحتوي عدة كتب، وكل كتاب ينتمي إلى تصنيف واحد.

## الحساب الجاهز للأدمن

```text
Email: admin@bookstore.com
Password: Admin123!
```

يمكنك أيضاً إنشاء حساب جديد من صفحة Register واختيار Role = Admin أو User.

## تشغيل المشروع

1. فك ضغط الملف.
2. افتح Visual Studio 2022.
3. اختر Open a project or solution.
4. افتح الملف:

```text
OnlineBookstore.csproj
```

5. انتظر Restore NuGet Packages.
6. شغل المشروع من زر http أو https.

روابط التشغيل الافتراضية:

```text
https://localhost:7166
http://localhost:5166
```

## روابط MVC المهمة

```text
/
/Books
/Books/Details/1
/Books/Create
/Books/Edit/1
/Books/Delete/1
/Dashboard
/Account/Register
/Account/Login
```

ملاحظة: Create و Edit و Delete و Dashboard تحتاج تسجيل دخول Admin.

## Web API

الـ API الأساسي:

```text
/api/books
```

العمليات:

```text
GET     /api/books
GET     /api/books/1
POST    /api/books
PUT     /api/books/1
DELETE  /api/books/1
```

مثال JSON للإضافة عبر Postman:

```json
{
  "title": "Clean Code Basics",
  "author": "Robert Martin",
  "isbn": "978-1234567890",
  "price": 30,
  "stockQuantity": 7,
  "publishedYear": 2026,
  "description": "Practical programming book",
  "coverImageUrl": "https://placehold.co/420x560?text=Clean+Code",
  "categoryId": 1
}
```

## أوامر Migration إذا طلبها الدكتور

من Package Manager Console:

```powershell
Add-Migration InitialCreate
Update-Database
```

أو من Terminal:

```bash
dotnet ef migrations add InitialCreate
dotnet ef database update
```

المشروع يعمل أيضاً بإنشاء قاعدة البيانات تلقائياً عبر EnsureCreated عند أول تشغيل.

## ماذا تقول للدكتور؟

المشروع Online Bookstore مبني باستخدام ASP.NET Core MVC. يحتوي على Models تمثل الجداول مثل Book وCategory وApplicationUser، وControllers لمعالجة الطلبات، وViews مبنية بـ Razor لعرض الواجهات. استخدمت Entity Framework Core Code First مع SQL Server LocalDB لإنشاء قاعدة بيانات فيها علاقة One-To-Many بين التصنيفات والكتب. يوجد Register مع Validation و Password Hashing، ويوجد Login وLogout باستخدام Cookie Authentication، ويتم تعيين دور المستخدم Admin أو User. صفحات إدارة الكتب Create وEdit وDelete ولوحة التحكم محمية باستخدام Authorize. كما يحتوي المشروع على Web API مستقل للكتب يدعم GET وPOST وPUT وDELETE ويرجع JSON ويمكن اختباره على Postman.

## تحديث الـ API

تمت إضافة Swagger لتجربة جميع العمليات من المتصفح:

```text
https://localhost:7166/swagger
http://localhost:5166/swagger
```

### Books API

```text
GET     /api/books
GET     /api/books/{id}
POST    /api/books
PUT     /api/books/{id}
DELETE  /api/books/{id}
```

يدعم `GET /api/books` المعاملات التالية:

```text
search, categoryId, minPrice, maxPrice, inStock,
sortBy, sortDirection, page, pageSize
```

مثال:

```text
GET /api/books?search=code&categoryId=1&inStock=true&sortBy=price&sortDirection=desc&page=1&pageSize=10
```

### Categories API

```text
GET     /api/categories
GET     /api/categories/{id}
POST    /api/categories
PUT     /api/categories/{id}
DELETE  /api/categories/{id}
```

مثال JSON لإضافة تصنيف:

```json
{
  "name": "Programming",
  "description": "Programming and software engineering books"
}
```
