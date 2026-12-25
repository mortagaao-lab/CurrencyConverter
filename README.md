# Currency Converter Application
المشروع النهائي لمساق البرمجة المرئية - جامعة الأقصى

بيانات الدخول: Admin / 123

## الأصناف (Classes)
- AuthService (IAuthService): التحقق من بيانات الدخول
- LoginForm: شاشة تسجيل الدخول
- MainForm: القائمة الجانبية والتنقل بين الصفحات
- BasePage: صنف مجرد ترث منه كل الصفحات
- HomePage, RatesPage, ConvertPage, FavoritesPage, AnalysisPage: صفحات النظام
- RateSheet: أسعار يوم واحد
- JsonRateReader (IRateReader): قراءة ملف JSON والتحقق منه
- RateArchive: أرشيف الأسعار مرتب حسب التاريخ
- ConversionService: حساب التحويل
- FavoritesStore: المفضلة المؤقتة

## تراكيب البيانات
- Dictionary: أسعار العملات (الرمز ← السعر)
- SortedList: الأرشيف مرتباً زمنياً
- List و Tuple: أزواج المفضلة ونقاط الرسم

## مبادئ OOP
- التغليف: البيانات private في RateSheet و FavoritesStore
- التجريد: الصنف المجرد BasePage
- الوراثة: الصفحات ترث من BasePage
- تعدد الأشكال: MainForm.Open تتعامل مع أي BasePage وتستدعي LoadData الخاصة بها
- الواجهات: IAuthService و IRateReader

## حالات الاختبار
| الحالة | النتيجة المتوقعة |
|---|---|
| دخول بكلمة مرور خاطئة | رسالة خطأ ومسح كلمة المرور |
| دخول Admin / 123 | فتح الشاشة الرئيسية |
| تاريخ 2026-12-01 ثم 2026-12-05 | سعر ILS من 3.2482 إلى 3.2839 |
| تحويل 100 USD إلى ILS (أحدث سعر) | 328.3900 |
| إدخال مبلغ سالب | لا يظهر ناتج، وتظهر رسالة عند الضغط على تحويل |
| إضافة نفس الزوج مرتين | صف واحد فقط |
| تسجيل الخروج ثم الدخول | المفضلة فارغة |
| تحليل ILS من 12-01 إلى 12-05 | 5 نقاط وأعلى سعر 3.2904 |
| تاريخ البداية بعد النهاية | رسالة خطأ |

## المصادر
- Deitel, Visual C# How to Program, 6th Edition
- https://learn.microsoft.com/en-us/dotnet/api/system.web.script.serialization.javascriptserializer
- https://learn.microsoft.com/en-us/dotnet/api/system.windows.forms.datagridview
- https://learn.microsoft.com/en-us/dotnet/api/system.windows.forms.datavisualization.charting.chart