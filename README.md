<div dir="rtl" lang="he">

# Light in the Tunnel — מטלה 6: תהליך הפתיחה ובניית עולם

מאגר של מטלה 6 (חלק א) בקורס פיתוח משחקי מחשב (5787) באוניברסיטת אריאל. כאן המשחק האמיתי, "אור במנהרה", **בתלת-ממד ובגוף ראשון**.

* **לשחק:** (הקישור לאיץ' ייכנס כאן אחרי ההעלאה)
* חלק ב של המטלה (רמה אחת בדו-ממד עם Tilemap) נמצא במאגר נפרד: [Game-development-Ariel/tilemap](https://github.com/Game-development-Ariel/tilemap)
* מסמך העיצוב של המשחק, מהמטלה הקודמת: [dramatic-elements.md](https://github.com/Game-development-Ariel/ex5/blob/main/dramatic-elements.md)

## מצב העבודה

| סעיף | מצב |
|---|---|
| **א1, תהליך הפתיחה** | עובד מתחילתו ועד סופו: סרט הפתיחה, ההתעוררות ושלב הלימוד. נבדק גם בעורך וגם בדפדפן |
| **א2, שלוש רמות נוספות ותפריט** | עוד לא התחלנו. התשתית מוכנה: כל רמה היא נכס [LevelLayout](Assets/Scripts/Level/LevelLayout.cs) של טקסט, ו-[TunnelBuilder](Assets/Scripts/Editor/TunnelBuilder.cs) בונה ממנו מנהרה |

## תהליך הפתיחה: מה רואים

0. **התפריט הראשי.** שם המשחק על מסך שחור, עם אור חלש שמהבהב כמו נורה רחוקה. "Begin" מתחיל את הסרט, ו-"How to play" פותח דף עם המקשים. הכפתורים עובדים בעכבר, וגם בחצים וב-Enter.
1. **סרט הפתיחה** (55 שניות, בלי שליטה, לפי "הפתיחה, שנייה אחרי שנייה" במסמך העיצוב). הסרט הוא סצנה מונפשת בשכבות:

| שנייה | מה רואים | מה שומעים |
|---|---|---|
| 0 עד 3 | מסך שחור: "Play with headphones, in the dark." | שקט |
| 3 עד 15 | המסיבה לפני הזריחה: צלליות בלי פנים קופצות בקצב, ואלומות אור צבעוניות סורקות את השמיים. השמיים מתבהרים לאט | המוזיקה |
| 15 עד 18 | השמש עולה, ויד מורמת אל השמיים עם הצמיד מהפסטיבל, שזוהר בצבעי המסיבה | המוזיקה בשיא |
| 18 | הכול קופא לשנייה | המוזיקה נקטעת |
| 19 עד 30 | שובלי רקטות בשמיים, הצלליות רצות לכל הכיוונים, עשן עולה, הצבעים דוהים והתמונה רועדת | דופק |
| 30 עד 40 | הנפילה: התמונה נוטה, והשוליים משחירים | נשימה |
| 40 עד 45 | ידיים נכנסות משני צדי המסך, ואז שחור | נשימה |
| 50 עד 55 | "The seventh of October." | שקט |

   לא רואים פנים, לא רואים מי יורה ולא רואים אף אחד נפגע. Enter מדלג על הסרט, כבר בפעם הראשונה (אפשר לכבות את זה ב-Inspector של OpeningFilm, בשדה Can Skip First Viewing).

2. **ההתעוררות.** העיניים נפתחות לאט, נעצמות שוב, ונפתחות. הגיבור שוכב ליד המזרן ומסתכל על דלת התא.

   **הימים הקפואים (ימים 1 עד 5).** כמו במסמך העיצוב: חמישה ימים הגיבור לא מסוגל לזוז מפחד. בכל יום קורה דבר אחד, ולשחקן יש פעולה אחת עם E. הדבר היחיד שמשתנה הוא מד התקווה, והסיבה לכל שינוי נכתבת לידו. כשהתקווה נמוכה שדה הראייה צר וחשוך, והוא נפתח כשהיא עולה. כך השחקן לומד מה מוריד תקווה ומה מעלה אותה לפני שעשה צעד, ומבין למה שלב הלימוד מתחיל ביום 5.

   | יום | מה קורה | מה E עושה | התקווה |
   |---|---|---|---|
   | 1 | צעדים מתקרבים ומתרחקים, וצחוק מאחורי הדלת | לעצום עיניים | 15, ויורדת ל-10 |
   | 2 | מגש על הרצפה: חצי פיתה ומים מלוחים | לאכול ולשתות | 15 |
   | 3 | המגש שוב | לאכול, ולחרוט קו בקיר | 20 |
   | 4 | המגש, ושומר שעובר במסדרון | לאכול, ולהקשיב | 25 |
   | 5 | אין מגש. הפה יבש | להסתכל על הצמיד | 30, והגיבור קם |

   מי שמנסה ללכת רואה את המחשבה של אותו יום ("No. Not now."). מי שמדלג על הסרט מדלג גם על הימים, ומתחיל עם אותה תקווה (30).
3. **שלב הלימוד (הבור, יום 5).** כל צעד מציג מחשבה של הגיבור ואת המקשים בתיבה למטה. חץ זוהר מרחף מעל היעד, וסמן על המסך מראה את הכיוון ואת המרחק אליו גם כשהוא מאחורי קיר:

| צעד | מה השחקן לומד | מתי הצעד נגמר |
|---|---|---|
| 1 | להסתכל סביב עם העכבר | כשהסתובב 120 מעלות |
| 2 | ללכת עם WASD, אל היומן שליד הקיר | כשהגיע ליומן |
| 3 | לפתוח את דלת התא עם E | כשהדלת נפתחה |
| 4 | להביא את בקבוק המים בלי להיכנס לאור הפנס של השומר | כשהרים את הבקבוק |
| 5 | לחזור עם המים למזרן | כשהגיע למזרן. השלב נגמר, ו-Enter מתחיל אותו מחדש |

### העולם

המנהרה בנויה מבטון יצוק: במסדרונות יש תקרה מקושתת, ובחדרים ובצמתים תקרה שטוחה. לאורך המסדרונות עוברים צינור וכבל, ונורות חלשות תלויות על חוט ומהבהבות. בתא יש מזרן, דלי, יומן וקיר הספירה עם הקווים של מי שהיה כאן קודם. המים עומדים על ארגזי סיוע בגומחה בצד הרחוק.

השומר מסייר במסדרון שמקיף את התא. שומעים את הצעדים שלו בתלת-ממד (מאיזה כיוון ובאיזה מרחק), ורואים את אלומת הפנס שלו באוויר ואת האור שלה על הקירות. **אור הוא להיראות:** מי שעומד באלומה נחשף. החשיפה מתמלאת מהר יותר ככל שהשומר קרוב, ומתרוקנת כשיוצאים מהאור. בזמן הזה שולי המסך מתכהים והדופק מתגבר, כך שיש רגע לברוח. חשיפה מלאה היא היתפסות: יורדות 5 נקודות תקווה, הבקבוק חוזר למקומו, והגיבור חוזר לתא. שתי הגומחות הקטנות שבצדי המסדרון הן מקום להסתתר בו עד שהשומר עובר.

בשלב הזה התקווה לא יורדת מתחת ל-25, כך שאי אפשר להפסיד בשלב הלימוד. **תקווה היא כוח:** ככל שיש יותר תקווה, האור החלש סביב הגיבור מגיע רחוק יותר.

## איך משחקים

* **עכבר:** מבט. הלחיצה הראשונה תופסת את העכבר, ו-Esc משחרר אותו.
* **WASD או חצים:** הליכה.
* **E:** פתיחת הדלת.
* **Esc או P:** חלון עצירה, עם הגדרות מהירות (עוצמת קול, מהירות עכבר, בהירות), Restart ו-Main menu.
* **Enter או רווח:** דילוג על הפתיחה. Enter גם מתחיל מחדש אחרי סוף השלב.

## המחלקות

### הפתיחה

| מחלקה | מה היא עושה |
|---|---|
| [MainMenu](Assets/Scripts/UI/MainMenu.cs), [ImageFlicker](Assets/Scripts/UI/ImageFlicker.cs) | התפריט הראשי: שני דפים, דעיכה ביציאה, והרמת GameStarted. ImageFlicker הוא האור שמהבהב מאחורי הכותרת |
| [PauseMenu](Assets/Scripts/UI/PauseMenu.cs) | החלון שנפתח ב-Esc: עוצר את הזמן ואת הצליל, ומציע הגדרות מהירות, Restart (ישר לשלב, בלי התפריט והסרט) ו-Main menu. בדפדפן ה-Esc הראשון רק משחרר את העכבר, ולכן החלון נפתח גם כשהעכבר משתחרר |
| [GameSettings](Assets/Scripts/Game/GameSettings.cs), [SessionStart](Assets/Scripts/Game/SessionStart.cs) | ההגדרות של השחקן: נשמרות ב-PlayerPrefs ומופעלות על הצליל, על העכבר ועל חשיפת התמונה. SessionStart הוא הפתק "להתחיל ישר בשלב" ששורד טעינה מחדש של הסצנה |
| [OpeningTimeline](Assets/Scripts/Opening/OpeningTimeline.cs), [OpeningBeat](Assets/Scripts/Opening/OpeningBeat.cs) | הסרט כנתונים: רשימת חלקים, ולכל חלק זמן התחלה, כיתוב, המראה הרצוי, מהירות המעבר וצליל. משנים אותם ב-Inspector, בנכס [OpeningTimeline](Assets/Data/OpeningTimeline.asset) |
| [OpeningLook](Assets/Scripts/Opening/OpeningLook.cs) | המראה של התמונה ברגע אחד: צבעי השמיים, ועוצמה מ-0 עד 1 לכל שכבה (ריקוד, אלומות, צמיד, בהלה, רקטות, עשן, נפילה, ידיים, שוליים, רעידה) |
| [OpeningFilm](Assets/Scripts/Opening/OpeningFilm.cs) | מחכה ל-GameStarted מהתפריט, מנגן את ציר הזמן, מקרב את המראה שעל המסך למראה של החלק הנוכחי, מטפל בדילוג ובקפיאה, ובסוף מרים את OpeningFinished |
| [OpeningSky](Assets/Scripts/UI/OpeningSky.cs), [OpeningBeams](Assets/Scripts/UI/OpeningBeams.cs), [OpeningCrowd](Assets/Scripts/UI/OpeningCrowd.cs), [OpeningRockets](Assets/Scripts/UI/OpeningRockets.cs), [OpeningSmoke](Assets/Scripts/UI/OpeningSmoke.cs), [OpeningBracelet](Assets/Scripts/UI/OpeningBracelet.cs), [OpeningHands](Assets/Scripts/UI/OpeningHands.cs) | שכבה אחת של התמונה כל אחת. כל שכבה קוראת את הערך שלה מ-OpeningFilm.Look ומציירת אותו |
| [OpeningCamera](Assets/Scripts/UI/OpeningCamera.cs) | ה"מצלמה" של הסרט: רעידה, התקרבות לצמיד, והנפילה |
| [OpeningScreen](Assets/Scripts/UI/OpeningScreen.cs) | הכיתוב, השוליים הכהים ורמז הדילוג |
| [OpeningAudio](Assets/Scripts/Audio/OpeningAudio.cs) | המוזיקה של המסיבה והצליל של כל חלק |
| [EyesOpening](Assets/Scripts/UI/EyesOpening.cs) | העיניים שנפתחות. בסוף מורם EyesOpen, והימים הקפואים מתחילים. גם המסך השחור של היתפסות ושל סוף השלב |

### שלב הלימוד

| מחלקה | מה היא עושה |
|---|---|
| [FrozenDays](Assets/Scripts/FrozenDays/FrozenDays.cs), [FrozenDay](Assets/Scripts/FrozenDays/FrozenDay.cs), [FrozenDaysPlan](Assets/Scripts/FrozenDays/FrozenDaysPlan.cs) | הימים הקפואים: רשימת הימים היא נכס ([FrozenDays.asset](Assets/Data/FrozenDays.asset)), והרכיב עובר עליהם לפי הסדר, משנה את התקווה, ובסוף מקים את הגיבור ומרים את HeroAwake |
| [FrozenDaysView](Assets/Scripts/UI/FrozenDaysView.cs), [TunnelVision](Assets/Scripts/UI/TunnelVision.cs) | התצוגה של הימים (כותרת היום על שחור, מחשבות, הסיבה ליד מד התקווה, הפעולה של היום), ושדה הראייה שנפתח עם התקווה |
| [TutorialDirector](Assets/Scripts/Tutorial/TutorialDirector.cs) | מריץ את צעדי ההדרכה אחד אחרי השני. אם צעד שהושלם בוטל (הגיבור נתפס עם המים והם חזרו לארגזים), הוא חוזר אליו, והחץ מצביע שוב על המים |
| [TutorialStep](Assets/Scripts/Tutorial/TutorialStep.cs) | צעד אחד: מחשבה, מקשים, יעד לחץ, ו"מתי נגמר" |
| [LookAroundStep](Assets/Scripts/Tutorial/LookAroundStep.cs), [ReachStep](Assets/Scripts/Tutorial/ReachStep.cs), [EventStep](Assets/Scripts/Tutorial/EventStep.cs) | שלושת סוגי הצעדים: הסתובב מספיק, הגיע למקום, או שאירוע הורם |
| [GuideArrow](Assets/Scripts/Tutorial/GuideArrow.cs) | החץ התלת-ממדי שמרחף מעל היעד של הצעד |
| [ScreenEdge](Assets/Scripts/UI/ScreenEdge.cs) | החשבון של הסמן: איפה הוא על המסך, ולאן החץ שלו פונה כשהיעד בצד או מאחור |
| [TargetIndicator](Assets/Scripts/UI/TargetIndicator.cs) | הסמן על המסך: על היעד כשהוא בשדה הראייה, ובשולי המסך עם חץ לכיוון שלו כשהוא בצד או מאחור. מציג גם מרחק |
| [TutorialHint](Assets/Scripts/UI/TutorialHint.cs) | תיבת המקשים והמחשבה של הצעד |

### הגיבור

| מחלקה | מה היא עושה |
|---|---|
| [FirstPersonMovement](Assets/Scripts/Player/FirstPersonMovement.cs) | הליכה בתלת-ממד עם CharacterController, האצה רכה וכוח משיכה |
| [MouseLook](Assets/Scripts/Player/MouseLook.cs) | מבט עם העכבר: הגוף מסתובב לצדדים, והראש נוטה למעלה ולמטה |
| [HeadBob](Assets/Scripts/Player/HeadBob.cs), [HeroSteps](Assets/Scripts/Audio/HeroSteps.cs) | הראש עולה ויורד בהליכה, וצליל צעד נשמע בדיוק כשהרגל נוחתת |
| [TurnMeter](Assets/Scripts/Player/TurnMeter.cs) | סופר כמה מעלות הגיבור הסתובב (לצעד הראשון) |
| [Hope](Assets/Scripts/Player/Hope.cs), [HopeLight](Assets/Scripts/Player/HopeLight.cs) | התקווה (עם רצפה), והאור סביב הגיבור שגדל איתה |
| [BottleCarrier](Assets/Scripts/Player/BottleCarrier.cs), [HeldBottle](Assets/Scripts/Player/HeldBottle.cs) | האם הגיבור נושא את הבקבוק, והבקבוק שנראה ביד |
| [PlayerFreeze](Assets/Scripts/Player/PlayerFreeze.cs), [PlayerRespawn](Assets/Scripts/Player/PlayerRespawn.cs) | אין שליטה בזמן הסרט ואחרי סוף השלב, והחזרה לתא אחרי היתפסות |

### השומר והסכנה

| מחלקה | מה היא עושה |
|---|---|
| [GuardWalk](Assets/Scripts/Guard/GuardWalk.cs) | השומר הולך בין נקודות המסלול. הוא מתחיל ללכת רק כשסרט הפתיחה נגמר, כדי שהצעדים שלו לא יישמעו בזמן הסרט |
| [GuardBody](Assets/Scripts/Guard/GuardBody.cs) | הרגליים והיד מתנדנדות לפי המרחק שהוא באמת עבר, כך שהרגליים לא מחליקות |
| [GuardVision](Assets/Scripts/Guard/GuardVision.cs) | רואה רק את מה שבתוך אור הפנס (מרחק, זווית, ו-Linecast שבודק שאין קיר באמצע), וממלא את החשיפה |
| [GuardSight](Assets/Scripts/Guard/GuardSight.cs) | החשבון של העיניים, בלי אובייקטים של יוניטי כדי שאפשר לבדוק אותו: האם מקום בתוך החרוט של הפנס, ואיך החשיפה מתמלאת ומתרוקנת |
| [DangerMeter](Assets/Scripts/Game/DangerMeter.cs) | הסכנה כרגע, מ-0 עד 1: החשיפה הגבוהה ביותר מכל השומרים |
| [DangerVignette](Assets/Scripts/UI/DangerVignette.cs), [Heartbeat](Assets/Scripts/Audio/Heartbeat.cs) | שולי המסך מתכהים והדופק מתגבר לפי הסכנה |

### העולם, החוקים והשאר

| מחלקה | מה היא עושה |
|---|---|
| [LevelLayout](Assets/Scripts/Level/LevelLayout.cs) | המפה של רמה כטקסט, תו לכל משבצת |
| [Door](Assets/Scripts/Level/Door.cs) | דלת התא, שנפתחת על ציר |
| [WaterBottle](Assets/Scripts/Items/WaterBottle.cs), [MattressGoal](Assets/Scripts/Items/MattressGoal.cs) | הבקבוק והמזרן |
| [LightFlicker](Assets/Scripts/Effects/LightFlicker.cs), [Billboard](Assets/Scripts/Effects/Billboard.cs) | נורה שמהבהבת, והילה שפונה תמיד למצלמה |
| [Waves](Assets/Scripts/Effects/Waves.cs) | החשבון המשותף לכל מה שזז בדפוס חוזר: קצב המוזיקה, גלי סינוס, רעש חלק, ומעבר על רשימה שחוזרת על עצמה. מספרים שחוזרים בהרבה מקומות (שניות בדקה, סיבוב שלם) מקבלים כאן שם אחד |
| [TutorialRound](Assets/Scripts/Game/TutorialRound.cs), [RestartKey](Assets/Scripts/Game/RestartKey.cs) | החוקים של השלב (מחיר ההיתפסות, הניצחון), והתחלה מחדש |
| [GameEvent](Assets/Scripts/Events/GameEvent.cs) | אירוע כנכס: השולח והמאזינים לא מכירים זה את זה |
| [ThoughtLine](Assets/Scripts/UI/ThoughtLine.cs), [ThoughtOnEvent](Assets/Scripts/UI/ThoughtOnEvent.cs), [HopeBar](Assets/Scripts/UI/HopeBar.cs), [SoundOnEvent](Assets/Scripts/Audio/SoundOnEvent.cs), [LoopOnEvent](Assets/Scripts/Audio/LoopOnEvent.cs), [WalkingSteps](Assets/Scripts/Audio/WalkingSteps.cs) | המחשבות, מד התקווה והצלילים |

### כלי העורך: הכול נבנה מקוד

אין במאגר אף מודל או ציור שנעשה בתוכנה חיצונית. הסצנה, הרשתות (meshes), הטקסטורות והציורים של הסרט נבנים מקוד, ולכן כל שינוי הוא שינוי בקוד שרואים ב-git.

| מחלקה | מה היא בונה |
|---|---|
| [SceneBuilder](Assets/Scripts/Editor/SceneBuilder.cs) | את כל הסצנה: מבקש את החלקים משאר הבונים ומחבר אותם |
| [TunnelBuilder](Assets/Scripts/Editor/TunnelBuilder.cs), [MeshParts](Assets/Scripts/Editor/MeshParts.cs) | את הקירות, הרצפה והתקרה מהמפה. משבצת עם קירות משני הצדדים היא מסדרון ומקבלת תקרה מקושתת |
| [TextureFactory](Assets/Scripts/Editor/TextureFactory.cs) | את הטקסטורות (בטון, אדמה, מתכת, עץ, בד) ואת מפות הנורמלים שלהן, מרעש שחוזר על עצמו בלי תפר |
| [PropBuilder](Assets/Scripts/Editor/PropBuilder.cs) | את החפצים: נורות, מזרן, דלי, יומן, קיר הספירה, דלת, ארגזים, שלולית, צינורות וכבלים |
| [GuardBuilder](Assets/Scripts/Editor/GuardBuilder.cs) | את השומר ואת אלומת הפנס שלו |
| [PostFxBuilder](Assets/Scripts/Editor/PostFxBuilder.cs) | את מראה התמונה: זוהר (bloom), שוליים כהים, גרעיניות וצבעים דהויים וחמים |
| [PauseMenuBuilder](Assets/Scripts/Editor/PauseMenuBuilder.cs) | את חלון העצירה ואת שלושת המחוונים שלו |
| [MenuBuilder](Assets/Scripts/Editor/MenuBuilder.cs) | את התפריט הראשי ואת ה-EventSystem שמעביר לו עכבר ומקלדת |
| [OpeningBuilder](Assets/Scripts/Editor/OpeningBuilder.cs), [OpeningArtFactory](Assets/Scripts/Editor/OpeningArtFactory.cs) | את שכבות הסרט, ואת הציורים שלו (הרוקדים, היד, הצמיד, האלומות, שובלי הרקטות) |
| [HudBuilder](Assets/Scripts/Editor/HudBuilder.cs), [GameAssets](Assets/Scripts/Editor/GameAssets.cs), [SetupTools](Assets/Scripts/Editor/SetupTools.cs), [ProjectBuilder](Assets/Scripts/Editor/ProjectBuilder.cs) | את הממשק, את הנכסים והחומרים, ואת הגרסה לדפדפן |

כל המספרים (מהירויות, זמנים, טווחים, טקסטים) הם שדות ב-Inspector או נכסים ב-`Assets/Data`, ולא קבועים בקוד המשחק.

### סדר האירועים

<div dir="ltr">

```mermaid
flowchart LR
    MainMenu ==> GameStarted([GameStarted]) ==> OpeningFilm
    OpeningFilm ==> OpeningFinished([OpeningFinished])
    OpeningFinished ==> EyesOpening
    OpeningFinished ==> OpeningScreen
    EyesOpening ==> EyesOpen([EyesOpen]) ==> FrozenDays
    FrozenDays -. DayStarted, Thought, HopeChangedBecause, ActionOffered .-> FrozenDaysView
    FrozenDays ==> HeroAwake([HeroAwake])
    HeroAwake ==> PlayerFreeze
    HeroAwake ==> TutorialDirector
    HeroAwake ==> GuardVision
    TutorialDirector -. StepStarted .-> TutorialHint
    TutorialDirector -. StepStarted .-> GuideArrow
    TutorialDirector -. StepStarted .-> TargetIndicator
    Door ==> DoorOpened([DoorOpened]) ==> EventStep
    GuardVision -- Exposure --> DangerMeter
    DangerMeter -- Danger --> DangerVignette
    DangerMeter -- Danger --> Heartbeat
    GuardVision ==> PlayerCaught([PlayerCaught])
    PlayerCaught ==> TutorialRound
    PlayerCaught ==> PlayerRespawn
    PlayerCaught ==> BottleCarrier
    PlayerCaught ==> EyesOpening
    BottleCarrier ==> BottlePicked([BottlePicked]) ==> EventStep
    BottleCarrier ==> BottleDelivered([BottleDelivered]) ==> TutorialRound
    TutorialRound ==> LevelWon([LevelWon])
    LevelWon ==> PlayerFreeze
    LevelWon ==> EyesOpening
    LevelWon ==> RestartKey
```

</div>

### המפה של שלב הלימוד

המפה היא טקסט בנכס [TutorialLayout](Assets/Data/TutorialLayout.asset). `#` קיר, `.` רצפה, `@` הגיבור, `S` המזרן, `N` היומן, `K` הדלי, `D` הדלת, `W` המים, `L` נורה, `P` שלולית, והספרות הן נקודות המסלול של השומר לפי הסדר. שתי המשבצות הבודדות מצפון ומדרום לטבעת הן גומחות המסתור.

<div dir="ltr">

```
#######################
###########.###########
#S.L.#1.........2######
#....#.#########.######
#N.@.D.#########L.W####
#K...#.#########.######
#....#4.P..L....3######
###########.###########
#######################
```

</div>

## בדיקות יחידה

ב-[Assets/Tests/EditMode](Assets/Tests/EditMode), מ-Window > General > Test Runner:

| קובץ | מה נבדק |
|---|---|
| [OpeningTimelineTests](Assets/Tests/EditMode/OpeningTimelineTests.cs) | איזה חלק של הסרט מתנגן בכל שנייה |
| [TurnMeterTests](Assets/Tests/EditMode/TurnMeterTests.cs) | הסיבוב מצטבר לשני הכיוונים, ומעבר דרך 360 נספר נכון |
| [LevelLayoutTests](Assets/Tests/EditMode/LevelLayoutTests.cs) | קריאת המפה: קירות, מיקום בעולם, חיפוש תווים, מסלול השומר |
| [FrozenDaysPlanTests](Assets/Tests/EditMode/FrozenDaysPlanTests.cs) | סך השינוי בתקווה בימים הקפואים, כדי שמי שמדלג יגיע לאותה תקווה (30) |
| [OpeningLookTests](Assets/Tests/EditMode/OpeningLookTests.cs) | המראה של הסרט מתקרב ליעד בלי לעבור אותו, לשני הכיוונים |
| [GuardSightTests](Assets/Tests/EditMode/GuardSightTests.cs) | מה בתוך החרוט של הפנס (קרוב, רחוק מדי, בצד, מאחור), והחשיפה: מתמלאת מהר יותר מקרוב, מתרוקנת, ונשארת בין 0 ל-1 |
| [ScreenEdgeTests](Assets/Tests/EditMode/ScreenEdgeTests.cs) | הסמן: נשאר על היעד כשהוא בשדה הראייה, נדחף לשוליים כשהוא בצד או מאחור, והחץ פונה לכיוון הנכון |
| [WavesTests](Assets/Tests/EditMode/WavesTests.cs) | קצב המוזיקה, גלי הסינוס, הפיזור על רשימה, הרעש, והמעבר על רשימה שחוזרת (כולל רשימה ריקה) |

## מה עוד לא בנוי

| במסמך העיצוב | בגרסה הזאת |
|---|---|
| אזהרת תוכן לפני הפתיחה, שצריך לאשר | שורת אזהרה בתחתית התפריט הראשי, בלי אישור |
| בפתיחה: יריות, צעקות, אזעקה ומנוע של רכב | אין הקלטות כאלה. שומעים מוזיקה, דופק ונשימה |
| בימים הקפואים: המגש, הצחוק, החבל והצמיד נראים ונשמעים | הימים בנויים, אבל האירועים מסופרים במחשבות של הגיבור בלבד. אין עדיין מגש, חבל או צליל צחוק |
| להשתחרר מהחבל, דפי היומן, מקש ההאזנה, מצלמת אבטחה | אין עדיין. היומן הוא שורה אחת |
| שומרים שמדברים מאחורי הדלת | השומר שותק |
| תפריט לבחירת רמה ושלוש רמות נוספות (א2) | יש תפריט ראשי, בלי בחירת רמה. הרמות עוד לא נבנו |

השומר והחפצים בנויים מצורות פשוטות (גלילים, כדורים, קוביות). השומר מוחזק כהה בכוונה, כדי שייראה כצללית מול האור של הפנס שלו.

## איך מריצים

1. אחרי `git clone` מריצים `git lfs pull`, כי התמונות והצלילים שמורים ב-Git LFS.
2. ב-Unity Hub פותחים את התיקייה של המאגר, בגרסה 6000.3.25f1.
3. פותחים את הסצנה `Assets/Scenes/Tutorial` ולוחצים Play.

הסצנה נבנית מקוד. אחרי שינוי במפה או בכלי העורך מריצים `Tools > Tunnel > Build Tutorial Scene`. את הטקסטורות ואת ציורי הסרט צובעים מחדש ב-`Tools > Tunnel > Paint Textures` וב-`Tools > Tunnel > Paint Opening Pictures`.

**בדפדפן:** לכל הפלטפורמות יש נכס רינדור אחד (`Assets/Settings/Mobile_RPAsset`), עם צללים לאורות נקודתיים. בלי זה כל המשטחים המוארים יוצאים שחורים ב-WebGL, אז לא לכבות שם את Additional Lights > Cast Shadows. בנייה לדפדפן: `Tools > Tunnel > Build WebGL` (יוצאת לתיקייה `../ex6-webgl-build`, מחוץ למאגר).

</div>
