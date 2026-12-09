# معماری جدید Device در پروژه GSM Modem

**نسخه:** 1.0\
**وضعیت:** تصمیمات معماری تأیید و قفل‌شده تا تاریخ 2026-12-09\
**محدوده:** ساختار داخلی `Device`، Componentها، مالکیت داده‌ها، وابستگی‌ها
و ارتباط بین کلاس‌ها

------------------------------------------------------------------------

## 1. هدف سند

این سند مرجع تصمیمات معماری جدید بخش `Device` در پروژه GSM Modem است.
هدف، ایجاد ساختاری روشن و قابل پیاده‌سازی برای تفکیک مسئولیت‌ها، مدیریت
منابع مشترک و کاهش وابستگی‌های غیرضروری است.

جهت‌گیری اصلی، بازآرایی تدریجی کد موجود است؛ نه ایجاد لایه‌ها و انتزاع‌های
اضافی. ساختار باید با محیط فعلی پروژه سازگار بماند:

-   C#
-   .NET Framework 4.8.1
-   C# 7.3
-   حفظ Public API فعلی `Device`
-   حفظ استقلال پروژه از UI
-   استفاده از Wrapper به‌عنوان Adapter ارتباط با DLL سازنده

این سند تصمیمات قفل‌شده را از مواردی که هنوز نیازمند بررسی در زمان
پیاده‌سازی هستند جدا می‌کند.

------------------------------------------------------------------------

## 2. مفاهیم و دسته‌بندی کلاس‌ها

### 2.1. Component

در این پروژه، **Component** یک کلاس مستقل با مسئولیت عملیاتی مشخص و طول
عمر کنترل‌شده توسط `Device` است.

ویژگی‌های Component:

1.  مسئولیت مشخصی در محدوده Device دارد.
2.  ممکن است رفتار، عملیات و وضعیت داخلی مرتبط با مسئولیت خود را نگهداری
    کند.
3.  می‌تواند به Componentهای دیگر وابسته باشد.
4.  وابستگی‌های موردنیاز خود را به‌صورت صریح دریافت می‌کند.
5.  توسط `Device` ساخته و مدیریت می‌شود.
6.  فقط در محدوده مسئولیت خود داده‌ها و وضعیت‌های مربوط را تغییر می‌دهد.

نمونه‌ها:

-   `DeviceBuffer`
-   `DeviceLogger`
-   `DeviceATCommandBasic`
-   `DeviceATCommand`
-   `DeviceUSSD`
-   `DeviceSMSSend`

### 2.2. Data / Model

کلاس‌هایی که هدف اصلی آن‌ها نگهداری یا نمایش داده است و مسئولیت عملیاتی
مستقل ندارند.

نمونه‌ها:

-   `BufferData`
-   `BufferDataItem`
-   `BufferPattern`
-   `BufferPatternItem`
-   `BufferAnalyzeResult`

این کلاس‌ها صرفاً به دلیل داشتن متدهای کمکی یا چند فیلد، Component محسوب
نمی‌شوند.

### 2.3. Runtime

مجموعه داده‌های وضعیت جاری و اطلاعات اجرایی یک Device است. Runtime توسط
`Device` ساخته و مالکیت می‌شود.

نمونه گروه‌ها:

-   State
-   Flags
-   Info
-   Execution
-   Properties
-   Buffer

Runtime محل نگهداری وضعیت است؛ به‌خودی‌خود Component عملیاتی محسوب نمی‌شود.

### 2.4. Configuration

مجموعه مقادیر تنظیماتی Device است. Configuration نیز توسط `Device` ساخته
و مالکیت می‌شود.

نمونه گروه‌ها:

-   General
-   Hardware
-   Network
-   Buffer
-   Execution
-   Automation
-   Communication
-   SMS
-   Inbox
-   SIM

Configuration داده‌های تنظیماتی را نگهداری می‌کند؛ اعمال تنظیمات سخت‌افزاری
یا ارتباطی، مسئولیت Component عملیاتی مربوط است.

### 2.5. Helper / Utility

