# Implementation plan: catalog, images, variants, admin panel and reports

_Last updated: 2026-12-06. Status: steps 1–3 done, plus the three pre-step-4 fixes; step 4 next._

This file is the source of truth for the roadmap, so work can continue in a new session. Update the **Status** and **Next Steps** sections whenever a step is finished.

---

## 1. Goal and requirements

Build a production-ready single-shop e-commerce system where:

- An admin uploads products with **several images**, **variants** (color, size and other attributes, each with its own SKU, price and stock) and **categories** (a tree with subcategories).
- An **admin panel** is used to maintain categories, attributes, products, images, variants, stock and orders.
- Customers browse the catalog **without logging in**, filter and search it, and buy.
- Admins get **reports**: sales, revenue, top products, low stock, order status breakdown, CSV export.
- The admin experience is efficient: duplicate a product, bulk actions, draft or published, role permissions, sale prices.

### Decisions (made by the user)

| Decision | Choice | Consequence |
|---|---|---|
| Shop model | **Single shop** (not a marketplace) | `Store` stays in the model, but there is no per-seller data scoping. The server resolves the store instead of the client sending `StoreId`. |
| Image storage | **Local disk now, cloud later** | Code depends only on an `IFileStorage` interface (Application). `LocalFileStorage` comes first; Azure Blob or S3 is added later as a second implementation. |
| Admin UI | **Inside the existing `../ECommerce-Frontend`** | An `/admin` section with role-guarded routes. Stack: React 19, Vite, shadcn, TanStack Query, react-hook-form, zod, zustand, axios. |

### Constraints and conventions (must follow)

- Clean Architecture / DDD / CQRS with MediatR. See `CLAUDE.md`. Slice template: `Ecommerce.Application/Features/ProductItemFeature/Commands/AddProductItemCommand.cs` (static class with `Command`, `Validator`, `Handler` and `Response`, separated by `#region`s).
- Keep the project spelling **Invarient** (attribute, e.g. Color) and **InvarientOption** (value, e.g. Red). `ProductConfirm` is the link from a variant to an option.
- NoTracking is the global default. Call `repository.Update(aggregate)` before `UnitOfWork.SaveEntitiesAsync(ct)`. **Commands that remove children** (variants, options, categories) must load with `IProductRepository.GetByGuidForUpdateAsync` (tracked).
- Business-rule violations: throw `DomainException` (`Ecommerce.Shared/DomainDesign/Abstraction/DomainException.cs`). The middleware maps it to a 400 "Business rule violated" response.
- Input checks go in FluentValidation validators. Controllers mostly return `Ok(response)` without checking `BaseResult.Success`.
- Authorization: `[Authorize(Policy = AuthorizationPolicies.AdminOnly)]` for catalog and store writes, `[Authorize]` for customer endpoints, anonymous for catalog reads.
- **Line endings:** `.cs` files are CRLF. EF migration files and `.md` files are LF. Verify with `git diff --stat` that only intended lines changed.
- New entity configurations must be added to `OnModelCreating` by hand. New repositories must be registered in `Ecommerce.Infrastructure/DependencyResolution/DependencyExtension.cs`.
- Before every migration: back up the database, test the migration on a restored copy (up, down, up), then apply it to `EcommerceDb`.
- Don't commit unless asked. The working tree also holds the user's own uncommitted work; never revert it.

---

## 2. Status overview

| Step | Title | Status |
|---|---|---|
| 1 | Security foundation (roles and policies) | ✅ Done and tested |
| 2 | Catalog model fixes and migration `CatalogModelV2` | ✅ Done, tested, applied to `EcommerceDb` |
| 3 | Category attributes API (Invarients and Options) | ✅ Done, tested, applied to `EcommerceDb` |
| 4 | Image upload (`IFileStorage`) | ⏭️ **Next** |
| 5 | Product and variant write API (categories, options, bulk, status, stock, concurrency) | ⬜ Not started |
| 6 | Catalog read API (paging, search, filters) | ⬜ Not started |
| 10 | Order workflow and price snapshot | ⬜ Not started |
| 11 | Stock history and reservation | ⬜ Not started |
| 12 | Reports API | ⬜ Not started |
| 7 | Admin panel UI (ECommerce-Frontend) | ⬜ Not started |
| 13 | Admin dashboard and usability features | ⬜ Not started |
| 8 | Tests (alongside every step) | ⬜ Not started (`Ecommerce.Test` is empty) |
| 9 | Production readiness | ⬜ Not started |

