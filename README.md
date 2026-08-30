# 🚂 RAILS OF SHADOW - أطياف السكة

> لعبة بقاء على الجوال - قطار متحرك في عالم مفتوح مليء بالمخاطر
> 
> Mobile Survival Game - Operate a train in a dangerous open world

![iOS](https://img.shields.io/badge/iOS-13.0+-blue.svg)
![Unity](https://img.shields.io/badge/Unity-2022%20LTS-blue.svg)
![License](https://img.shields.io/badge/License-MIT-green.svg)
![Status](https://img.shields.io/badge/Status-In%20Development-orange.svg)

---

## 📋 وصف المشروع

لعبة مغامرة وبقاء حيث تتحكم في قطار متحرك من منظور أول شخص، مع استكشاف خريطة ضخمة، جمع موارد، القتال ضد حيوانات مفترسة، والتجارة مع التجار المتجولين.

## 🎮 المزايا الرئيسية

### 🚂 نظام القطار
- ✅ التحكم الكامل في القطار (تسريع/إيقاف/توجيه)
- ✅ منظور أول شخص محسّن للجوال
- ✅ تطوير وتحسين القطار
- ✅ نظام وقود وصيانة
- ✅ تخزين الموارد في القطار

### 📦 نظام الموارد
- 🪨 الحديد (Iron)
- 🌳 الخشب (Wood)
- ⚫ الفحم (Coal)
- ⭐ الذهب (Gold)
- 💧 الماء (Water)

### 🔫 نظام الأسلحة
- 🔫 مسدس (Pistol)
- 🔫 رشاش (Submachine Gun)
- 🔥 قنبلة مولوتوف (Molotov Cocktail)
- 🏹 قوس ونشاب (Crossbow)

### 🦁 الحيوانات المفترسة
- 🐻 الدب (Bear)
- 🦁 الأسد (Lion)
- 🐅 النمر (Tiger)
- 🐆 الجاكور (Jaguar)
- 🐺 الذئب (Wolf)

### 🌍 العالم المفتوح
- 🗺️ خريطة ضخمة (مُحسّنة للجوال)
- 🏔️ بيئات متنوعة (صحراء، غابات، جبال)
- 🏠 مناطق آمنة وخطرة
- 🌙 نظام الليل والنهار

### 🛍️ نظام التجارة
- 🤝 تاجر متجول (Traveling Merchant)
- 💰 شراء وبيع الموارد
- 📊 نظام أسعار ديناميكي
- 🎁 مهام وعروض خاصة

## 🛠️ التقنيات

| العنصر | التقنية |
|-------|---------|
| **المحرك** | Unity 2022 LTS |
| **لغة البرمجة** | C# |
| **النظام الأساسي** | iOS 13.0+ |
| **الرسوميات** | Mobile Optimized Graphics |

## 📁 هيكل المشروع

```
RAILS-OF-SHADOW/
├── Assets/
│   ├── Scripts/
│   │   ├── Characters/
│   │   │   ├── PlayerController.cs
│   │   │   └── CharacterStats.cs
│   │   ├── Train/
│   │   │   ├── TrainController.cs
│   │   │   ├── TrainUpgrade.cs
│   │   │   └── TrainStorage.cs
│   │   ├── Weapons/
│   │   │   ├── Weapon.cs
│   │   │   ├── Pistol.cs
│   │   │   ├── SubmachineGun.cs
│   │   │   ├── MolotovCocktail.cs
│   │   │   └── Crossbow.cs
│   │   ├── Resources/
│   │   │   ├── Resource.cs
│   │   │   ├── ResourceManager.cs
│   │   │   └── ResourceTypes.cs
│   │   ├── Animals/
│   │   │   ├── AnimalAI.cs
│   │   │   ├── Bear.cs
│   │   │   ├── Lion.cs
│   │   │   ├── Tiger.cs
│   │   │   ├── Jaguar.cs
│   │   │   └── Wolf.cs
│   │   ├── Merchants/
│   │   │   ├── Merchant.cs
│   │   │   ├── TradeSystem.cs
│   │   │   └── PriceCalculator.cs
│   │   ├── UI/
│   │   │   ├── MainMenuUI.cs
│   │   │   ├── GameHUD.cs
│   │   │   ├── InventoryUI.cs
│   │   │   ├── MerchantUI.cs
│   │   │   └── SettingsUI.cs
│   │   ├── Systems/
│   │   │   ├── GameManager.cs
│   │   │   ├── SaveSystem.cs
│   │   │   ├── AudioManager.cs
│   │   │   └── InputManager.cs
│   │   └── Utilities/
│   │       ├── Constants.cs
│   │       ├── Extensions.cs
│   │       └── Helpers.cs
│   ├── Prefabs/
│   ├── Scenes/
│   ├── Textures/
│   ├── Models/
│   ├── Sounds/
│   └── Animations/
├── Documentation/
├── .gitignore
├── LICENSE
└── README.md
```

## 🎮 طريقة اللعب

### الأهداف الأساسية:
1. 🚂 **تطوير القطار** - جمع موارد لتحسين قطارك
2. 🗺️ **الاستكشاف** - اكتشف المناطق الجديدة والموارد
3. 🔫 **البقاء على قيد الحياة** - تجنب أو قاتل الحيوانات المفترسة
4. 💰 **التجارة** - بيع الموارد واشترِ معدات جديدة
5. 🏆 **الإنجازات** - أكمل المهام الخاصة

## 🚀 البدء السريع

### المتطلبات:
- Unity 2022 LTS أو أحدث
- Xcode 14+ (لبناء iOS)
- macOS 12+ (لتطوير iOS)

### التثبيت:
```bash
# استنساخ المستودع
git clone https://github.com/aahhkk4217-gif/RAILS-OF-SHADOW.git

# فتح المشروع في Unity
cd RAILS-OF-SHADOW
# افتح Unity وحدد المجلد

# بناء لـ iOS
# في Unity: File > Build Settings > iOS > Build
```

## 📖 التوثيق

- 📄 [GAMEPLAY.md](Documentation/GAMEPLAY.md) - شرح طريقة اللعب
- 📄 [SYSTEMS.md](Documentation/SYSTEMS.md) - شرح الأنظمة التقنية
- 📄 [DEVELOPER_GUIDE.md](Documentation/DEVELOPER_GUIDE.md) - دليل المطورين

## 🤝 المساهمة

نرحب بالمساهمات! 🎉

1. Fork المستودع
2. انشئ فرع جديد (`git checkout -b feature/AmazingFeature`)
3. احفظ التغييرات (`git commit -m 'Add some AmazingFeature'`)
4. ادفع إلى الفرع (`git push origin feature/AmazingFeature`)
5. فتح Pull Request

## 📝 الترخيص

هذا المشروع مرخص تحت رخصة MIT - انظر ملف [LICENSE](LICENSE) للمزيد من التفاصيل.

## 👥 الفريق

- **المطور الرئيسي:** aahhkk4217-gif
- **الحالة:** قيد التطوير 🔨

## 📧 التواصل

- 💬 افتح Issue لأي أسئلة أو اقتراحات
- 📞 تابعنا على GitHub

---

**⭐ إذا أعجبك المشروع، لا تنسى إضافة نجمة!**

**2026 © RAILS OF SHADOW - جميع الحقوق محفوظة**
