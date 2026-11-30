<div dir="rtl" lang="he">

# Light in the Tunnel — מטלה 6: תהליך הפתיחה ובניית עולם

מאגר של מטלה 6 (חלק א) בקורס פיתוח משחקי מחשב (5787) באוניברסיטת אריאל. כאן המשחק האמיתי, "אור במנהרה", **בתלת-ממד ובגוף ראשון**.

מסמך העיצוב ([הרכיבים הרשמיים, מטלה 4](docs/formal-elements.md)) הגדיר את המשחק בתלת-ממד. הגרסאות הדו-ממדיות במטלות 3 ו-4 היו אב-טיפוס, כדי לבדוק את הרעיון מהר. לכן כאן, בחלק א, המשחק האמיתי בתלת-ממד, וחלק ב (הרמה "בממד האחר") בדו-ממד, עם Tilemap.

* **לשחק:** https://game-dev-ariel.itch.io/ex6-light-in-the-tunnel
* חלק ב בדפדפן: https://game-dev-ariel.itch.io/ex6-tilemap
* חלק ב של המטלה (רמה אחת בדו-ממד עם Tilemap) נמצא במאגר נפרד: [Game-development-Ariel/tilemap](https://github.com/Game-development-Ariel/tilemap)
* מסמך העיצוב של המשחק, מהמטלה הקודמת: [dramatic-elements.md](https://github.com/Game-development-Ariel/ex5/blob/main/dramatic-elements.md)
* הרכיבים הרשמיים (מטלה 4), עם חוויית השחקן והגבולות: [docs/formal-elements.md](docs/formal-elements.md)
* דוח השימוש בבינה מלאכותית: [AI_REPORT.md](AI_REPORT.md)

## מצב העבודה

| סעיף | מצב |
|---|---|
| **א1, תהליך הפתיחה** | עובד מתחילתו ועד סופו: סרט הפתיחה, ההתעוררות ושלב הלימוד. נבדק גם בעורך וגם בדפדפן |
| **א2, שלוש רמות נוספות ותפריט** | שלוש מפות (קלה, בינונית, קשה) לפי השלבים 2 עד 4 בחזון, עם שומרים שמסיירים, מצלמות אבטחה שמסתובבות, תפאורה לכל אזור ופיזיקה. בתפריט הראשי יש כפתור לכל רמה. פירוט בפרק [שלוש הרמות והתפריט](#שלוש-הרמות-והתפריט-א2) |

## תהליך הפתיחה: מה רואים

**למה סרט, ולא שליטה מהשנייה הראשונה.** חוויית השחקן שתכננו היא המעבר מהשמחה של המסיבה לאימה של השבי, ובסוף חוסר אונים: השחקן "רק צופה", כמו הגיבור, שאין לו שליטה על מה שקורה לו. לכן החלטנו שהפתיחה היא סרט. מי שרוצה לשחק מיד יכול לדלג עליו ב-Enter כבר מהשנייה הראשונה, וההנחיה לזה כתובה על המסך כל הסרט. אחרי הסרט, הימים הקפואים מלמדים מה מעלה ומוריד תקווה. בשלב הלימוד חץ זז ותיבת מקשים מראים בכל רגע מה עושים.

0. **התפריט הראשי.** שם המשחק על מסך שחור, עם אור חלש שמהבהב כמו נורה רחוקה. "Begin" מתחיל את הסרט ושלב הלימוד. מתחתיו יש כפתור לכל אחת משלוש הרמות, ו-"How to play" פותח דף עם המקשים. הכפתורים עובדים בעכבר, וגם בחצים וב-Enter.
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
| [RocketAlarm](Assets/Scripts/Audio/RocketAlarm.cs) | האזעקה ו"צבע אדום" בזמן ההתקפה: נשמעים לפי כמות הרקטות, הסירנה חלשה ברקע והקול בולט מעליה |
| [EyesOpening](Assets/Scripts/UI/EyesOpening.cs) | העיניים שנפתחות. בסוף מורם EyesOpen, והימים הקפואים מתחילים. גם המסך השחור של היתפסות ושל סוף השלב. אחרי היתפסות העיניים נשארות סגורות כל זמן שנשמעות המכות, ואז מורם HeroRecovered |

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
| [PlayerFreeze](Assets/Scripts/Player/PlayerFreeze.cs), [PlayerRespawn](Assets/Scripts/Player/PlayerRespawn.cs) | אין שליטה בזמן הסרט, בזמן שהעיניים סגורות אחרי היתפסות ואחרי סוף השלב, והחזרה לתא אחרי היתפסות |
| [SlowZone](Assets/Scripts/Level/SlowZone.cs) | ההריסות במסדרון שקרס: בתוכן הגיבור הולך בחצי מהירות |

### השומר והסכנה

| מחלקה | מה היא עושה |
|---|---|
| [GuardWalk](Assets/Scripts/Guard/GuardWalk.cs) | השומר הולך בין נקודות המסלול, ועומד בכל נקודה כמה שניות שהמסלול קובע. הוא מתחיל ללכת רק כשסרט הפתיחה נגמר, כדי שהצעדים שלו לא יישמעו בזמן הסרט |
| [CameraSweep](Assets/Scripts/Guard/CameraSweep.cs) | מצלמת אבטחה מסתובבת מצד לצד בגל סינוס ([החשבון](Assets/Scripts/Guard/CameraSweep.cs#L44)). כל מצלמה מתחילה בנקודה אחרת בסיבוב, בצעדים של יחס הזהב ([ההפרש](Assets/Scripts/Guard/CameraSweep.cs#L54)), כדי שהמצלמות לא יסתובבו יחד. העיניים שלה הן GuardVision רגיל, כי גם אצלה **אור הוא להיראות** |
| [GuardBody](Assets/Scripts/Guard/GuardBody.cs) | הרגליים והיד מתנדנדות לפי המרחק שהוא באמת עבר, כך שהרגליים לא מחליקות |
| [GuardVision](Assets/Scripts/Guard/GuardVision.cs) | רואה רק את מה שבתוך אור הפנס (מרחק, זווית, ו-Linecast שבודק שאין קיר באמצע), וממלא את החשיפה. מחפש את כל הגוף: ראש, חזה וברכיים, ומספיק שאחד מהם באור ([הבדיקה](Assets/Scripts/Guard/GuardVision.cs#L90)). רואה רק עד 70% מטווח האור, כי הקצה של האור חלש מכדי לראות בו מישהו |
| [GuardSight](Assets/Scripts/Guard/GuardSight.cs) | החשבון של העיניים, בלי אובייקטים של יוניטי כדי שאפשר לבדוק אותו: האם מקום בתוך החרוט של הפנס, ואיך החשיפה מתמלאת ומתרוקנת |
| [DangerMeter](Assets/Scripts/Game/DangerMeter.cs) | הסכנה כרגע, מ-0 עד 1: החשיפה הגבוהה ביותר מכל השומרים והמצלמות |
| [DangerVignette](Assets/Scripts/UI/DangerVignette.cs), [Heartbeat](Assets/Scripts/Audio/Heartbeat.cs) | שולי המסך מתכהים והדופק מתגבר לפי הסכנה |

### העולם, החוקים והשאר

| מחלקה | מה היא עושה |
|---|---|
| [LevelLayout](Assets/Scripts/Level/LevelLayout.cs) | המפה של רמה כטקסט, תו לכל משבצת, עם [המקרא המשותף](Assets/Scripts/Level/LevelLayout.cs#L60) ורשימת השומרים. יודעת לבדוק את עצמה: [תווים לא מוכרים](Assets/Scripts/Level/LevelLayout.cs#L243), [התא](Assets/Scripts/Level/LevelLayout.cs#L277) (מילוי מהמזרן עד הדלת), [מרחק בצעדים](Assets/Scripts/Level/LevelLayout.cs#L307) (חיפוש לרוחב) ו[הליכה בקו ישר](Assets/Scripts/Level/LevelLayout.cs#L332) |
| [GuardRoute](Assets/Scripts/Level/GuardRoute.cs) | המסלול של שומר אחד: עצירות (משבצת ושניות) ומהירות. [בודק](Assets/Scripts/Level/GuardRoute.cs#L34) שכל קטע הוא קו ישר על רצפה, כדי ששומר לא יעבור דרך סלע |
| [LevelSettings](Assets/Scripts/Level/LevelSettings.cs) | רמה אחת: המפה, השם בתפריט, הכיתוב בתחילת הרמה, והמצלמות (רוחב החרוט, זווית הסיבוב וקצב) |
| [LevelDressing](Assets/Scripts/Level/LevelDressing.cs) | התפאורה של כל הרמות: צבע הרצפה והחפצים של כל אזור, [שכבות האדמה](Assets/Scripts/Level/LevelDressing.cs#L106) במנהרה שהוא חופר, והאור הרך שמסמן מקום שקט |
| [LevelZones](Assets/Scripts/Level/LevelZones.cs) | מחלקת את המפה לאזורים (תא, מסדרון, חדר השומרים, מחסן, חדר החשמל, המנהרה), ו[בוחרת](Assets/Scripts/Level/LevelZones.cs#L104) איפה כל חפץ עומד. חפץ על הרצפה לא עומד במעבר צר, בפתח או בדרך של שומר, ו[הפיזור](Assets/Scripts/Level/LevelZones.cs#L161) קבוע, בלי אקראיות |
| [LevelStart](Assets/Scripts/Game/LevelStart.cs) | מתחיל רמה בלי סרט: מעלה את האירוע של סוף הסרט, וכשהעיניים נפתחות נותן שליטה |
| [LoadSceneButton](Assets/Scripts/UI/LoadSceneButton.cs) | כפתור בתפריט שפותח סצנה של רמה |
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
| [SceneBuilder](Assets/Scripts/Editor/SceneBuilder.cs) | את כל הסצנה של שלב הלימוד: מבקש את החלקים משאר הבונים ומחבר אותם |
| [LevelSceneBuilder](Assets/Scripts/Editor/LevelSceneBuilder.cs) | את הסצנה של כל רמה מהנכס שלה ([הבנייה](Assets/Scripts/Editor/LevelSceneBuilder.cs#L73)). לפני הבנייה [בודק את המפה](Assets/Scripts/Editor/LevelSceneBuilder.cs#L41) וכותב כל בעיה |
| [LevelDefaults](Assets/Scripts/Editor/LevelDefaults.cs) | את הערכים הראשונים של נכסי הרמות: [המפות מהחזון](Assets/Scripts/Editor/LevelDefaults.cs#L59), [המסלולים](Assets/Scripts/Editor/LevelDefaults.cs#L141) מהטקסט שמתחת לכל מפה, ו[התפאורה](Assets/Scripts/Editor/LevelDefaults.cs#L210) מנושא 8. רץ רק כשנכס חסר |
| [LevelPropBuilder](Assets/Scripts/Editor/LevelPropBuilder.cs) | את החפצים של הרמות: [מסתורים](Assets/Scripts/Editor/LevelPropBuilder.cs#L330), [שקי חול](Assets/Scripts/Editor/LevelPropBuilder.cs#L366), [הריסות](Assets/Scripts/Editor/LevelPropBuilder.cs#L458), [אדמה שעוד לא נחפרה](Assets/Scripts/Editor/LevelPropBuilder.cs#L482), ו[התפאורה של כל אזור](Assets/Scripts/Editor/LevelPropBuilder.cs#L197) |
| [CameraBuilder](Assets/Scripts/Editor/CameraBuilder.cs), [HeroBuilder](Assets/Scripts/Editor/HeroBuilder.cs) | את מצלמת האבטחה (גוף, עדשה, חרוט אור וזמזום), ואת הגיבור שמשותף לכל הסצנות |
| [TunnelBuilder](Assets/Scripts/Editor/TunnelBuilder.cs), [MeshParts](Assets/Scripts/Editor/MeshParts.cs) | את הקירות, הרצפה והתקרה מהמפה. משבצת עם קירות משני הצדדים היא מסדרון ומקבלת תקרה מקושתת |
| [TextureFactory](Assets/Scripts/Editor/TextureFactory.cs) | את הטקסטורות (בטון, אדמה, מתכת, עץ, בד, שק, דגל פלסטין, דגל חמאס, מפה) ואת מפות הנורמלים שלהן, מרעש שחוזר על עצמו בלי תפר |
| [PropBuilder](Assets/Scripts/Editor/PropBuilder.cs) | את החפצים: נורות, מזרן, דלי, יומן, קיר הספירה, דלת, ארגזים, שלולית, צינורות וכבלים |
| [GuardBuilder](Assets/Scripts/Editor/GuardBuilder.cs) | את השומר ואת אלומת הפנס שלו |
| [PostFxBuilder](Assets/Scripts/Editor/PostFxBuilder.cs) | את מראה התמונה: זוהר (bloom), שוליים כהים, גרעיניות וצבעים דהויים וחמים |
| [PauseMenuBuilder](Assets/Scripts/Editor/PauseMenuBuilder.cs) | את חלון העצירה ואת שלושת המחוונים שלו |
| [MenuBuilder](Assets/Scripts/Editor/MenuBuilder.cs) | את התפריט הראשי, עם [כפתור לכל רמה](Assets/Scripts/Editor/MenuBuilder.cs#L65), ואת ה-EventSystem שמעביר לו עכבר ומקלדת |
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
    PlayerCaught ==> PlayerFreeze
    EyesOpening ==> HeroRecovered([HeroRecovered]) ==> PlayerFreeze
    BottleCarrier ==> BottlePicked([BottlePicked]) ==> EventStep
    BottleCarrier ==> BottleDelivered([BottleDelivered]) ==> TutorialRound
    TutorialRound ==> LevelWon([LevelWon])
    LevelWon ==> PlayerFreeze
    LevelWon ==> EyesOpening
    LevelWon ==> RestartKey
```

</div>

### המפה של שלב הלימוד

המפה היא טקסט בנכס [TutorialLayout](Assets/Data/TutorialLayout.asset), עם אותו מקרא של כל הרמות (בפרק הבא). `#` קיר, `.` רצפה, `@` הגיבור, `S` המזרן, `N` היומן, `K` הדלי, `D` הדלת, `W` המים, `L` נורה, `P` שלולית. שתי המשבצות הבודדות מצפון ומדרום לטבעת הן גומחות המסתור. המסלול של השומר הוא רשימה בנכס, ולא ספרות על המפה: ארבע הפינות של הטבעת, (6,2), (16,2), (16,6) ו-(6,6), ועמידה של שנייה וחצי בכל אחת.

<div dir="ltr">

```
#######################
###########.###########
#S@L.#...........######
#....#.#########.######
#N...D.#########L.W####
#K...#.#########.######
#....#..P..L.....######
###########.###########
#######################
```

</div>

## שלוש הרמות והתפריט (א2)

שלוש הרמות הן השלבים 2, 3 ו-4 בחזון של המשחק (`story-and-levels.md`), ו"מפת המשחק" ב[מסמך העיצוב](https://github.com/Game-development-Ariel/ex5/blob/main/dramatic-elements.md). התפאורה לקוחה מנושא 8 שם (בניית עולם), ורוחב החרוט של המצלמות מנושא 1.2. המפות הועתקו כמו שהן מהתרשימים, והמסלולים של השומרים מהטקסט שמתחת לכל תרשים. כל רמה היא סצנה נפרדת, ובתפריט הראשי יש כפתור לכל אחת. בחלון העצירה (Esc), "Main menu" חוזר לתפריט.

| רמה | בחזון | מה יש במפה | שומרים | מצלמות |
|---|---|---|---|---|
| **קלה** | שלב 2, "יום 23" | התא, המסדרון, חדר השומרים, המחסן, ופנייה עם קיר של שקי חול וסימני ספירה של הקודמים | אחד, מסייר מחדר השומרים עד המחסן ועוצר 5 שניות בכל קצה | אחת, חרוט של 45 מעלות |
| **בינונית** | שלב 3, "יום 140" | אותה מנהרה שתי שורות נמוך יותר, ועוד חדר החשמל (עם כבל ושומר יושב) והמסדרון שקרס (הריסות שעוברים בהן בחצי מהירות, וכבל שני) | שניים: המסייר, ושומר שיושב 20 שניות בחדר החשמל ואז הולך עד הפנייה וחוזר | שתיים, 60 מעלות |
| **קשה** | שלב 4, "הלילה" | הכול, ועוד המנהרה שהוא חופר: שלושה מטרים חפורים מאחורי השקים (שהוזזו הצידה), ואחריהם אדמה בשלוש שכבות (חול, חומה ולחה, כהה), השורש והיציאה. המזרן הוא המקום השקט היחיד | שלושה: השניים מהבינונית, ושומר שיוצא מחדר השומרים כל דקה בערך ובודק את דלת התא | שתיים, 75 מעלות, מסתובבות מהר יותר |

**מה חי ברמות:** השומרים הולכים במסלולים שלהם, המצלמות מסתובבות, ושניהם תופסים עם אותו GuardVision של שלב הלימוד. מי שנתפס חוזר למזרן. דלת התא נפתחת ב-E. אין עדיין משימות, חפירה או תקווה ברמות: זה השלב הבא.

**התפאורה לפי נושא 8:** לכל אזור צבע רצפה משלו וחפצים משלו. בחדר השומרים יש אור חזק, כיסאות פלסטיק, תה, רדיו, מאוורר, נשק, מזרנים, חטיפים, דגלים ומפה. במחסן יש ארגזי סיוע, בקבוקי מים ושקי קמח, ובחדר החשמל לוחות חשמל ומנורה שבורה. במסדרונות יש נורות תלויות, דגלי פלסטין ודגלי חמאס. ארגזים, כיסאות ושקי חול חוסמים מעבר, ושאר החפצים לא. מקום שקט (המזרן וכל `Q`) מסומן באור חם ועמום. את כל זה משנים בנכס [LevelDressing](Assets/Data/Levels/LevelDressing.asset), בלי קוד.

**המקרא המשותף** (ב-[LevelLayout](Assets/Scripts/Level/LevelLayout.cs)): `#` סלע, `C` `V` מצלמה על הקיר, `T` סימני ספירה על הקיר. רצפה: `.` (תא או מסדרון), `r` חדר השומרים, `s` מחסן, `e` חדר החשמל. על הרצפה: `@` הגיבור (בלעדיו הוא מתחיל על המזרן), `S` מזרן, `N` יומן, `D` דלת התא, `d` דלת חדר החשמל, `W` מים, `F` אוכל, `L` נורה, `M` מנורה שבורה, `K` דלי, `P` שלולית, `H` מסתור, `Q` פינה שקטה, `B` שקי חול, `c` כבל, `g` כיסא של שומר, `x` הריסות. המנהרה שהוא חופר: `=` חפור, `~` אדמה, `Y` השורש, `O` היציאה. שני תווים שונים מהתרשימים בחזון, כי המקרא כבר השתמש בהם: הכבלים (שם `1` ו-`2`) הם כאן `c`, והמנורה השבורה (שם `L`) היא כאן `M`.

**מה מתכווננים מהעורך:** כל רמה היא שני נכסים ב-`Assets/Data/Levels`: המפה (`EasyLayout`, עם רשימת השומרים, העצירות והשניות) וההגדרות (`EasyLevel`, עם השם בתפריט, הכיתוב והמצלמות). אחרי שינוי מריצים `Tools > Tunnel > Build All Scenes`.

**איך המפות עומדות בתכנון הקודם.** [חוויית השחקן](docs/formal-elements.md#מהות-המשחק) שתכננו היא "כמעט הכול שחור, ורק אלומה של פנס או סדק של אור חושפים לרגע חלק מהחדר", ובלי נשק. כך גם ברמות: המנהרה חשוכה, האור הוא של השומרים ושל המצלמות, ומי שבתוכו נתפס. סעיף [הגבולות](docs/formal-elements.md#7-גבולות) מהרכיבים הרשמיים, מול מה שבנוי:

| בסעיף "גבולות" | ברמות |
|---|---|
| העולם סגור: מערכת מנהרות עם יציאה אחת | המנהרה סגורה מכל הצדדים. ברמה הקשה יש יציאה אחת (`O`), מאחורי השורש |
| הגבולות נראים כקירות בטון וחול, ומנהרות שנגמרות בקריסה או בדלת נעולה | קירות בטון, המנהרה שהוא חופר עם קירות אדמה, המסדרון שקרס ברמה הבינונית, ודלת התא |
| משמעות: כל אזור שונה, ולכל אחד יש תפקיד | תא, מחסן (אוכל ומים), חדר השומרים, חדר החשמל (הכבלים) והמנהרה. לכל אזור צבע רצפה וחפצים משלו |
| התמצאות: סימני זיהוי במנהרות | צינורות וכבלים לאורך המסדרונות, דגלים, קיר שקי החול וסימני הספירה בפנייה |
| עניין: מסתורים | גומחות וערימות ארגזים (`H`), ופינות שקטות שמסומנות באור עמום |
| ניידות: קיצורי דרך שנפתחים בהמשך | כל רמה פותחת חלק חדש מאותה מנהרה: חדר החשמל והמסדרון שקרס ביום 140, והמנהרה החפורה בלילה |
| הכוונה: רוח וסדקי אור מכיוון היציאה. מנהרות בכמה מפלסים עם פירים | **עוד לא.** ליד היציאה יש רק אור קר וחלש, והמפות במפלס אחד |

**הבדלים מהחזון, בכוונה או לבינתיים:**
* הסיבוב של השומר המסייר לוקח כ-50 שניות ולא 30, כי בתלת-ממד הוא הולך במהירות של אדם. המהירות היא שדה במסלול.
* בחזון שומר 2 הולך "מחדר החשמל עד הפנייה". כאן הוא יוצא דרך הדלת של החדר, ולכן היא פתוחה תמיד.
* במסתור שבתוך המסדרון יש ערימת ארגזים לעמוד מאחוריה. מסתור בקצה סגור הוא גומחה, והסלע עצמו מסתיר.
* כתובות בערבית עוד אין, כי לפי מסמך העיצוב כל כיתוב בערבית נבדק קודם עם דובר ערבית. בדגל חמאס הכתב מצויר כקווים לבנים.
* רוחב המצלמות (45, 60, 75 מעלות) לקוח מנושא 1.2, שם אלה שלוש רמות קושי של אותו שלב. כאן, כדי שכל רמה תהיה קשה מהקודמת, כל שלב קיבל רמה אחת. ברמה הקשה שתי המצלמות מסתובבות מהר (בנושא 1.2 רק אחת).

**מה מהחזון עוד לא בנוי ברמות** (זה המשחק עצמו, שבא אחרי המפות):
* המשימות והניצחון של כל רמה, החפירה, התקווה, האוכל והמים.
* ההפצצות ברמה הבינונית וברמה הקשה: החשמל נופל לכמה שניות והמצלמות כבות.
* ברמה הקשה: השומר השלישי בודק את התא, ומי שלא על המזרן נתפס. כאן הוא רק מגיע לדלת ותופס בעיניים, כמו כל שומר. גם הסוללה של האור עוד אין.
* הפינה שליד השקים ברמה הקלה שקטה רק כשהשומר בחדר שלו. כאן האור העמום שלה דולק תמיד, והשומר עובר דרכה.

## בדיקות יחידה

ב-[Assets/Tests/EditMode](Assets/Tests/EditMode), מ-Window > General > Test Runner:

| קובץ | מה נבדק |
|---|---|
| [OpeningTimelineTests](Assets/Tests/EditMode/OpeningTimelineTests.cs) | איזה חלק של הסרט מתנגן בכל שנייה |
| [TurnMeterTests](Assets/Tests/EditMode/TurnMeterTests.cs) | הסיבוב מצטבר לשני הכיוונים, ומעבר דרך 360 נספר נכון |
| [LevelLayoutTests](Assets/Tests/EditMode/LevelLayoutTests.cs) | קריאת המפה: קירות (גם מצלמה על קיר), דלתות, אדמה שלא נחפרה, איפה הגיבור מתחיל, תווים לא מוכרים ושורות באורך שונה, מעברים צרים, התא, מרחק בצעדים והליכה בקו ישר |
| [FrozenDaysPlanTests](Assets/Tests/EditMode/FrozenDaysPlanTests.cs) | סך השינוי בתקווה בימים הקפואים, כדי שמי שמדלג יגיע לאותה תקווה (30) |
| [OpeningLookTests](Assets/Tests/EditMode/OpeningLookTests.cs) | המראה של הסרט מתקרב ליעד בלי לעבור אותו, לשני הכיוונים |
| [GuardSightTests](Assets/Tests/EditMode/GuardSightTests.cs) | מה בתוך החרוט של הפנס (קרוב, רחוק מדי, בצד, מאחור), ולמה בודקים את כל הגוף (הראש יכול להיות מעל החרוט כשהחזה בתוכו), והחשיפה: מתמלאת מהר יותר מקרוב, מתרוקנת, ונשארת בין 0 ל-1 |
| [ScreenEdgeTests](Assets/Tests/EditMode/ScreenEdgeTests.cs) | הסמן: נשאר על היעד כשהוא בשדה הראייה, נדחף לשוליים כשהוא בצד או מאחור, והחץ פונה לכיוון הנכון |
| [WavesTests](Assets/Tests/EditMode/WavesTests.cs) | קצב המוזיקה, גלי הסינוס, הפיזור על רשימה, הרעש, והמעבר על רשימה שחוזרת (כולל רשימה ריקה) |
| [GuardRouteTests](Assets/Tests/EditMode/GuardRouteTests.cs) | מסלול סביב טבעת תקין, קטע דרך סלע או באלכסון הוא בעיה (גם הקטע שחוזר להתחלה), ואילו משבצות השומר דורך עליהן |
| [LevelZonesTests](Assets/Tests/EditMode/LevelZonesTests.cs) | התא והמסדרון נבדלים בדלת, חפץ שייך לאזור שסביבו, אין חפצים בפתח, במעבר צר או בדרך של שומר, הפיזור השווה, ושכבות האדמה |
| [CameraSweepTests](Assets/Tests/EditMode/CameraSweepTests.cs) | המצלמה מתחילה באמצע, מגיעה לשני הקצוות ברבע ובשלושה רבעים, וחוזרת אחרי סיבוב שלם, בלי לעבור את הקצוות. גם בין 10 מצלמות אין שתיים שמסתובבות כמעט יחד |
| [LevelAssetsTests](Assets/Tests/EditMode/LevelAssetsTests.cs) | הנכסים האמיתיים: כל מפה מלבן של תווים מהמקרא, עם מזרן ודלת אחת. כל שומר יכול ללכת במסלול שלו. כל רמה קשה מהקודמת (יותר שומרים ומצלמות, וחרוט רחב יותר) |

## מה עוד לא בנוי

| במסמך העיצוב | בגרסה הזאת |
|---|---|
| אזהרת תוכן לפני הפתיחה, שצריך לאשר | שורת אזהרה בתחתית התפריט הראשי, בלי אישור |
| בפתיחה: יריות, צעקות, אזעקה ומנוע של רכב | אין הקלטות כאלה. שומעים מוזיקה, דופק ונשימה |
| בימים הקפואים: המגש, הצחוק, החבל והצמיד נראים ונשמעים | הימים בנויים, אבל האירועים מסופרים במחשבות של הגיבור בלבד. אין עדיין מגש, חבל או צליל צחוק |
| להשתחרר מהחבל, דפי היומן, מקש ההאזנה, מצלמת אבטחה | אין עדיין. היומן הוא שורה אחת |
| שומרים שמדברים מאחורי הדלת | השומר שותק |
| ברמות: משימות, חפירה, תקווה, הפצצות, חוק החלון | המפות בנויות, השומרים והמצלמות תופסים. המשחק עצמו ברמות עוד לא |

השומר והחפצים בנויים מצורות פשוטות (גלילים, כדורים, קוביות). השומר מוחזק כהה בכוונה, כדי שייראה כצללית מול האור של הפנס שלו.

## איך מריצים

1. אחרי `git clone` מריצים `git lfs pull`, כי התמונות והצלילים שמורים ב-Git LFS.
2. ב-Unity Hub פותחים את התיקייה של המאגר, בגרסה 6000.3.25f1.
3. פותחים את הסצנה `Assets/Scenes/Tutorial` ולוחצים Play. מהתפריט אפשר לבחור את שלב הלימוד או כל אחת מהרמות.

הסצנות נבנות מקוד. אחרי שינוי במפה, בנכס של רמה או בכלי העורך מריצים `Tools > Tunnel > Build All Scenes` (או רק `Build Tutorial Scene` / `Build Level Scenes`). את הטקסטורות ואת ציורי הסרט צובעים מחדש ב-`Tools > Tunnel > Paint Textures` וב-`Tools > Tunnel > Paint Opening Pictures`.

**בדפדפן:** לכל הפלטפורמות יש נכס רינדור אחד (`Assets/Settings/Mobile_RPAsset`), עם צללים לאורות נקודתיים. בלי זה כל המשטחים המוארים יוצאים שחורים ב-WebGL, אז לא לכבות שם את Additional Lights > Cast Shadows. בנייה לדפדפן: `Tools > Tunnel > Build WebGL` (יוצאת לתיקייה `../ex6-webgl-build`, מחוץ למאגר).

## קרדיטים

צליל המכות כשנתפסים (`Beating.wav`) נבנה משני צלילים חינמיים של [Mixkit](https://mixkit.co/free-sound-effects/punch/), ברישיון Mixkit (בלי חובת קרדיט): "Strong punches to the body" ו-"Body cutting impact".

</div>