### Order and dependencies

```
1 → 2 → 3 → 5 → 6           (backend catalog; 4 can run after 2, in parallel with 3)
          ↘ 4 ↗
6 → 10 → 11 → 12            (orders, stock, reports)
3 → 7 (UI can start once category APIs exist) → 13 (needs 5, 6, 12)
8: write tests within each step.  9: before going live.
```

- Step 5 depends on 2 (model) and 3 (options must exist to attach them to variants).
- Step 6 depends on 2 (join table, indexes) and 4 (image URLs in read models).
- Step 10 must come before 12: reports need prices saved on order lines.
- Step 11 depends on 10 (orders reduce stock).
- Steps 7 and 13 need the endpoints from 3, 4, 5, 6 and 12.

---

## 3. Completed work

### Step 1: Security foundation ✅

**Changes**
- `Ecommerce.Api/Authorization/AuthorizationPolicies.cs`: policy name constant `AdminOnly`.
- `Ecommerce.Api/Authorization/AuthorizationExtension.cs`: `AddEcommerceAuthorization()`. `AdminOnly` requires an authenticated user with a role in `RoleEnum.AdministrativeRoles` (SuperAdmin, Admin).
- `Ecommerce.Api/Filters/DevelopmentOnlyAttribute.cs`: returns 404 outside Development. Applied to `SeederController`.
- `Ecommerce.Api/DependencyResolution/DependencyExtension.cs`: registers the policy and removes the duplicate `ValidationBehavior` registration (it is now only in the Application extension).
- Controllers:

| Endpoint | Access |
|---|---|
| Product, ProductItem, Category and Store writes; `auth/add-user`; `order/getOrderDetails` (all orders); `GET user/{guid}` | `AdminOnly` |
| Cart, CartItem (class level), `POST order`, `GET user/profile` | `[Authorize]` |
| Product and product-item GETs, store GET, login, register | Anonymous (the class-level `[Authorize]` on `ProductController` was removed) |
| Seeder | Development only |

**Acceptance (verified):** anonymous gets 401 on protected endpoints. Customer and Sales get 403 on admin endpoints. Admin and SuperAdmin get through. Anonymous catalog reads get through. The seeder returns 404 in Staging.

### Step 2: Catalog model fixes ✅

**Domain** (`Ecommerce.Domain/AggregatesModel/ProductAggregate/Entities/`)
- `Product.cs`:
  - `ProductCategories` (join entity) with `SetCategories(ids)` and a computed `CategoryIds`.
  - `AddProductItem` checks that the SKU is unique within the product (case ignored) and that the option combination is unique.
  - `UpdateProductItem(item, …)`, `ChangeProductItemOptions(item, optionIds)`.
  - `RemoveProductItem` clears image links to the variant first.
  - `Delete(userEmail, userId)` does a soft delete (`IsDeleted = true`, `IsActive = false`) and raises `ProductDeletedEvent`.
- `ProductCategory.cs` (new): composite key `(ProductId, CategoryId)`.
- `ProductConfirm.cs`: moved here from `ProductConfirmAggregate`. It is now a child of `ProductItem`.
- `ProductItem.cs`:
  - `ProductConfirms` collection, internal `SetOptions`, computed `InvarientOptionIds`.
  - `Image` is nullable, `Quantity >= 0` is allowed, and the SKU is trimmed.
  - `Create(image, sku, quantity, price, optionIds?)`.
- `ProductImage.cs`: adds `SortOrder`, `IsPrimary`, `AltText`, and an optional `ProductItemId`. `Create(image, sortOrder, isPrimary, altText, productItemId)`. `Image` holds a **storage key**, not a URL.
- `Events/ProductDeletedEvent.cs`: now an `INotification` with name, email, user and store.

