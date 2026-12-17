RAW Develop Studio
==================

برنامج ويندوز صغير بيفتح محرر Camera Raw بتاعك من قائمة «فلتر»،
والمحرر نفسه هو ملف index.html اللي انت بعتّه، جوّه البرنامج زي ما هو بالحرف.

ملفات المشروع:
  .github/workflows/build-windows.yml   ملف البناء على جيت هاب
  RawDevelopShell/                      كود البرنامج
  RawDevelopShell/Assets/index.html     المحرر بتاعك (متغيّرش فيه حاجة)

خطوات البناء (مرة واحدة):
  1. اعمل ريبو جديد اسمه rawdevelop-studio واختار Public.
  2. ارفع كل اللي جوه الفولدر ده (مش الفولدر نفسه) على الريبو.
  3. تبويب Actions ← بناء البرنامج ← Run workflow.
  4. استنى لحد ما تظهر علامة ✔ خضراء (حوالي 5 لـ 10 دقايق).
  5. نزّل الملف من تبويب Releases، أو من Artifacts في صفحة الـ run.

التشغيل:
  فك ضغط RAW-Develop-Studio-win64.zip، ودوس مرتين على
  "RAW Develop Studio.exe"، وبعدها من قائمة فلتر ← Camera Raw.

ملاحظات:
  - البرنامج أوفلاين بالكامل، مفيش أي حاجة بتتحمّل من النت وقت التشغيل.
  - لو أول مرة ويندوز قال SmartScreen: اضغط More info ← Run anyway.