کلاس یا توابعی برای عملیات عمومی و بدون وضعیت داخلی هستند. این توابع در
صورت نداشتن وابستگی به نمونه Device یا Component، به‌صورت `static` تعریف
می‌شوند.

نمونه:

-   `DeviceHelper`

Helper نباید به محل تجمع منطق عملیاتی Componentها تبدیل شود.

------------------------------------------------------------------------

## 3. مالکیت و طول عمر

### 3.1. مالکیت اصلی

`Device` مالک موارد زیر است:

-   نمونه‌های Componentهای اصلی
-   `DeviceRuntime`
-   `DeviceConfiguration`
-   نمونه مشترک `DeviceLogger`
-   نمونه مشترک `DeviceBuffer`
-   نمونه `ManshoorGsmDllWrapper`
-   منابع و اشیای داخلی مرتبط با چرخه عمر Device

ساخت و Dispose منابع در محدوده مالکیت `Device` انجام می‌شود؛ Componentهای
مصرف‌کننده نباید برای خود نمونه مستقل از منابع مشترک بسازند.

### 3.2. نمونه‌های مشترک

#### Logger

برای هر نمونه `Device` فقط یک `DeviceLogger` ساخته می‌شود. تمام
Componentهای نیازمند ثبت Log، همان نمونه را دریافت می‌کنند.

هیچ Component نباید Logger مستقل خود را بسازد.

#### Buffer

برای هر نمونه `Device` فقط یک `DeviceBuffer` ساخته می‌شود. Componentهای
نیازمند عملیات Buffer، همان نمونه را دریافت می‌کنند.

ساخت Buffer مستقل در هر Component ممنوع است؛ زیرا وضعیت و داده‌های Buffer
باید بین مصرف‌کنندگان مشترک باشد.

#### DllWrapper

نمونه Wrapper متعلق به `Device` است و Componentهای نیازمند ارتباط با DLL
باید از همان نمونه استفاده کنند. ساخت Wrapperهای مستقل و موازی در
Componentهای داخلی مجاز نیست، مگر آنکه تصمیم معماری جداگانه‌ای در آینده
آن را توجیه و تصویب کند.

------------------------------------------------------------------------

## 4. مالکیت Runtime و Configuration

باید بین **مالکیت داده** و **مسئولیت تغییر داده** تفاوت قائل شد.

-   مالکیت ساخت، نگهداری و طول عمر Runtime و Configuration با `Device`
    است.
-   مسئولیت تغییر هر مقدار با Componentی است که عملیات مرتبط با آن مقدار
    را انجام می‌دهد.

مثال‌ها:

  --------------------------------------------------------------------------------------------
  داده                    محل نگهداری                     مسئول معمول تغییر
  ----------------------- ------------------------------- ------------------------------------
  شمارنده موفقیت/شکست     `Runtime.Info.Counters`         `DeviceSMSSend`
  ارسال SMS                                               

  وضعیت داخلی Buffer      `Runtime.Buffer`                `DeviceBuffer`
  مانند LastIndex                                         

  شمارنده خطای Refresh    `Runtime.Info` یا گروه Runtime  `DeviceMaintenance`
                          تعیین‌شده                        

  وضعیت/ویژگی‌های SIM      `Runtime.Properties.SIM`        Component مسئول دریافت/به‌روزرسانی
                                                          SIM

  تنظیم AT Command Delay  `Configuration.Communication`   مقدار تنظیماتی توسط مالک/جریان
                                                          تنظیمات؛ اعمال توسط
                                                          `DeviceCommunicationConfiguration`

  تنظیمات SMS             `Configuration.SMS`             Component مسئول تنظیمات SMS، مطابق
                                                          قرارداد نهایی آن
  --------------------------------------------------------------------------------------------

بنابراین `Device` لازم نیست پس از هر عملیات، خروجی Component را دریافت
کند و همان داده را دوباره در Runtime ثبت کند. Component مسئول عملیات،
داده‌های مرتبط با همان عملیات را مستقیماً در زیرگروه Runtime دریافتی
به‌روزرسانی می‌کند.

