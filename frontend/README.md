# Product Catalog — Frontend

Angular **21** single-page application for listing, creating, editing, and deleting products via the Product Catalog API. Standalone components, lazy-loaded routes, reactive forms, and `HttpClient` with `provideHttpClient(withFetch())`.

See the [repository root README](../README.md) for full-stack context, backend architecture, and API contract.

## Prerequisites

- **Node.js** (LTS recommended) and **npm** — this project pins `packageManager` in [`package.json`](package.json).

## Run the app

```bash
cd frontend
npm install
npm start
```

- **Dev server (default):** http://localhost:4200  
- **API base (default):** http://localhost:5133/api — configured in [`src/environments/environment.development.ts`](src/environments/environment.development.ts) (development build) and [`src/environments/environment.ts`](src/environments/environment.ts) (production build). Start the backend first so CRUD calls succeed.

HTTP profiles and URLs for the API are defined in [`../backend/src/ProductCatalog.Api/Properties/launchSettings.json`](../backend/src/ProductCatalog.Api/Properties/launchSettings.json).

Production bundle: `npm run build` (`ng build`).

## Tests

```bash
cd frontend
npm test
```

For a single test run (CI-style): `npx ng test --watch=false`.

Tests run through **Vitest** via `ng test`. Integration-style coverage lives in `src/app/features/products/products.integration.spec.ts`.

## Project layout (high level)

- `src/app/app.routes.ts` — lazy routes for `/products`, `/products/new`, `/products/:id/edit`
- `src/app/features/products/` — list and form features, `ProductService`
- `src/app/shared/confirm-dialog/` — delete confirmation dialog
- `src/styles/_tokens.scss` — `:root` CSS variables (colors, radii, shadow)
- `src/styles/_shared.scss` — shared panel, form, and button styles
