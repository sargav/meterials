# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## Commands

- `npm run dev` — Vite dev server
- `npm run build` — production build (output in `dist/`)
- `npm run preview` — serve the built app
- `npm run lint` — Oxlint (config in `.oxlintrc.json`)

There is no test setup (by design; see `PLAN.md`). The project is plain JavaScript/JSX, not TypeScript.

## Architecture

A single-page React 19 + Vite app (no router) in Hebrew, RTL (`<html lang="he" dir="rtl">`). The user picks a software role from a `<select>`, sees 3 topics for that role, and clicking a topic shows 4 learning links. `PLAN.md` holds the original design decisions.

- All content comes from [src/data/rolesData.json](src/data/rolesData.json), statically imported in `Home`. Shape: `roles[] → topics[] → links[]` (each with `id`, Hebrew `title`/`description`; links also have `url`). To add or edit content, change only this file.
- [Home.jsx](src/components/Home/Home.jsx) is the only stateful component. It stores only `selectedRoleId` and `selectedTopicId`, and derives the role and topic objects with `find`. Changing the role resets the topic to `null`.
- The other components are presentational and receive props and callbacks. The chain is `RoleSelector`, `TopicList` → `TopicItem`, and `LinkList` → `LinkItem`. `TopicList` renders only after a role is chosen, and `LinkList` only after a topic is chosen.
- Each component lives in `src/components/<Name>/` with its own plain CSS file, using BEM-style class names (e.g. `home__title`). Global styles and CSS variables are in `src/index.css`. Don't use inline styles or CSS frameworks.
- Conventions: use ids as React `key`s, `aria-pressed` on the active topic button, and `target="_blank" rel="noopener noreferrer"` on external links.