این قاعده به معنی آزادی نامحدود Componentها برای تغییر تمام Runtime
نیست؛ هر Component فقط داده‌های مرتبط با مسئولیت خود را تغییر می‌دهد.

------------------------------------------------------------------------

## 5. قواعد وابستگی و ارتباط Componentها

### 5.1. تزریق وابستگی از طریق Constructor

Componentها وابستگی‌های موردنیاز خود را از طریق Constructor دریافت
می‌کنند.

نمونه مفهومی:

``` csharp
internal DeviceUSSD(
    DeviceLogger logger,
    DeviceBuffer buffer,
    DeviceATCommandBasic atCommandBasic)
{
    this._logger = logger;
    this._buffer = buffer;
    this._atCommandBasic = atCommandBasic;
}
```

نمونه بالا صرفاً برای نمایش الگوی وابستگی است؛ پارامترهای واقعی هر
Constructor پس از بررسی نیازهای کد تعیین می‌شوند.

### 5.2. عدم دریافت Reference کامل Device

روش مطلوب این نیست که هر Component یک Reference کامل به `Device` دریافت
کند و از طریق آن به تمام اعضای Device دسترسی داشته باشد.

الگوی زیر انتخاب نمی‌شود:

``` csharp
internal DeviceUSSD(Device device)
{
    this._device = device;
}
```

زیرا در این صورت مرز مسئولیت‌ها ضعیف می‌شود و Component به تمام امکانات
Device وابسته خواهد شد.

به‌جای آن، فقط Componentها و زیرگروه‌های Runtime/Configuration موردنیاز
تزریق می‌شوند.

### 5.3. تزریق زیرگروه‌های Runtime و Configuration

لازم نیست کل Runtime یا Configuration به هر Component داده شود.

Component باید فقط Reference به زیرگروه‌هایی را دریافت کند که واقعاً به
آن‌ها نیاز دارد.

برای مثال، اگر Component فقط به شمارنده‌های Runtime نیاز دارد، دریافت
زیرگروه Counters مناسب‌تر از دریافت کل Runtime است.

این تصمیم باعث می‌شود محدوده دسترسی و وابستگی هر Component مشخص باشد.

### 5.4. وابستگی Component به Component

وابستگی بین Componentها مجاز است و به‌خودی‌خود ایراد معماری محسوب نمی‌شود.

مثلاً `DeviceUSSD` برای اجرای فرمان AT می‌تواند به `DeviceATCommandBasic`
وابسته باشد.

قواعد:

1.  وابستگی باید صریح و قابل مشاهده باشد.
2.  وابستگی‌ها یک‌طرفه باشند.
3.  وابستگی چرخه‌ای ممنوع است.
4.  Component نباید برای دسترسی به Component دیگر، از Reference کامل
    `Device` استفاده کند.
5.  فقط وابستگی‌های واقعاً موردنیاز تزریق شوند.

نمونه مجاز:

``` text
DeviceUSSD
    └── DeviceATCommandBasic
```

نمونه غیرمجاز:

``` text
DeviceUSSD  ─────► DeviceATCommand
     ▲                   │
     └───────────────────┘
```

### 5.5. ترتیب ساخت

اگر Componentی به Component دیگری وابسته باشد، ابتدا وابستگی باید ساخته
شود و سپس Component مصرف‌کننده.

نمونه مفهومی:

``` csharp
this._atCommandBasic = new DeviceATCommandBasic(...);

this._ussd = new DeviceUSSD(
    this._atCommandBasic,
    ...
);
```

نمونه مشترک Logger و Buffer نیز باید پیش از Componentهای مصرف‌کننده ساخته
شود.

### 5.6. ارتباط از طریق منابع مشترک

Logger و Buffer منابع مشترک Device هستند؛ اما این موضوع به معنی دسترسی
خودکار همه Componentها به آن‌ها نیست. فقط Componentهایی که واقعاً به آن‌ها
نیاز دارند، Reference همان نمونه مشترک را دریافت می‌کنند.

------------------------------------------------------------------------

## 6. Helperها و توابع عمومی

توابع عمومی و بدون وضعیت داخلی، در صورت نداشتن وابستگی به نمونه‌ها،
می‌توانند در کلاس‌های `static` قرار بگیرند.