**Shared:** `DomainException.cs` (new). `ExceptionHandlingMiddleware` maps it to a 400.

**Infrastructure**
- Configurations:
  - `ProductEntityConfiguration`: query filter `!IsDeleted`, index `(StoreId, IsActive, IsDeleted)`, description 4000, categories relationship.
  - `ProductCategoryEntityConfiguration` (new; foreign key to Category is Restrict).
  - `ProductItemEntityConfiguration`: unique SKU, `decimal(18,2)`, index `(ProductId, Price)`, options relationship with cascade.
  - `ProductConfirmEntityConfiguration`: unique `(ProductItemId, InvarientOptionId)`, foreign key to option is Restrict.
  - `ProductImageEntityConfiguration`: new columns, index `(ProductId, SortOrder)`, foreign key to variant is NoAction.
- `EcommerceDbContext`: `DbSet<ProductCategory>` plus `ApplyConfiguration`.
- `ProductRepository`:
  - `GetByGuidForUpdateAsync` (tracked).
  - A shared `WithAggregateChildren` helper (includes images, categories, items and options, as a split query).
  - `Delete` removed (soft delete only).
- Migration `Migrations/20261206150205_CatalogModelV2.cs`: creates `ProductCategories`, **copies the old CSV `CategoriesId` into it** (only valid IDs), then drops the column. `Down` rebuilds the CSV and fills null images before restoring NOT NULL.

**Application**
- `AddProductItemCommand`: image optional, quantity ≥ 0.
- `UpdateProductItemCommand` and `DeleteProductItemCommand`: new validators using `ExistAsync(productGuid, productItemGuid)`. Delete uses tracked loading, so the row is really removed.
- `DeleteProductCommand`: soft delete through `ICurrentUserService`.
- `ProductFeature/DomainEvents/ProductDeletedDomainEventHandler.cs` (new): writes an `EventLog` entry.
- Removed the unused `IProductConfirmRepository` and `ProductConfirmRepository` (stubs that threw `NotImplementedException`).

**Api:** `Models/ProductItemDto.cs` fixed: `ProductItemUpdateDto` mapped to the wrong command, so updates were broken; `Image` is now nullable.

**Database:** backup at `/var/opt/mssql/data/EcommerceDb_before_step2.bak`, inside the `sqlserver` Docker container (azure-sql-edge). Tested up, down and up on a restored copy, then applied to `EcommerceDb`. The 3 existing products and 3 items are intact.

**Acceptance (verified on the copy through the API):**
- A variant with no image and stock 0 is accepted (200).
- A duplicate SKU in one product is rejected (400, business rule). Negative stock is rejected (400).
- Updating a variant persists the new values.
- Deleting a variant removes the row.
- Deleting a product sets the soft-delete flags, writes an event log entry, and hides the product from GET and list results.

**Docs:** `CLAUDE.md` updated (tracked loading, soft delete, `DomainException`, authorization).

### Step 3: Category attributes API ✅

**Domain** (`Ecommerce.Domain/AggregatesModel/CategoryAggregate/Entities/`)
- `Category` is the only entry point. It has `AddSubCategory(name)` (which replaced the old `AddSubCategories(list)`, a method that cleared existing children), `Update(name)`, `Delete()` (soft: `IsDeleted = true`, `IsActive = false`), `AddInvarient`/`RenameInvarient`/`RemoveInvarient`, and `AddInvarientOption`/`RenameInvarientOption`/`RemoveInvarientOption`.
- The `Invarient` and `InvarientOption` methods and factories are `internal`, so every change goes through the root.
- Attribute names are unique per category and option values are unique per attribute. Comparison is case-insensitive and trimmed. A duplicate throws `DomainException`, which the API returns as a 400.
- Length constants: `Category.NameMaxLength`, `Invarient.NameMaxLength` and `InvarientOption.ValueMaxLength` (all 255). The configurations and validators both use them.
- Bug fixed: `Invarient`'s backing field was named `_invarientOption`, so EF did not find it and wrote through the read-only getter ("Collection is read-only" on the second option). It is now `_invarientOptions`.

