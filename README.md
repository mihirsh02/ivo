# Ivo Website

Static-first marketing, documentation, and download website for **Ivo** — the local-first AI workspace & developer studio for Windows.

## Tech Stack

- **Framework**: Astro (static output)
- **Interactive Islands**: React + TypeScript + Motion for React
- **Styling**: Tailwind CSS 4
- **Docs & Search**: Astro Content Collections (MDX) + Pagefind
- **Testing**: Playwright + `@axe-core/playwright`
- **CI/CD**: GitHub Actions → GitHub Pages

## Development

```powershell
pnpm install
pnpm dev
```

## Build & Test

```powershell
pnpm check
pnpm build
pnpm test:e2e
```