نمونه:

``` csharp
internal static class DeviceHelper
{
    internal static void SetValue<T>(
        T newValue,
        ref T internalValue,
        bool internalValueSet)
    {
        if (internalValueSet)
            internalValue = newValue;
    }
}
```

استفاده:

``` csharp
DeviceHelper.SetValue(...);
```

دسته‌بندی پیشنهادی:

  نوع تابع                         محل مناسب
  -------------------------------- ------------------------
  تغییر مقدار عمومی و بدون وضعیت   Helper
  اعتبارسنجی عمومی و مشترک         Helper مربوطه
  تبدیل عمومی داده                 Helper مربوطه
  مدیریت نتیجه یک عملیات Device    Component مسئول عملیات
  اجرای DLL                        DllWrapper
  تغییر وضعیت داخلی Buffer         DeviceBuffer
  منطق اختصاصی SMS یا USSD         Component مربوطه

هر تابع موجود در `Device` نباید به‌صورت خودکار به Helper منتقل شود. معیار
انتقال، عمومی و بدون وضعیت بودن آن است.

------------------------------------------------------------------------

## 7. ساختار Componentهای اصلی

ساختار زیر نقشه اولیه Componentهای موردنظر است. وجود هر Component به
معنی آن نیست که تمام جزئیات داخلی آن در این مرحله نهایی شده است.

``` text
Device
│
├── DeviceRuntime
├── DeviceConfiguration
│
├── DeviceLogger
├── ErrorTracer
├── DeviceBuffer
│
├── DeviceLifecycle
├── DeviceMaintenance
│
├── DeviceUSBInterface
├── DeviceIdentity
├── DeviceProperties
│
├── DeviceATCommandBasic
├── DeviceATCommand
├── DeviceCommunicationConfiguration
│
├── DeviceSMSSend
├── DeviceUSSD
│
└── DeviceHelper
```

### 7.1. Device

نقش:

-   Facade عمومی Device
-   مالک Componentها و منابع اصلی
-   مالک Runtime و Configuration
-   نقطه ورود عملیات عمومی
-   حفظ Public API فعلی

مصرف‌کنندگان بیرونی نباید مجبور باشند ساختار داخلی Componentها را
بشناسند.

نمونه استفاده مطلوب:

``` csharp
device.SendSMS(...);
device.Refresh();
device.Dispose();
```

در صورت نیاز، دسترسی داخلی بین Componentها از طریق Referenceهای تزریق‌شده
انجام می‌شود؛ نه با آشکار کردن تمام Componentهای داخلی در Public API.

### 7.2. DeviceLifecycle

مسئول چرخه عمر Device:

-   راه‌اندازی اولیه
-   بارگذاری و بررسی DLL
-   مقداردهی اولیه منابع
-   عملیات مرتبط با Dispose

مالکیت نهایی Wrapper همچنان با Device است؛ Lifecycle عملیات چرخه عمر را
مدیریت می‌کند.

### 7.3. DeviceMaintenance

مسئول عملیات نگهداری و بازیابی Device:

-   Refresh
-   Recovery
-   عملیات ترکیبی مرتبط با نگهداری
-   هماهنگی با USBInterface و Properties در محدوده Workflowهای مربوط

### 7.4. DeviceUSBInterface

یک Component مستقل و نمونه‌سازی‌شده است.

مسئول عملیات سطح USB و تعاملات مرتبط با انتخاب/دسترسی دستگاه از مسیر USB
و DLL، مطابق تقسیم مسئولیت نهایی با Identity است.

### 7.5. DeviceIdentity

مسئول **عملیات هویتی دستگاه** است، نه نگهداری اطلاعات هویتی.

نمونه مسئولیت‌ها:

-   Select By Index
-   Select By DeviceNumber
-   DeviceNumber Get
-   DeviceNumber Set
-   DeviceNumber Change
-   Device Unselect

اطلاعاتی مانند IMEI و Hardware Model در Properties نگهداری می‌شوند، نه در
Identity.