**Infrastructure**
- `CategoryEntityConfiguration`: query filter `!IsDeleted`.
- `InvarientEntityConfiguration`: unique index `(CategoryId, Name)`.
- `InvarientOptionEntityConfiguration`: unique index `(InvarientId, Value)`. The database collation is `SQL_Latin1_General_CP1_CI_AS` (case-insensitive), the same as the domain check.
- `CategoryRepository.GetByGuidForUpdateAsync`: tracked, includes subcategories, attributes and options, split query. **All** category writes use it.
- New `ReadonlyCategoryRepository` (registered in DI): `ExistAsync`, `InvarientExistAsync`, `InvarientOptionExistAsync`, `HasSubCategoriesAsync`, `HasProductsAsync` (ignores soft-deleted products), `IsInvarientInUseAsync` and `IsOptionInUseAsync` (count variants of soft-deleted products too, because the Restrict FK still applies), and `GetAllWithInvarientsAsync`.
- Migration `20261206151630_CategoryAttributes`: swaps the two FK indexes for the unique composite ones. No data change.

**Application** (`Features/CategoryFeature/`)
- `Commands/`: `UpdateCategoryCommand`, `DeleteCategoryCommand`, `AddInvarientCommand`, `UpdateInvarientCommand`, `DeleteInvarientCommand`, `AddInvarientOptionCommand`, `UpdateInvarientOptionCommand`, `DeleteInvarientOptionCommand`.
  - Delete validators use `ClassLevelCascadeMode.Stop`, so the existence check short-circuits the in-use checks.
  - Deleting a category is blocked by subcategories or live products. Deleting an attribute is blocked if any of its options is in use. Deleting an option is blocked if it is in use.
- `Queries/GetCategoryTreeQuery`: loads every category once and builds the tree in memory. Categories are ordered by name; attributes and options in insertion order.
- `AddSubcategoryCommand` fixed. It used to call `AddAsync` on an existing category (re-insert) and had an empty validator. Now it validates, loads the category tracked and inserts only the children.
- `AddCategoryCommand`: name max length added.

**Api** (`CategoryController`, class prefix `api/Category`; DTOs in `Models/CategoryDto.cs`)

| Method and route | Access |
|---|---|
| `GET tree` | Anonymous |
| `PUT {categoryGuid}`, `DELETE {categoryGuid}` (204) | AdminOnly |
| `POST {categoryGuid}/invarients`, `PUT`/`DELETE {categoryGuid}/invarients/{invarientGuid}` | AdminOnly |
| `POST …/invarients/{invarientGuid}/options`, `PUT`/`DELETE …/options/{invarientOptionGuid}` | AdminOnly |

The existing `POST category` and `POST subCategory` routes are unchanged.

**Database:** backup at `/var/opt/mssql/data/EcommerceDb_before_step3.bak`. ⚠️ Because of a connection-string override mistake (see section 6), the migration was first applied, reverted and re-applied on `EcommerceDb` itself, and only then tested up, down and up on a restored copy. The change is index-only and the tables were empty, so no data was affected. `EcommerceDb` is at `CategoryAttributes`, with its 3 products and 3 items intact.

**Acceptance (verified through the API on a restored copy, 37 checks):**
- Clothing → T-Shirts, with Color (Red, Blue) and Size (S, M, L). The anonymous tree returns the nested structure.
- A duplicate attribute (`" color "`) or option (`RED`) gives 400. Renaming to an existing name gives 400.
- An option or attribute used by a variant gives 400 on delete. An unused one gives 204, and the rows are gone, options cascaded.
- Deleting a category with subcategories or live products gives 400. A category whose only product is soft-deleted can be deleted; the row gets `IsDeleted = 1` and disappears from the tree.
- Anonymous writes give 401, and Customer writes or deletes give 403.

### Fixes applied before step 4 (approved by the user on 2026-12-06) ✅

