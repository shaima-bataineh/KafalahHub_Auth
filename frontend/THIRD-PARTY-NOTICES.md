# Frontend template sources

## Public site

[Hopewell](https://themewagon.com/themes/hopewell/) by [K29Solutions](https://www.templatemonster.com/authors/k29solutions/), distributed by [ThemeWagon](https://www.themewagon.com). The [preview](https://preview.themewagon.com/hopewell/) and [theme stylesheet](https://preview.themewagon.com/hopewell/assets/style.css) supplied the public layout, typography, hero, cause cards, buttons and footer styling. The original page uses Bootstrap 5.3.8. The footer keeps the original attribution. See [ThemeWagon's terms for free themes](https://themewagon.com/license/).

Angular handles routing, navigation and dropdowns. The template's demo totals, donation simulation, volunteer area, testimonials, newsletter and third-party scripts are omitted. The initial spinner and scroll reveals adapt [Hopewell's timings](https://preview.themewagon.com/hopewell/assets/script.js) with Angular, CSS and IntersectionObserver.

## Dashboard

[Start Bootstrap SB Admin](https://github.com/StartBootstrap/startbootstrap-sb-admin) 7.0.7 supplied the top navigation, sidebar structure and dashboard layout. Its original stylesheet includes Bootstrap 5.2.3. The Angular version adapts the layout rules and shares Bootstrap 5.3.8 with Hopewell. [MIT license](licenses/sb-admin.txt).

[Chart.js](https://www.chartjs.org/) renders the staff dashboard charts. Chart.js and its color dependency are MIT licensed. The production build includes third-party license notices.

## Libraries and fonts

- [Bootstrap 5.3.8](licenses/bootstrap.txt) and [Bootstrap Icons 1.11.3](licenses/bootstrap-icons.txt) come from npm. The project only bundles the Bootstrap partials and icon SVGs listed in `src/styles`. Neither template loads jQuery or Bootstrap JavaScript.
- Bootstrap 5.3 uses Sass `@import` for its partials. The Angular build silences the Sass `import` deprecation for this setup. Revisit that option when updating Bootstrap.
- [Poppins](licenses/poppins.txt) and [Nunito Sans](licenses/nunito-sans.txt) are served locally from Fontsource packages.

## Photography

The [Unsplash license](https://unsplash.com/license) covers the following images. The cover photo and the education and health images come from the Hopewell preview. The other photos illustrate categories or hobbies. All sample beneficiary records are fictional.

| File in `public/images` | Original |
| --- | --- |
| `hero.webp` | [Unsplash photo 1488521787991-ed7bbaae773c](https://images.unsplash.com/photo-1488521787991-ed7bbaae773c) |
| `education.webp` | [Unsplash photo 1503676260728-1c00da094a0b](https://images.unsplash.com/photo-1503676260728-1c00da094a0b) |
| `health.webp` | [Unsplash photo 1584515933487-779824d29309](https://images.unsplash.com/photo-1584515933487-779824d29309) |
| `food.webp` | [Unsplash photo 1498837167922-ddd27525d352](https://images.unsplash.com/photo-1498837167922-ddd27525d352) |
| `clothing.webp` | [Unsplash photo 1489987707025-afc232f7ea0f](https://images.unsplash.com/photo-1489987707025-afc232f7ea0f) |
| `housing.webp` | [Unsplash photo 1484154218962-a197022b5858](https://images.unsplash.com/photo-1484154218962-a197022b5858) |
| `art.webp` | [Unsplash photo 1513364776144-60967b0f800f](https://images.unsplash.com/photo-1513364776144-60967b0f800f) |
| `football.webp` | [Unsplash photo 1574629810360-7efbbe195018](https://images.unsplash.com/photo-1574629810360-7efbbe195018) |
| `garden.webp` | [Unsplash photo 1416879595882-3373a0480b5b](https://images.unsplash.com/photo-1416879595882-3373a0480b5b) |
| `music.webp` | [Unsplash photo 1511379938547-c1f69419868d](https://images.unsplash.com/photo-1511379938547-c1f69419868d) |
| `learning.webp` | [Unsplash photo 1509062522246-3755977927d7](https://images.unsplash.com/photo-1509062522246-3755977927d7) |
| `reading.webp` | [Unsplash photo 1507842217343-583bb7270b66](https://images.unsplash.com/photo-1507842217343-583bb7270b66) |
