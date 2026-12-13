# واجهة المتجر والسلة (Storefront + Cart)

الفرع: `feature/storefront-cart` · صاحب الجزء: سعيد · مبني على الـ schema الحقيقي (`Localy_DB.sql`).

## التشغيل
1. شغّل في SSMS بالترتيب (الداتابيز بتتعمل من SQL، **مفيش EF Migrations**):
   1. `Localy_DB.sql` (لو لسه معمول قبل كده تخطّاه)
   2. `Cart_Tables.sql` (جداول `Carts` و`CartItems`)
   3. `Demo_Storefront_Data.sql` (متجرين منشورين + متجر غير منشور + منتجات وأكواد خصم)
2. في `OnlineDemo_PL/appsettings.json` خلّي الـ connection string:
   `Server=.;Database=LocalyDb;Encrypt=false;Trusted_Connection=True;`
3. `dotnet build` ثم شغّل المشروع.

## الروابط للتجربة
| الرابط | بيعرض إيه |
|---|---|
| `/` | اكتشاف المتاجر المنشورة + بحث |
| `/cairo-leather` | الصفحة الرئيسية للمتجر |
| `/cairo-leather/catalog` | الكتالوج (تصنيف، سعر، متاح فقط، ترتيب، بحث `?q=`) |
| `/cairo-leather/product/{id}` | تفاصيل المنتج + Add to bag |
| `/cairo-leather/cart` | السلة (كود خصم: `WELCOME10`) |
| `/cairo-leather/cart/handoff` | **صفحة مؤقتة** بتعرض اللي بيتسلم لطلعت |
| `/nile-ceramics` | متجر تاني، وسلته منفصلة |
| `/alex-soap-house` | غير منشور = 404 للزبون |
| `/alex-soap-house?preview=1` | معاينة المالك (الشراء متوقف + تنبيه) |

## الربط بالـ schema
| المفهوم | الجدول |
|---|---|
| المتجر | `Tenants` (يفتح للزبون لو `Status='Active'` و`IsPublished=1`) + `StoreSettings` (الوصف، لون المتجر من `ThemeJson` مثل `{"accent":"#226b52"}`) |
| المنتج | `Products` (`Status='Published'` بس بيظهر) + `Categories` |
| الخصم | `Discounts` (`Percentage` / `FixedAmount`، حد أدنى، فترة، حد استخدام) |
| السلة | `Carts` + `CartItems` (جداول جديدة في `Cart_Tables.sql`) |

## اللي بيتسلم لطلعت (Checkout)
`ICartService.GetCheckoutHandoffAsync(tenantId, owner)` بترجّع `CheckoutHandoff`:
`CartId, TenantId, StoreName, StoreSlug, CustomerId (null = ضيف), GuestToken, AllowGuestCheckout, Currency, ShippingFlatFee, Lines[ProductId, Sku, Name, UnitPrice, Quantity], Subtotal, DiscountId, DiscountCode, Discount, TotalBeforeDelivery`.
أرقامها متوافقة مع قيود `Orders`: `GrandTotal = Subtotal - DiscountTotal + ShippingTotal`.
بعد إنشاء الطلب الـ Checkout لازم يخصم `StockQty` ويزوّد `Discounts.UsedCount` ويسجّل `DiscountRedemptions` ويفضّي السلة.

## نقاط لازم تتحدد مع الفريق
| نقطة | التفاصيل | مع مين |
|---|---|---|
| **تسجيل دخول الزبون** | متوصّل خلاص بـ `ICurrentCustomerService` بتاعة أحمد (PR #1). لو الزبون مسجّل دخول في المتجر ده السلة بتتربط بحسابه، وسلة الضيف (لو موجودة) بتتدمج فيها تلقائي عن طريق `MergeGuestCartAsync`. حسابه: `/{slug}/account/...` | أحمد (تم) |
| **الـ slug المحجوز** | مسارات المتجر `/{slug}` عليها قيد `storeSlug` (`Routing/StoreSlugRouteConstraint.cs`) بيمنع أسماء زي `home`, `css`, `account`, `cart`... وأي اسم فيه نقطة. لازم نمنع نفس الأسماء وقت إنشاء متجر جديد | صاحب تسجيل المالك |
| **تسجيل الخدمات** | في `Demo_BLL/DependencyInjection.cs` تحت `// Shop / cart` (داخل `AddBusinessLogic`) | — |
| **قاعدة البيانات** | بعد PR #1 لازم تتعمل من جديد بالترتيب: `Localy_DB.sql` ثم `Cart_Tables.sql` ثم `Demo_Storefront_Data.sql` | الكل |
| معاينة المالك | `?preview=1` مؤقتة وبتتبدل بفحص إن المستخدم عضو في `TenantMemberships` للمتجر | صاحب تسجيل المالك |
| `Cart/Handoff` | تتشال، و`CartController.Checkout` يعمل `RedirectToAction("Index","Checkout")` | طلعت |
| صور المنتجات | `ProductImages.ObjectKey` مفيش لها storage URL متحدد، فبنعرض مربعات بديلة | جبريل |

## قواعد السلة (مأخوذة من تصميم Localy)
- سلة لكل (متجر + زبون) أو (متجر + ضيف بـ cookie `guest_token`).
- المنتج الـ Draft/Archived بيختفي من السلة. السعر لو اتغير بيظهر تنبيه لحد ما الزبون يكمّل للـ checkout.
- الكمية متحدّدة بالمخزون. الشراء متوقف لو المتجر مش `Active` ومنشور.

## تصليح ضروري في كود الـ DAL
22 ملف في `Demo_DAL/Configurations` كان فيهم `b.HasKey(x => Id)` (و`x => TenantId` و`x => Slug`) من غير `x.`، وده خطأ compile. اتصلّحوا لـ `x => x.Id` إلخ.
لو حد من الفريق صلّحهم في فرع تاني، التعديل متطابق وهيتدمج من غير تعارض.

## مش مختبر لسه
الكود اتكتب من غير `dotnet build` (مفيش SDK في بيئة الكتابة). أول حاجة: `dotnet build` وصلّح أي خطأ بسيط.


> ملاحظة: الكود اتكتب ودُمج من غير ما يتعمل له build في بيئة الكتابة (مفيش dotnet). لازم `dotnet build OnlineDemo.slnx` عندك قبل أي commit.