1. **Migrations respect `EnableMigration`.** `IHostExtension.MigrateDbContext` no longer calls `Database.Migrate()` itself; it only runs the callback with the retry policy, and `MigrationsExtension` migrates when the flag is true. Development has `EnableMigration: false`, so **local startup no longer migrates**: use `dotnet ef database update`.
   - Verified: the API started against a copy one migration behind, served requests, and the copy stayed at the old migration.
2. **Only a SuperAdmin may create Admin or SuperAdmin accounts.**
   - `RoleEnum.CanAssign(newRole)` (Domain): SuperAdmin may assign any role, Admin only Sales or Customer, other roles nothing.
   - The `AddUserCommand` validator is now fail-closed. Before, it was skipped when `UserId` was 0, and Admin could create Admin. An unknown `RoleId` now gives 400 (before, `FromValue` threw and the API returned 500).
   - `AuthController.AddUser` returns `ToProblemDetail()` when the result fails. Before, it read `response.Data` and returned 500 on Identity errors such as `DuplicateUserName`.
3. **Category names are unique among siblings** (case ignored).
   - `Category.AddSubCategory` checks the loaded siblings, which also catches duplicates within one request.
   - Validators check top-level names (`IsRootNameTakenAsync`) and renames (`IsSiblingNameTakenAsync`).
   - Migration `20261206153631_UniqueCategoryNames` adds the filtered unique index `(ParentCategoryId, Name) WHERE IsDeleted = 0`, which also covers roots (SQL Server treats NULLs as equal) and lets deleted names be reused. It replaces the plain FK index on `ParentCategoryId`; that is acceptable because categories are only soft-deleted.

**Database:** backup at `/var/opt/mssql/data/EcommerceDb_before_fixes.bak`. The migration was tested up, down and up on a restored copy (the connection string was guarded this time), then applied to `EcommerceDb`. The 3 products, 3 items and 7 users are intact.

**Acceptance (through the API on the copy):** 26 new checks pass.
- Admin → Admin or SuperAdmin gives 400; Admin → Sales or Customer gives 200; SuperAdmin → Admin or SuperAdmin gives 200; role 99 or 0 gives 400; Sales gives 403; anonymous gives 401.
- A duplicate root or sibling name gives 400, a duplicate within one request gives 400 and the whole request is rejected, the same name under another parent is allowed, and a deleted name can be reused.
- The step 3 regression scripts still pass.

---

## 4. Remaining steps (with acceptance criteria)

### Step 3: Category attributes API ✅ (see section 3)
**Goal:** admins can define attributes per category (Color, Size) and their options (Red, XL), and manage the category tree.

Tasks:
1. **Domain (`CategoryAggregate`)**
   - `Category`: `Update(name)`, `Delete()` (soft), `AddInvarient(name)` (unique name per category, case ignored), `RenameInvarient`, `RemoveInvarient`.
   - `Invarient`: `AddOption(value)` (unique per attribute), `RenameOption`, `RemoveOption`.
   - Throw `DomainException` on duplicates. Check whether `Category` needs a parameterless constructor for EF.
2. **Slices in `Ecommerce.Application/Features/CategoryFeature/`**
   - `Commands/`: `AddInvarientCommand`, `UpdateInvarientCommand`, `DeleteInvarientCommand`, `AddInvarientOptionCommand`, `UpdateInvarientOptionCommand`, `DeleteInvarientOptionCommand`, `UpdateCategoryCommand`, `DeleteCategoryCommand`.
   - `Queries/GetCategoryTreeQuery` returns nested categories with their attributes and options.
3. **Rules**
   - Deleting an option used by a `ProductConfirm` is blocked: validator check plus the Restrict foreign key.
   - Deleting a category with products attached (`ProductCategories`) or subcategories is blocked.
4. **Repository:** extend `ICategoryRepository` with tracked loading for removals, and add read checks to the read-only category repository (`ExistAsync`, `IsOptionInUseAsync`, `HasProductsAsync`).
5. **API:** extend `CategoryController` with `AdminOnly` on writes and an anonymous `GET` for the tree. Add DTOs in `Ecommerce.Api/Models/CategoryDto.cs`.
6. A migration if the schema changes (e.g. unique indexes on `(CategoryId, Name)` and `(InvarientId, Value)`). Back up, test on a copy, then apply.

