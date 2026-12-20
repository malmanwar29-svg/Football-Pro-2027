# Football Pro 2027 — V18 Player Package

هذه الحزمة تضيف أدوات للاعبين في Unity 6. وهي ملفات مصدر C# وليست APK أو نموذج لاعب ثلاثي الأبعاد.

## الملفات
- `FootballPlayerAnimationProV18.cs`: يربط سرعة اللاعب واتجاهه مع Animator.
- `FootballPlayerAppearanceV18.cs`: يبدّل خامات قميص الفريق الأساسي والاحتياطي.
- `FootballPlayerRigValidatorV18.cs`: يفحص وجود SkinnedMeshRenderer وHumanoid Avatar.

## طريقة الرفع من الهاتف
1. فك ضغط `Football_Pro_2027_V18.zip`.
2. افتح مستودع GitHub ثم `Add file` ثم `Upload files`.
3. ارفع مجلد `Assets` الموجود داخل الحزمة مع الحفاظ على المسارات.
4. اضغط `Commit changes`.

## إعداد Unity
### Animation
أضف `FootballPlayerAnimationProV18` إلى نفس كائن اللاعب الذي عليه Animator.
أنشئ هذه Parameters في Animator:
- `Speed` — Float
- `Sprint` — Bool
- `DirectionX` — Float
- `DirectionY` — Float
- `Shoot` — Trigger
- `Pass` — Trigger
- `Tackle` — Trigger
- `Skill` — Trigger
- `Celebrate` — Trigger

اربطها بحالات وحركات Animation Clips المناسبة. لا يكفي إنشاء Parameters وحدها لإنتاج حركة واقعية.

### Appearance
أضف `FootballPlayerAppearanceV18` إلى اللاعب، ثم عيّن خامة القميص الأساسي والاحتياطي ومكونات القميص في Inspector. لا تضع خامات الجلد ضمن `jerseyRenderers`.

### Rig validation
أضف `FootballPlayerRigValidatorV18` إلى اللاعب وشغّل المشهد. راجع Console.
يحتاج اللاعب الواقعي إلى نموذج FBX/GLB مُجهز بعظام (Skinned Mesh) وHumanoid Avatar وحركات حقيقية.

## تجنب التعارض
- لا تضف أكثر من نظام Animation Bridge على اللاعب نفسه. إذا كان `PlayerAnimationController` أو `FootballPlayerAnimationProV17` يكتب نفس Parameters، عطّله أو أزله قبل تشغيل V18.
- لا تضف مكوّن حركة جديداً من هذه الحزمة؛ استمر باستخدام نظام الحركة الحالي.
- احتفظ بنسخة من ملفات المستودع قبل استبدال أي ملف.