تقسیم دقیق عملیات بین `DeviceIdentity` و `DeviceUSBInterface` باید در
طراحی نهایی هر Workflow مشخص شود و از تکرار مسئولیت جلوگیری شود.

### 7.6. DeviceProperties

مسئول Workflowهای دریافت و به‌روزرسانی ویژگی‌های Device است؛ از جمله
ویژگی‌های Hardware، SIM و Network.

ساختار گروه‌بندی Properties باید مطابق مدل Runtime باشد.

### 7.7. DeviceBuffer

مسئولیت:

-   عملیات Buffer
-   مدیریت داده‌ها و وضعیت داخلی Buffer
-   جمع‌آوری و تحلیل داده‌های خام
-   بررسی و تحلیل پیام‌های دریافتی
-   مدیریت الگوهای تحلیل Buffer

برای هر Device فقط یک نمونه وجود دارد و مصرف‌کنندگان آن همان نمونه را
دریافت می‌کنند.

### 7.8. DeviceLogger و ErrorTracer

`DeviceLogger` مسئول ثبت Log و تاریخچه عملیات است.

`ErrorTracer` مسئول ردیابی اطلاعات خطا است.

هر دو در محدوده Device مدیریت می‌شوند. جزئیات تعامل ErrorTracer و Runtime
Error در مرحله بازبینی مدیریت خطا نهایی می‌شود.

------------------------------------------------------------------------

## 8. معماری AT Command

AT Command به دو Component مستقل تقسیم می‌شود.

### 8.1. DeviceATCommandBasic

لایه پایه اجرای AT Command از طریق DLL.

مسئولیت‌ها:

-   ارسال فرمان AT از طریق Wrapper
-   دریافت پاسخ خام
-   مدیریت خطاهای اجرای فرمان
-   Timeout اجرای فرمان
-   ثبت Log اجرای فرمان

این Component مسئول تفسیر مفهومی پاسخ‌هایی مانند Signal، IMEI یا SIM
Status نیست.

وابستگی اصلی:

``` text
DeviceATCommandBasic
    └── ManshoorGsmDllWrapper
```

### 8.2. DeviceATCommand

لایه مدیریت فرمان‌های شناخته‌شده مودم.

نمونه مسئولیت‌ها:

-   دریافت Signal
-   دریافت اطلاعات مودم و شبکه
-   دریافت IMEI
-   بررسی وضعیت SIM
-   تنظیم SMS Center
-   سایر فرمان‌های شناخته‌شده و مرتبط با تنظیم/دریافت اطلاعات مودم

این Component از `DeviceATCommandBasic` برای اجرای فرمان استفاده می‌کند و
در صورت نیاز پاسخ را تحلیل و به خروجی معنادار تبدیل می‌کند.

``` text
DeviceATCommand
    └── DeviceATCommandBasic
            └── ManshoorGsmDllWrapper
```

------------------------------------------------------------------------

## 9. DeviceCommunicationConfiguration

### 9.1. مسئولیت

`DeviceCommunicationConfiguration` مسئول مدیریت و **اعمال تنظیمات
ارتباطی مودم در طول اجرای برنامه** است.

این Component صرفاً برای Initialize اولیه نیست.

تنظیمات موردنظر:

1.  PDU Mode
2.  SMS Character Type
3.  AT Command Delay

### 9.2. تغییرپذیری تنظیمات

این تنظیمات ممکن است در طول اجرای برنامه چندین بار تغییر کنند و مقدار
مناسب آن‌ها به نوع عملیات جاری وابسته باشد.

بنابراین:

-   نباید آن‌ها را تنظیمات ثابت و یک‌باره فرض کرد.
-   مقدار تنظیمات در `DeviceConfiguration.Communication` نگهداری می‌شود.
-   `DeviceCommunicationConfiguration` مسئول اعمال تنظیمات موردنیاز در
    زمان مناسب است.
-   عملیات مصرف‌کننده می‌تواند متناسب با نوع کار، تنظیمات موردنیاز را
    درخواست کند.