**Acceptance:** create Clothing → T-Shirts. Add Color (Red, Blue) and Size (S, M, L). `GET` returns the tree with options. A duplicate attribute or option gives 400. Deleting an option in use gives 400. Customers get 403 on writes.

### Step 4: Image upload ⏭️ NEXT
- `Ecommerce.Application/Common/Services/IFileStorage.cs`:
  - `SaveAsync(Stream, extension, folder, ct)` returns a key
  - `DeleteAsync(key, ct)`
  - `GetPublicUrl(key)`
- `Ecommerce.Infrastructure/Services/LocalFileStorage.cs` plus `FileStorageSettings` (root path, base URL). Register it in DI. `app.UseStaticFiles` for the uploads folder.
- `POST product/{guid}/images` (multipart, AdminOnly). The controller turns `IFormFile` into stream DTOs, so Application never references `IFormFile`.
  - At most 10 files per request and 5 MB each, plus `[RequestSizeLimit]`.
  - JPEG, PNG and WebP only, **checked by magic bytes**. File names are generated by the server.
  - If saving to the database fails, delete the files just written.
- `DELETE product/{guid}/images/{imageGuid}` removes the file only after the commit. `PUT product/{guid}/images/order` reorders images and sets the primary one, using the `SetSortOrder` and `SetPrimary` domain methods that already exist.
- Read models map the key to a URL with `GetPublicUrl`.
- **Acceptance:** 3 uploads give 3 working URLs. A renamed `.exe` gives 400. A 6 MB file gives 400.

### Step 5: Product and variant write API
- `AddProductCommand` and `UpdateProductCommand` take `CategoryGuids`. Validate that they exist, then call `product.SetCategories`. Update must use tracked loading.
- `AddProductItemCommand` and `UpdateProductItemCommand` take `InvarientOptionGuids`. Validate that each option belongs to an attribute of one of the product's categories, with at most one option per attribute. Use `ChangeProductItemOptions`.
- **SKU unique across all products:** validator check against a read repository. Today a cross-product duplicate hits the unique index and returns a **500**.
- `BulkAddProductItemsCommand` (`POST product/{guid}/product-item/bulk`) creates the Color × Size grid in one transaction.
- `SetProductStatusCommand` (activate or deactivate) and `AdjustStockCommand`.
- Optimistic concurrency: base `Product` on `VersionedEntity` (rowversion). A conflict returns 409.
- **Acceptance:** a T-shirt with 6 variants in one call works. A duplicate Red/M gives 400. A duplicate SKU on another product gives 400, not 500. A stale update gives 409.

### Step 6: Catalog read API
- `GetAllProductQuery` takes `QueryModel` (search, sort, page) plus `CategoryGuid` (subcategories included), `MinPrice`/`MaxPrice`, `OptionGuids` and `IncludeInactive` (admins only).
  - `PageSize` is capped at 100. Sort columns come from a whitelist.
  - Returns `PagedResult<T>` built with an EF `Select` projection.
- `GetProductQuery` returns images (ordered, as URLs), categories, variants with options, and the attribute matrix.
- Single shop: resolve the store on the server.
- **Acceptance:** page 2, search, category and price filters each return the correct subset and total.

### Step 10: Order workflow and price snapshot
- `OrderItem` saves the product name, variant label ("Red / M"), SKU, unit price and line total at purchase time. `Order` stores its total.
- Status flow: Pending → Confirmed → Shipped → Delivered, or Cancelled. Domain methods enforce transitions, a customer can cancel only before Confirmed (`InvarientsDraft.md`), and status history is recorded.
- Admin: list (paged, filtered by status and date), detail, change status, note. Customer: "my orders".
- First check what `Order`, `OrderItem` and `CreateOrderCommand` already store.

### Step 11: Stock history and reservation
- `StockMovement(ProductItemId, Change, Reason[Sale|Restock|ManualAdjust|Return|Cancel], Reference, At, By)`. Every stock change goes through a `ProductItem` method that writes a movement.
- Placing an order reduces stock in the same transaction, with a rowversion on `ProductItem` against overselling. Cancelling restores stock. A low-stock threshold applies per variant.

