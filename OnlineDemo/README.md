# OnlineDemo

مشروع ASP.NET Core MVC مُجهّز كبداية لتطبيق بأسلوب **3-Tier Architecture**. الملفات الفارغة أو التي تحتوي قوالب توضيحية مقصودة؛ تُستكمل مع بدء تنفيذ متطلبات المشروع.

## المشاريع والطبقات

| المشروع | الطبقة | المسؤولية |
| --- | --- | --- |
| `OnlineDemo_PL` | Presentation Layer | صفحات MVC، الـControllers، والـViewModels وملفات الواجهة. |
| `Demo_BLL` | Business Logic Layer | قواعد العمل، الخدمات، والواجهات التي تستخدمها طبقة العرض. |
| `Demo_DAL` | Data Access Layer | كيانات قاعدة البيانات، `DbContext`، إعدادات EF Core، والوصول إلى البيانات. |

اتجاه الاعتماد الحالي: `OnlineDemo_PL → Demo_BLL → Demo_DAL`. اجعل الـController يستقبل الطلب ويتعامل مع خدمة من BLL، واترك قواعد العمل والوصول إلى البيانات خارج الـController.

## خريطة المجلدات الحالية

```text
OnlineDemo/
├── OnlineDemo_PL/
│   ├── Controllers/
│   ├── Views/
│   ├── ViewModels/
│   └── wwwroot/
├── Demo_BLL/
│   ├── Interfaces/
│   ├── Services/           # أضف خدمات وقواعد العمل هنا
│   └── Repositories/       # قالب أولي؛ يُستبدل/يُستكمل حسب تصميم المشروع
├── Demo_DAL/
│   ├── Contexts/
│   ├── Configurations/
│   └── Entities/           # أضف كيانات الدومين هنا
└── OnlineDemo.slnx
```

## البدء

1. أضف كيانات المشروع داخل `Demo_DAL/Entities`، ثم عرّفها في `AppDbContext` واضبطها في `Configurations`.
2. أضف واجهات الخدمات وقواعد العمل في `Demo_BLL`، ونفّذ عمليات البيانات وفق التصميم المتفق عليه للفريق.
3. سجّل الخدمات والـrepositories في Dependency Injection داخل `OnlineDemo_PL/Program.cs`، ثم استدعِ خدمات BLL من الـControllers.
4. اضبط `ConnectionStrings:DefaultConnection` في إعدادات البيئة المحلية. لا تضع كلمات مرور أو أسرارًا في Git؛ استخدم User Secrets أو إعدادات البيئة.
5. أنشئ migrations وشغّلها بعد إضافة الكيانات وإعداد اتصال قاعدة البيانات.

## ملاحظات للفريق

- `IModelRepository` و`ModelRepository` و`ClassConfigurations` أمثلة/قوالب وليست تنفيذًا مكتملًا؛ أعيدوا تسميتها بما يناسب كيانات ومتطلبات التطبيق.
- مجلدات البناء وملفات إعدادات IDE المحلية مستثناة في `.gitignore`. أضفوا ملفات المصدر والوثائق فقط إلى المستودع.
- لا يرفع Git المجلدات الفارغة؛ احتفظوا بالمجلد الفارغ بإضافة ملف `.gitkeep` عند الحاجة، أو ابدأوا بإضافة ملفات الطبقة مباشرة.