### 9.3. تفکیک نگهداری از اعمال

  بخش                                   مسئولیت
  ------------------------------------- -------------------------------
  `DeviceConfiguration.Communication`   نگهداری مقادیر تنظیمات
  `DeviceCommunicationConfiguration`    مدیریت و اعمال تنظیمات
  `DeviceATCommand`                     اجرای فرمان‌های شناخته‌شده مودم
  `DeviceATCommandBasic`                اجرای پایه فرمان از طریق DLL

جریان مفهومی:

``` text
Operation (SMS / USSD / ...)
        │
        ▼
DeviceCommunicationConfiguration
        │
        ├── Determine required settings
        ├── Apply PDU Mode
        ├── Apply SMS Character Type
        └── Apply AT Command Delay
        │
        ▼
DeviceATCommand / DeviceATCommandBasic
```

### 9.4. نکته باز برای مرحله پیاده‌سازی

باید سازوکاری مشخص شود تا Component بتواند وضعیت تنظیمات اعمال‌شده روی
مودم را با مقادیر موردنیاز عملیات مقایسه کند.

نباید فرض شود مقدار ثبت‌شده در Configuration الزاماً با وضعیت واقعی مودم
یکسان است.

جزئیات این سازوکار، زمان اعمال مجدد و مدیریت شکست تنظیمات در مرحله طراحی
و بازنویسی همین Component مشخص می‌شود.

------------------------------------------------------------------------

## 10. شمای اولیه ارتباط Componentها

نمودار زیر ارتباط‌های اصلی و مورد انتظار را نشان می‌دهد. این نمودار
جایگزین بررسی دقیق Call Graph هر Workflow نیست.

``` text
Device
│
├── DeviceLogger
├── DeviceBuffer
├── DeviceRuntime
├── DeviceConfiguration
│
├── DeviceATCommandBasic
│    └── ManshoorGsmDllWrapper
│
├── DeviceATCommand
│    └── DeviceATCommandBasic
│
├── DeviceCommunicationConfiguration
│    └── DeviceATCommand
│
├── DeviceUSSD
│    ├── DeviceATCommandBasic
│    └── DeviceBuffer
│
├── DeviceSMSSend
│    ├── DeviceATCommandBasic (در صورت نیاز)
│    ├── DeviceATCommand (در صورت نیاز)
│    └── DeviceBuffer
│
├── DeviceUSBInterface
│    ├── DeviceATCommandBasic (در صورت نیاز)
│    └── DeviceBuffer (در صورت نیاز)
│
├── DeviceProperties
│    ├── DeviceATCommand
│    └── DeviceBuffer (در صورت نیاز)
│
└── DeviceMaintenance
     ├── DeviceUSBInterface
     └── DeviceProperties
```

عبارت «در صورت نیاز» عمدی است: وابستگی نهایی هر Component باید با بررسی
توابع واقعی و Workflowهای موجود تعیین شود. نباید صرفاً بر اساس نمودار،
وابستگی غیرضروری اضافه کرد.

------------------------------------------------------------------------