### Step 12: Reports API
- A `ReportsAccess` policy for SuperAdmin, Admin and Sales.
- Queries: `GetSalesSummaryQuery`, `GetSalesOverTimeQuery` (day, week, month), `GetTopProductsQuery`, `GetLowStockQuery`, `GetOrderStatusBreakdownQuery`.
  - SQL aggregation with no aggregates in memory. Times are UTC, and the client sends a timezone offset. Cancelled orders are excluded.
- Streamed CSV export of orders and sales for a date range.

### Step 7: Admin panel UI (`../ECommerce-Frontend`)
- **Auth:** a zustand `auth-store` (token and role). An axios interceptor in `src/services/api-client.ts` handles 401 and 403. `<RequireRole>` guards `/admin/*` in `src/app/router.tsx`.
- **Pages** under `src/features/admin/`:
  - Dashboard
  - Categories (tree, attributes and options)
  - Products list (search, filter, status toggle)
  - Product editor with tabs: details and categories, images (drag-drop, reorder, primary), variants (generate the option grid, edit SKU, price and stock), status
  - Orders
- Use the installed libraries and shadcn components (`npx shadcn add table dialog tabs form input select`).
- Configure CORS on the API for the frontend origin.
- **Acceptance:** the full admin flow works in the browser, a Customer is redirected away from `/admin`, and a deactivated product disappears from the storefront.

### Step 13: Dashboard and usability
- Dashboard: KPI tiles, sales chart (adds one chart library), top products, low stock, status breakdown, CSV export.
- Duplicate a product. Bulk activate, deactivate and price change. Draft or published state.
- Sales role: can read orders and reports and change order status, but not edit the catalog.
- Sale price with start and end dates on `ProductItem`.
- Storefront: search suggestions, "my orders" page, saved addresses (the `Address` value object exists).

### Step 8: Tests
- `Ecommerce.Test`: xUnit, FluentAssertions or Shouldly, `Microsoft.AspNetCore.Mvc.Testing`, Testcontainers.MsSql.
- **Domain unit tests:** duplicate variant combination, duplicate SKU, stock ≥ 0, soft delete, option and category rules.
- **Integration tests:** authorization matrix, upload validation, paging and filters, concurrency 409. Use a fake `IFileStorage`.
- Commands: `dotnet test`, or one test with `dotnet test --filter "FullyQualifiedName~<TestName>"`.

### Step 9: Production readiness
- Secrets: user-secrets locally, environment variables or Key Vault in production. A least-privilege SQL login instead of `sa`. **Generate a new JWT signing key** (the current one is committed to source control).
- A safe way to create the first admin in production (the seeder is Development-only and uses a weak password).
- HTTPS and HSTS, refresh tokens or short token lifetimes, `AddRateLimiter` on `auth/*` and uploads.
- Health checks, OpenTelemetry tracing, Docker Compose, CI.
- Cloud image storage and a CDN; optionally thumbnails (check the ImageSharp license first).

### Later (not scheduled)
Reviews, wishlist, coupons, email notifications, abandoned carts, slugs, PDF invoices, returns and refunds, shop settings page, activity log page, backups.

---

## 5. Known issues found (not yet fixed)

| Issue | Where | Planned fix |
|---|---|---|
| If SQL Server is down, startup retries for about 6 minutes (the seeder still runs with the retry policy) | `Ecommerce.Shared/Extension/IHostExtension.cs` | Step 9 (health checks) |
| `UserName` is built as `FirstName + LastName`, so two users with the same name cannot both be created (`DuplicateUserName`, now a 400 on `add-user`) | `AppUser` constructor | **Ask the user:** use the email as the username? That affects login and existing users. |
| A SKU duplicated **across** products returns 500 (database unique index) instead of 400 | `AddProductItemCommand` / `UpdateProductItemCommand` | Step 5 validator |
| The seeder creates `superadmin@gmail.com` with the password `superadmin` | `Ecommerce.Infrastructure/Repository/SeederRepository.cs` | Step 9 |
| Secrets and the `sa` password are in `appsettings.Development.json` | `Ecommerce.Api/appsettings.Development.json` | Step 9 |
| `GetAllProduct` takes `storeId` from the client | `ProductController.GetAllProduct` | Step 6 |
| Check-then-act races: two concurrent duplicate attribute/option adds, or an option deleted while a variant starts using it, hit the unique index or Restrict FK and return 500 instead of 400 | Category commands | Map `DbUpdateException` for unique and FK violations to 400/409 in the middleware (step 9) |
| Delete endpoints still send 204 when the command result is a failure (all failures today are exceptions, so this does not happen yet) | `CategoryController`, `ProductItemController` | Revisit if handlers start returning `BaseResult.Failure` |

