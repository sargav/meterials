# Role Path – React + Vite app

## Context
New app (empty folder `role-path`) for software-development roles: user picks a current role from a closed list → sees 3 topics that advance them → clicking a topic shows 4 learning links. Data lives in a JSON file built as part of the task, statically imported at app load.

Decisions (from user): JavaScript (JSX), static `import` of JSON, Hebrew RTL UI, plain CSS per component, `<select>` dropdown, Hebrew titles/descriptions (real URLs), single page with state (no router), no tests / no extra checks.

## Setup
- Step 0: copy this plan to `role-path/PLAN.md`.
- `npm create vite@latest . -- --template react` in the project folder, then `npm install`.
- Remove Vite demo content (`App.css` demo styles, `assets/react.svg`, counter code).
- `index.html`: `<html lang="he" dir="rtl">`, Hebrew `<title>`.

## Structure
```
src/
  main.jsx
  index.css                      # global: font, RTL, CSS variables
  data/rolesData.json
  components/
    Home/Home.jsx + Home.css             # general component, owns state
    RoleSelector/RoleSelector.jsx + .css # <select> of roles
    TopicList/TopicList.jsx + .css       # renders 3 TopicItem
    TopicItem/TopicItem.jsx + .css       # single topic (button, active state)
    LinkList/LinkList.jsx + .css         # renders 4 LinkItem
    LinkItem/LinkItem.jsx + .css         # single link (<a target=_blank rel="noopener noreferrer">)
```
`main.jsx` renders `<Home />` in `StrictMode`.

## JSON shape (`src/data/rolesData.json`)
```json
{ "roles": [ { "id": "frontend", "name": "מפתח/ת Frontend",
    "topics": [ { "id": "fe-react-advanced", "title": "...", "description": "...",
      "links": [ { "id": "...", "title": "...", "description": "...", "url": "https://..." } ] } ] } ] }
```
9 roles: Frontend, Backend, Full Stack, DevOps, QA, Data Engineer, AI/ML Engineer, Mobile, Team Lead × 3 topics × 4 links. URLs to stable official/known sources (react.dev, MDN, docs.docker.com, kubernetes.io, playwright.dev, developer.android.com, pytorch.org, etc.).

## Data flow / state (in Home)
- `import data from '../../data/rolesData.json'`.
- State: `selectedRoleId`, `selectedTopicId` (IDs only; derive objects via `find` – single source of truth).
- Changing role resets `selectedTopicId` to `null`.
- Props down, callbacks up: `RoleSelector({roles, selectedRoleId, onSelect})`, `TopicList({topics, selectedTopicId, onSelect})`, `TopicItem({topic, isActive, onSelect})`, `LinkList({topic})`, `LinkItem({link})`.
- Conditional rendering: TopicList only after role chosen; LinkList only after topic chosen. Placeholder option "בחר/י תפקיד" in select.
- Best practices: stable `key` = ids, semantic HTML (`<label htmlFor>`, `<ul>/<li>`, `<button>`), `aria-pressed` on active topic, small pure components, no inline styles.

## Verification
- `npm run dev`, open the local URL: choose each role → 3 topics appear; click topic → 4 links open in new tab; switching role clears links; layout RTL.
- `npm run build` succeeds.
