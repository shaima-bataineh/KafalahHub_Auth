# KafalaHub frontend

Angular 22 with standalone components, Reactive Forms, routing and the team's SSR setup. The public pages use Hopewell. The dashboard uses SB Admin 7.

Public child profiles still use examples. Login, dashboard totals, charts and PDF reports require the .NET API configured in `src/environments/environment.ts` (default `https://localhost:7194/api`). Use team test accounts for local development.

## Run locally

Use a Node version supported by the locked Angular CLI (`^22.22.3`, `^24.15.0` or `>=26.0.0`). Run these commands from the repository root in PowerShell.

```powershell
cd frontend
npm.cmd ci
npm.cmd start
```

Open [localhost:4200](http://localhost:4200). Sign in at `/login` to open the dashboard for your account. The Angular tests use simulated HTTP responses and run without the API.

| Route | What to try | Entry point under `src/app` |
| --- | --- | --- |
| `/` | Jump to the sponsorship steps, expand a question, select a cause | `Pages/home` |
| `/children` | Page through six examples and filter by city | `Pages/children` |
| `/children/1` | Refresh the details page and check the monthly amount | `Pages/child-details` |
| `/donate?category=2` | Switch between five causes and try the amount input | `Pages/donate` |
| `/login` | Sign in with a test account | `Pages/login` |
| `/admin/dashboard`, `/staff/dashboard` | Review the four KPIs and two donation charts | `Pages/Staff/dashboard` |
| `/admin/donations-reports`, `/staff/donations-reports` | Download a PDF for an inclusive UTC date range | `Pages/Staff/donations-reports` |
| `/sponsor/dashboard` | Check your total giving, active sponsorships and payment count this year | `Pages/Sponsor/sponsor-dashboard` |
| `/admin/beneficiaries`, `/staff/beneficiaries` | Search by name or city and open a profile | `Pages/Staff/beneficiaries` |

The API returns the role on login. `Core/Guards/role-guard.ts` controls routing and `Core/Navigation/sidebar-menu.ts` controls menu visibility. `Core/Interceptors/auth-interceptor.ts` adds the token to private API calls. The API checks permissions and identifies the sponsor from the authenticated user for `GET /api/Dashboard/my`. A sponsor opening a staff report URL should return to their own dashboard.

## Where code goes

Keep the folder case exactly as shown. Linux treats `Shared` and `shared` as different directories.

```text
src/app/
  Core/Services/        Data access and shared services
  Layout/               Public and dashboard shells, headers and footers
  Models/               Typed response and view models
  Pages/                Routed screens, with local subcomponents
    Admin/              Admin-only pages and admin.routes.ts
    Staff/              Shared Admin and CaseOfficer pages and staff.routes.ts
    Sponsor/            Personal sponsor pages and sponsor.routes.ts
    children/           Public directory and children.routes.ts
  Shared/
    Components/         Reusable brand, child card and pagination
    Directive/          DOM behavior shared across components
    Pipes/              Display formatting such as jod
  app.routes.ts         Top-level entry points
  app.routes.server.ts  Rendering decisions for direct requests
  app.config.ts         Application providers
```

Each component has a folder containing its `.ts`, `.html`, `.css` and `.spec.ts`. Keep feature-only pieces close to the page, like `Pages/home/hero`. Move a component into `Shared/Components` when it belongs to multiple screens.

### Adding a screen

1. Create a folder under the appropriate feature. Copy the file structure of `Pages/Staff/beneficiaries` or use Angular CLI and check the generated path matches the training example.
2. Add a lazy route in that feature's routes file. Put shared staff pages in `Pages/Staff/staff.routes.ts` and admin-only pages in `Pages/Admin/admin.routes.ts`. Add a new public section before the wildcard in `app.routes.ts`.
3. Put API calls in `Core/Services` and response types in `Models`. Keep staff-only fields out of public models. Use Angular router links for internal navigation.
4. Keep component styles local. Public theme defaults live in `src/styles/hopewell.css` under `.public-site`. Add Bootstrap partials in `src/styles/bootstrap.scss` and icon names in `src/styles/icons.scss`. The browser loads local fonts and images. Keep the template credits in both footers.
5. Test navigation from another page, a direct reload, a phone width, and keyboard controls. Include a screenshot with the pull request.

## Loading and scroll effects

The app shell mounts `Shared/Components/preloader` once per document. `Core/Services/initial-load.ts` dismisses it 400 ms after loading with a 2.5 s maximum wait. Changing routes does not restart the spinner.

To reveal a new block, import `Reveal` from `Shared/Directive/reveal` in the page component, add it to the component's `imports`, then attach the directive to the block in the HTML.

```html
<div appReveal="fade-up" [revealDelay]="100">...</div>
```

The delay is in milliseconds. Supported effects are `fade-up` (default), `fade-left`, `fade-right` and `zoom-in`. See `Pages/home/home.html` for staggered cards. The browser observes each block once and disconnects when it enters view. Edit `src/styles/reveal.css` to change motion and timing. Reduced motion skips both effects.

## API integration

| Requirements | Integration work |
| --- | --- |
| FR-01 to FR-06 | Reuse the existing login, registration, token storage, interceptor and route guards. Check account permissions on the API too. |
| FR-07 to FR-11 | Replace `Core/Services/preview-catalog.ts` with typed API services. Move filtering, sorting and paging to the server. Keep the public list limited to waiting children. |
| FR-12 to FR-19 | Add request review, sponsorship management, server-confirmed payments and receipts. Use IDs and amounts validated by the API. |
| FR-20 to FR-25 | Add disbursements and notification screens. The API handles email, jobs and protected documents. |
| FR-26 to FR-28 | DashboardService loads KPIs and Chart.js data. ReportService downloads the PDF generated by QuestPDF at `GET /api/Reports/donations?from=YYYY-MM-DD&to=YYYY-MM-DD`. |

Public pages are prerendered where possible. Child detail URLs use server rendering. Admin, staff and sponsor routes render on the client. Keep user-specific data out of static HTML and shared caches.

## Checks

```powershell
npm.cmd test -- --watch=false
npm.cmd run build
```

To check the built SSR server, run `npm.cmd run serve:ssr:kafalahub-web` after the build, then open [localhost:4000](http://localhost:4000). The SSR host list in `angular.json` allows local previews on `localhost` and `127.0.0.1`. Add the exact deployment hostname before hosting the site.

Use an issue branch from current `main`. Coordinate changes to shared routes, styles and providers before editing the same files. Submit small commits under your own account. Request a teammate review before merging.

See [template and asset sources](THIRD-PARTY-NOTICES.md).