---

## 6. Development environment notes

- SQL Server: the Docker container `sqlserver` (`mcr.microsoft.com/azure-sql-edge`) on `localhost:1433`. Docker Desktop must be running. `sqlcmd` is not installed; use a small `Microsoft.Data.SqlClient` script, or `dotnet ef`.
- Run the API with `dotnet run --project Ecommerce.Api` (http://localhost:5198, Swagger at `/swagger`).
- Migrations: `dotnet ef migrations add <Name> --project Ecommerce.Infrastructure --startup-project Ecommerce.Api`. The latest applied migration is `20261206153631_UniqueCategoryNames`. **Startup does not migrate in Development** (`EnableMigration: false`).
- **Testing a migration on a copy:** the dev connection string is written `Database = EcommerceDb` (spaces around `=`), so a regex such as `Database=` does not match. Build the copy's connection string with `SqlConnectionStringBuilder`, or assert that the new string differs, before running `dotnet ef database update --connection`. Restore the copy with `RESTORE DATABASE … WITH MOVE 'EcommerceDb' TO …, MOVE 'EcommerceDb_log' TO …`.
- To run the API against a copy, set `ConnectionStrings__EcommerceDbContext` and `ASPNETCORE_URLS=http://localhost:5299`. Startup migrates the copy automatically.
- Test data in `EcommerceDb`: 3 products (none deleted; the step 2 and 3 tests ran on throwaway copies), 3 product items, 7 users (users 1–2 SuperAdmin, 3–7 Admin; user 7 is in store 10; **no Customer user**), stores 1, 6 and 10, no categories yet.
- Ad-hoc auth testing: sign an HS256 JWT with the dev `JWT:*` settings, using claims `nameid`, `email` and `role`. Handlers look users up by email, so use a real user.

---

## 7. Next Steps (exact tasks)

1. **Ask the user** whether `AppUser.UserName` should become the email (see known issues). Otherwise start step 4.
2. **Step 4, Application:** add `Common/Services/IFileStorage.cs` (`SaveAsync(Stream, extension, folder, ct)` returning a key, `DeleteAsync(key, ct)`, `GetPublicUrl(key)`) and an image-content checker (magic bytes for JPEG, PNG and WebP). Read `ProductImage.cs` and `Product`'s image methods (`SetSortOrder`, `SetPrimary`) first.
3. **Step 4, Infrastructure:** add `Services/LocalFileStorage.cs` and `FileStorageSettings` (root path, base URL, bound from `appsettings.Development.json`), register them in DI, and serve the uploads folder with `UseStaticFiles` in `Program.cs`.
4. **Step 4, slices:** `UploadProductImagesCommand` (the controller turns `IFormFile` into stream DTOs; at most 10 files of 5 MB each, server-generated names; delete the written files if the save fails), `DeleteProductImageCommand` (delete the file after commit), and `ReorderProductImagesCommand`. Map image keys to URLs in the read models.
5. **Step 4, API:** `POST product/{guid}/images` (multipart, `[RequestSizeLimit]`), `DELETE product/{guid}/images/{imageGuid}`, `PUT product/{guid}/images/order`, all AdminOnly.
6. **Step 4, verify** on a restored copy: 3 uploads give 3 working URLs, a renamed `.exe` gives 400, a 6 MB file gives 400. Then update this file.