## 11. قواعد قفل‌شده معماری

  ----------------------------------------------------------------------------------
  شناسه                   قانون                              وضعیت
  ----------------------- ---------------------------------- -----------------------
  A01                     Component کلاس مستقل با مسئولیت    LOCK
                          عملیاتی مشخص است.                  

  A02                     Device مالک نمونه‌سازی و طول عمر    LOCK
                          Componentها است.                   

  A03                     Device مالک Runtime و              LOCK
                          Configuration است.                 

  A04                     Componentها وابستگی‌های موردنیاز    LOCK
                          خود را از Constructor دریافت       
                          می‌کنند.                            

  A05                     Componentها Reference کامل Device  LOCK
                          را برای دسترسی عمومی دریافت        
                          نمی‌کنند.                           

  A06                     تزریق زیرگروه‌های موردنیاز Runtime  LOCK
                          و Configuration بر تزریق کل آن‌ها   
                          ترجیح دارد.                        

  A07                     وابستگی یک‌طرفه بین Componentها     LOCK
                          مجاز است.                          

  A08                     وابستگی چرخه‌ای بین Componentها     LOCK
                          ممنوع است.                         

  A09                     Logger برای هر Device یک نمونه     LOCK
                          مشترک دارد.                        

  A10                     Buffer برای هر Device یک نمونه     LOCK
                          مشترک دارد.                        

  A11                     Componentها نباید برای خود Logger  LOCK
                          یا Buffer مستقل بسازند.            

  A12                     Component مسئول عملیات، مسئول      LOCK
                          تغییر داده‌های مرتبط با همان عملیات 
                          است.                               

  A13                     Helperهای عمومی و بدون وضعیت       LOCK
                          به‌صورت Static تعریف می‌شوند.        

  A14                     Device همچنان Facade و نقطه ورود   LOCK
                          عمومی باقی می‌ماند.                 

  A15                     Public API فعلی Device حفظ می‌شود.  LOCK

  A16                     ATCommandBasic و ATCommand دو      LOCK
                          Component مستقل هستند.             

  A17                     DeviceCommunicationConfiguration   LOCK
                          مسئول اعمال تنظیمات ارتباطی در طول 
                          اجرای برنامه است.                  

  A18                     تنظیمات PDU Mode، SMS Character    LOCK
                          Type و AT Command Delay می‌توانند   
                          متناسب با نوع عملیات چندین بار     
                          تغییر کنند.                        

  A19                     DeviceUSBInterface یک Component    LOCK
                          مستقل و نمونه‌سازی‌شده است.          

  A20                     DeviceIdentity مسئول عملیات هویتی  LOCK
                          و انتخاب دستگاه است، نه نگهداری    
                          اطلاعات هویتی.                     
  ----------------------------------------------------------------------------------

------------------------------------------------------------------------

## 12. مواردی که هنوز باید در مرحله طراحی جزئیات مشخص شوند

موارد زیر با تصمیمات قفل‌شده تناقض ندارند؛ جزئیات اجرایی آن‌ها هنوز بررسی
نشده است:

1.  تعیین دقیق پارامترهای Constructor هر Component بر اساس نیاز واقعی
    توابع آن.
2.  تعیین دقیق Call Graph و وابستگی‌های واقعی Componentها.
3.  تقسیم نهایی عملیات بین `DeviceIdentity` و `DeviceUSBInterface`.
4.  تعیین جزئیات Workflowهای `DeviceLifecycle` و `DeviceMaintenance`.
5.  تعیین سازوکار تشخیص اختلاف بین تنظیمات موردنیاز ارتباطی و تنظیمات
    واقعاً اعمال‌شده روی مودم.
6.  تعیین زمان و ترتیب اعمال PDU Mode، SMS Character Type و AT Command
    Delay.
7.  نهایی‌کردن ارتباط `ErrorTracer`، `DeviceLogger` و Runtime Error.
8.  تعیین جزئیات داخلی و APIهای Componentها بدون تغییر Public API فعلی
    Device.
9.  بررسی و حذف تدریجی کدهای قدیمی پس از انتقال کامل ارجاعات.

این موارد نباید باعث بازگشت به بحث‌های کلی معماری شوند؛ هر مورد در زمان
بازنویسی Component مربوط بررسی و نهایی می‌شود.

------------------------------------------------------------------------

## 13. اصول اجرایی بازنویسی

برای اجرای معماری:

1.  ابتدا ساختار و وابستگی‌های Component موردنظر بررسی شود.
2.  Constructor و وابستگی‌های واقعی آن مشخص شود.
3.  Component توسط Device ساخته شود.
4.  عملیات به Component منتقل شود.
5.  فراخوانی‌های داخلی و ارجاعات قدیمی اصلاح شوند.
6.  Public API در Device حفظ و به Component مربوط Delegate شود.
7.  پس از هر مرحله، Build و بررسی خطاهای Compile انجام شود.
8.  کد قدیمی فقط پس از اطمینان از انتقال تمام ارجاعات حذف شود.

بازنویسی باید تدریجی و کم‌ریسک باشد. تغییرات غیرضروری در Componentهای
خارج از محدوده مرحله جاری انجام نشود.

------------------------------------------------------------------------

**پایان سند --- Device Architecture v1.0**
