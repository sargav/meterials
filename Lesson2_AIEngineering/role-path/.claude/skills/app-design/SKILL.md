---
name: app-design
description: מערכת העיצוב של role-path - פלטת צבעים, טיפוגרפיה, ריווח וכללי עקביות. חובה לטעון (לפני כל עריכה!) בכל בקשה שנוגעת למראה, גם אם היא נראית קטנה או "שורה אחת" - שינוי צבע (צבע טקסט, רקע, כותרת, כפתור, גבול), גופן, גודל, ריווח, רדיוס, צל, מצב dark/theme, הוספה או שינוי של קובץ CSS או של רכיב. כל עריכה של src/index.css או של קובץ .css ברכיב, או של משתני --color-*, מחייבת טעינה של הסקיל הזה קודם. (design, styling, UI, theme, color, colour, text color, font, spacing, CSS, עיצוב, צבע, צבעים, שנה את הצבע, לכחול, לאדום, סגנון, מראה)
---

# עיצוב האפליקציה role-path

סגנון: **נקי, מודרני ומינימליסטי**, כמו אפליקציית WEB עכשווית. הרבה אוויר, כרטיסים לבנים על רקע בהיר, צבע ראשי אחד (אינדיגו), פינות מעוגלות וצללים עדינים.
הדבר החשוב ביותר: **עקביות**. כל רכיב חדש חייב להיראות כאילו הוא חלק מאותה מערכת.

## כללי ברזל (עקביות)

1. **אין ערכים קשיחים.** צבעים, רדיוס, צללים וריווחים באים רק מ-CSS variables שמוגדרים ב-`src/index.css` תחת `:root`. אם חסר token, מוסיפים אותו ל-`:root` ולא כותבים hex בתוך קובץ של רכיב.
2. **צבע ראשי אחד.** אינדיגו (`--color-primary`) לכותרת, קישורים, מצב פעיל ו-focus. אין צבעי הדגשה נוספים.
3. **אותו מבנה כרטיס בכל מקום** (ראו "רכיבים") - TopicItem ו-LinkItem חולקים אותו מראה בסיסי.
4. **CSS לפי הפרויקט:** קובץ CSS נפרד לכל רכיב ב-`src/components/<Name>/`, שמות BEM (`topic-item__title`), בלי inline styles ובלי ספריות CSS.
5. **RTL:** משתמשים ב-logical properties (`margin-inline-start`, `padding-inline`, `text-align: start`, `inset-inline-end`) ולא ב-`left`/`right`. אייקוני חיצים צריכים להתהפך לפי כיוון.
6. כל מצב אינטראקטיבי חייב: `:hover`, `:focus-visible`, ובמקרה הצורך מצב פעיל (`--active`).

## פלטת צבעים

הערכים הקיימים ב-`index.css` הם המקור. התוספות מסומנות ב-**(חדש)** ויש להוסיף אותן ל-`:root` כשצריך.

| Token | ערך | שימוש |
|---|---|---|
| `--color-bg` | `#f5f7fb` | רקע הדף |
| `--color-surface` | `#ffffff` | כרטיסים, select, משטחים |
| `--color-text` | `#1f2937` | טקסט ראשי |
| `--color-muted` | `#6b7280` | תיאורים וטקסט משני |
| `--color-primary` | `#4f46e5` | צבע ראשי: כותרות, קישורים, גבול פעיל |
| `--color-primary-hover` **(חדש)** | `#4338ca` | hover על אלמנט ראשי מלא |
| `--color-primary-soft` | `#eef2ff` | רקע של פריט פעיל או hover |
| `--color-border` | `#d9dee8` | גבולות וקווים מפרידים |
| `--color-focus-ring` **(חדש)** | `rgba(79, 70, 229, 0.35)` | טבעת focus |

```css
:root {
  --color-primary-hover: #4338ca;
  --color-focus-ring: rgba(79, 70, 229, 0.35);

  --radius: 10px;
  --radius-lg: 14px;
  --shadow-sm: 0 1px 2px rgba(31, 41, 55, 0.06);
  --shadow-md: 0 4px 12px rgba(31, 41, 55, 0.08);
  --transition: 150ms ease;
}
```

יחס ניגודיות: טקסט על רקע חייב לעמוד ב-WCAG AA (4.5:1). `--color-muted` על לבן עומד בזה, ולא להבהיר אותו.

## טיפוגרפיה

- גופן: `var(--font)` (Segoe UI / Arial Hebrew / Arial). לא מוסיפים גופנים נוספים.
- `line-height: 1.5` גלובלי.

| תפקיד | גודל | משקל | צבע |
|---|---|---|---|
| כותרת ראשית (`home__title`) | 1.8rem | 700 | primary |
| כותרת סקשן (`*-list__title`) | 1.2rem | 700 | text |
| כותרת פריט | 1rem | 600-700 | text (נושא) / primary (קישור) |
| תיאור | 0.9rem | 400 | muted |

## ריווח ופריסה

סקאלה אחת בלבד (כפולות של 0.25rem): `0.25 · 0.5 · 0.75 · 1 · 1.5 · 2rem`.

- עמוד: `max-width: 720px`, ממורכז, `padding: 2rem 1rem`.
- רווח בין סקשנים: `1.5rem`. רווח בין פריטי רשימה: `0.6-0.75rem` (grid עם `gap`).
- ריפוד פנימי של כרטיס: `0.9rem 1rem`.
- Mobile first: הכל עמודה אחת, ורק אם יש צורך מוסיפים `@media (min-width: 640px)`.

## רכיבים

**כרטיס (TopicItem, LinkItem):**
```css
background: var(--color-surface);
border: 1px solid var(--color-border);
border-radius: var(--radius);
box-shadow: var(--shadow-sm);
transition: border-color var(--transition), background var(--transition), box-shadow var(--transition);
```
- hover: `border-color: var(--color-primary)` ו-`box-shadow: var(--shadow-md)`.
- פעיל (`--active`): בנוסף רקע `--color-primary-soft`.

**שדה בחירה (RoleSelector):** אותו border ו-radius כמו כרטיס, רקע surface, `padding: 0.6rem 0.8rem`. ב-focus: גבול primary וטבעת.

**כפתור ראשי מלא (אם יתווסף):** רקע `--color-primary`, טקסט לבן, `border-radius: var(--radius)`, hover ל-`--color-primary-hover`.

**Focus (לכל אלמנט אינטראקטיבי):**
```css
:focus-visible {
  outline: 2px solid var(--color-primary);
  outline-offset: 2px;
  box-shadow: 0 0 0 4px var(--color-focus-ring);
}
```

## נגישות

- `aria-pressed` על כפתור הנושא הפעיל, ו-`target="_blank" rel="noopener noreferrer"` על קישורים חיצוניים.
- לא להעביר מידע רק בצבע. מצב פעיל מקבל גם גבול וגם רקע.
- אזורי לחיצה לפחות 44px גובה.
- כבוד ל-`prefers-reduced-motion`: מבטלים transitions בתוך `@media (prefers-reduced-motion: reduce)`.

## צ'קליסט לפני סיום שינוי עיצובי

- [ ] אין hex, `px` של רדיוס או צל כתובים ישירות בקובץ רכיב, רק variables.
- [ ] הרכיב משתמש בסקאלת הריווח ובטבלת הטיפוגרפיה.
- [ ] יש hover ו-`:focus-visible`.
- [ ] עובד ב-RTL (logical properties) וגם במסך צר (~360px).
- [ ] הרכיב נראה אחיד לשאר הכרטיסים באפליקציה.
- [ ] `npm run lint` עובר.
