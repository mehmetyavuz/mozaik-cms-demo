# Mozaik: multi-tenant CMS

Mozaik serves many independent websites from one API and one database. Each
tenant has its own content, menus, people, home page template and theme colour,
and no tenant can see another's data.

This repository is a complete, runnable demo: an ASP.NET Core 8 API, three
Vue 3 front ends, sample data for four fictional organisations in Turkish and
English, and a single Docker image that serves all of it.

**Live demo: https://cms-demo.mehmetyavuz.dev** (sign in with `demo` / `demo`).
Every visitor gets a private copy of the data, so you can edit anything. The
tenants are on their own subdomains:
[nova](https://nova.cms-demo.mehmetyavuz.dev),
[pusula](https://pusula.cms-demo.mehmetyavuz.dev),
[defne](https://defne.cms-demo.mehmetyavuz.dev),
[kanat](https://kanat.cms-demo.mehmetyavuz.dev).

![Landing page](docs/landing.jpg)

| Tenant site, "Corporate" template | Tenant site, "Showcase" template |
|---|---|
| ![Nova Robotik home page](docs/site-corporate.jpg) | ![Defne Kahve home page](docs/site-showcase.jpg) |

| Tenant content panel | Platform admin |
|---|---|
| ![Content list in the tenant panel](docs/panel.jpg) | ![Tenant list in the platform admin](docs/platform-admin.jpg) |

## Highlights

- **Multi-tenancy in one deployment.** One build of the visitor app serves every
  tenant: it resolves the tenant, then takes its template and colour from the
  API and themes itself.
- **A demo anyone can edit safely.** Signing in gives each visitor a private
  copy of the database and upload folder, so changes are never shared and
  nothing needs moderating.
- **Two languages end to end.** Content, interface text and API messages are
  all available in Turkish and English.
- **Layered API.** Controllers, services, repositories and entities are kept
  apart; services return results instead of throwing; sign-in is behind an
  interface so the identity source can be swapped.
- **Motion with restraint.** anime.js drives the entrances, counters and the
  landing page mosaic, and everything stands still for visitors who prefer
  reduced motion.

## What is in it

| Path | App | Stack |
|---|---|---|
| `/` | Platform landing page: the tenants and how it works | Vue 3, anime.js |
| `<tenant>.<host>/tr` or `/tr?site=<tenant>` | Visitor site of a tenant: four home page templates, mega menu, search, TR/EN | Vue 3, Vite, Pinia, vue-i18n, anime.js |
| `/panel/` | Tenant admin: pages, menus, sliders, attachments, rich text | Vue 3, CKEditor 5, vuedraggable |
| `/yonetim/` | Platform admin: tenants, templates, colours, users | Vue 3, Bootstrap 5 |
| `/api/` | REST API, Swagger at `/api/swagger` | ASP.NET Core 8, EF Core, SQLite, Autofac, AutoMapper, JWT |

The sample tenants, one per home page template, each with Turkish and English content:

| Tenant | Template | What it shows |
|---|---|---|
| Nova Robotik (`nova`) | Kurumsal | Mega menu, hero slider, poster stacks, counters, quick-link strip |
| Pusula Gazetesi (`pusula`) | Yayın | Lead story and category rows |
| Defne Kahve (`defne`) | Vitrin | Image-led mosaic |
| Kanat Derneği (`kanat`) | Topluluk | Announcements first, events beside them |

## How it is built

### Tenants

A `Site` row has a domain, a template and a theme colour. Content, menus,
sliders, contact details, people and the other modules all carry a `SiteId`,
and most carry a `LangCode`. Adding a tenant is a row in the platform admin, not
a deployment.

The visitor app is the same build for every tenant. It resolves the tenant,
asks the API for its template and colour, derives its palette from that colour
(`web/site/src/helpers/theme.js`) and renders the matching home page.

Tenants are addressed in one of two ways, chosen by one setting:

- **Subdomains.** With `Platform:BaseHost` set to, say, `cms.example.com`, that
  host serves the landing page and the two admin apps, and every tenant gets
  `<domain>.cms.example.com`. One wildcard DNS record and one wildcard
  certificate cover all of them, so a tenant created in the platform admin is
  reachable on its own address straight away. The demo cookie is scoped to the
  base host, which is what lets an edit made in the panel show up on the
  tenant's subdomain.
- **Listed subdomains.** Where a wildcard is not available, `Platform:TenantSubdomains`
  names the tenants that have their own subdomain (`nova,defne`). The others,
  including tenants created later, open on the base host with `?site=`.
- **Single host.** With the setting empty, everything is on one host and the
  tenant is chosen with `?site=`. This is the default for local development.

The front ends do not hard-code either scheme. They ask `GET /api/platform`
which one is in use and build every tenant link through one helper
(`src/helpers/platform.js`). A tenant's domain is validated as a single DNS
label for the same reason.

### Layers

```
WebApi (controllers)  ->  Business (services, rules)  ->  DataAccess (EF Core, DTOs)  ->  Core / Entity
```

- Services return `IResult` / `IDataResult<T>` instead of throwing; controllers
  turn them into status codes.
- Repositories derive from one generic `EFEntityRepositoryBase<T>`.
- Menus are stored flat with a `ParentId` and returned as a tree.
- A page is either one rich-text body or an ordered list of blocks (used for
  team pages), with images and files attached.

### Authentication

The CMS stores no passwords. `IIdentityProvider` validates the user name and
password against an external source, and the CMS only decides what that user
may manage. On success it issues a JWT carrying the user name, role and tenant.

- Signing in with a tenant domain gives a token for that tenant, if the user is
  assigned to it (`UserSite`).
- Signing in without a domain gives a platform token, for admins only.
- `SsoIdentityProvider` asks an external login service (`Sso:LoginUrl`);
  `DemoIdentityProvider` accepts the fixed demo account.

Read endpoints are public. Every request that changes data needs a valid token.

### Per-visitor workspaces

The demo must let anyone edit content without letting visitors see or damage
each other's work.

- The seeded database is a template. Signing in (`POST /api/login`) copies it
  into a new workspace and sets an HttpOnly cookie; later requests with that
  cookie run against the copy (`WebApi/Demo/WorkspaceMiddleware.cs`).
- Without a workspace, reads see the template and writes are rejected.
- Uploads go to the workspace's own folder and are served only to its owner.
  Anything that is not an image or a PDF is sent as a download.
- Workspaces are deleted on sign-out, after `Demo:IdleMinutes` without a
  request, and when `Demo:MaxWorkspaces` is reached (oldest first). They live on
  the container's ephemeral disk, so a restart clears them too.
- A workspace is only created by a POST, so crawlers do not create any.

The switch is one interface, `IWorkspaceContext`, which tells the `DbContext`
and the file service where to read and write. With `Demo:Enabled=false` the API
uses a single database and the SSO provider.

### Languages

Everything is available in Turkish and English.

- **Content** is stored per language (`LangCode`), so each tenant has a Turkish
  and an English site under `/tr` and `/en`, each with its own pages and menu.
- **Interface** text of the three front ends lives in `src/lang/tr.json` and
  `en.json` (vue-i18n). The choice is kept in `localStorage` (`mozaik.lang`) and
  shared by the landing page and both panels; without a saved choice the
  browser language decides.
- **API messages** are produced in Turkish by the services. A result filter
  translates them when the request asks for English with `Accept-Language`
  (`Core/Utilities/Messages/MessageCatalog.cs`), so the services stay unaware of
  language.

### Motion

Animation uses anime.js through a small layer (`web/site/src/helpers/motion.js`):
a `v-reveal` directive for scroll-in and staggered lists, count-up numbers and
rising headlines. Content is only hidden while JavaScript is running and the
visitor has not asked for reduced motion.

## Run it

With Docker:

```bash
docker build -t mozaik-demo .
```

```bash
docker run --rm -p 8080:8080 mozaik-demo
```

Then open http://localhost:8080 and sign in with `demo` / `demo`.

Without Docker you need the .NET 8 SDK and Node 20:

```bash
cd api/WebApi && dotnet run
```

```bash
cd web/site && npm install && npm run dev
```

The Vite dev server proxies `/api` and `/dosya` to `http://localhost:8080`. The
panels in `web/panel` and `web/yonetim` start the same way.

To try tenant subdomains locally, use a `.localhost` name, which browsers
resolve to this machine without any DNS setup:

```bash
docker run --rm -p 8080:8080 -e Platform__BaseHost=mozaik.localhost mozaik-demo
```

Then open http://mozaik.localhost:8080; the tenants are at
`http://nova.mozaik.localhost:8080` and so on.

## Configuration

Settings are in `api/WebApi/appsettings.json` and can be overridden with
environment variables (`Section__Key`).

| Setting | Meaning |
|---|---|
| `Demo:Enabled` | Per-visitor workspaces and the demo account |
| `Demo:IdleMinutes`, `Demo:MaxWorkspaces`, `Demo:MaxWorkspaceMb` | Workspace limits |
| `Platform:BaseHost` | Host of the platform; tenants are served from its subdomains. Empty: single host with `?site=` |
| `Platform:TenantSubdomains` | Comma-separated tenants that have a subdomain. Empty: all of them (needs wildcard DNS and certificate) |
| `Storage:DataDir` | Where the database and uploads are written |
| `TokenOptions:SecurityKey` | JWT signing key; a random one is generated per start when empty |
| `Sso:LoginUrl` | Login service used when the demo is off |

## About the sample data

All tenants, people and content are made up. The images are abstract SVGs drawn
by `tools/make_seed_images.py` in each tenant's colour.
