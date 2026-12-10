# ITI_MVC

An ASP.NET Core MVC web application built as a team graduation project at ITI (Information Technology Institute). It is the backend of an online store: the data model for products, categories and orders, a shopping cart service, a customer management area, and a full account system on ASP.NET Core Identity.

This copy is taken from the `youmna` branch of the original team repository, [ziadelsayed239/FinalProject_ITI_MVC](https://github.com/ziadelsayed239/FinalProject_ITI_MVC).

## What works today

**Accounts**
- Register with username, email, password, phone number and address. On success the user is signed in and added to the `Customer` role.
- Log in with either username or email, with a remember-me option.
- Sign out.
- Profile page showing the signed-in user's username, email, phone number and address.
- `GET /Account/IsUserExists?username=...` returns JSON `true` or `false`, for a live username availability check on a signup form.

**Customer management** (pages under `/Customer`)
- `/Customer` lists every user in the `Customer` role in a table, with a search box that filters by username or email.
- `/Customer/Details/{id}` shows one customer's username, email, phone number and address.
- `/Customer/Edit/{id}` edits those four fields and saves the changes.
- `/Customer/Delete/{id}` asks for confirmation and then deletes the customer.

The whole `/Customer` area requires the `Admin` role, and the controller enforces it with `[Authorize(Roles = StaticDetails.Role_Admin)]`. A normal customer account gets redirected to `/Account/AccessDenied`. To see the module, fill in the `SeedAdmin` section of `appsettings.json` before the first run (see [Seed admin](#seed-admin)), then sign in with that account and open `/Customer`.

**Database and startup**
- On startup the app applies any pending EF Core migrations, then creates the `Customer` and `Admin` roles if they are missing.
- If an admin account is configured in `appsettings.json`, it is created on first run. See [Seed admin](#seed-admin).
- Cookie authentication is configured with `/Account/Login` as the login path and `/Account/AccessDenied` as the access denied path.
- Every response is sent with no-cache headers.

## What is modelled but not exposed yet

- `Product`, `Category`, `ProductImage`, `OrderHeader` and `OrderDetail` have entities and tables in the initial migration, but this branch has no controllers or views for them yet.
- `ShoppingCartService` (add to cart, remove, list, total) is implemented and registered in dependency injection, but this branch has no cart controller or view yet.

## Tech stack

| Layer | Choice |
| --- | --- |
| Framework | ASP.NET Core MVC on .NET 8 (`net8.0`, nullable reference types on, implicit usings on) |
| Authentication | ASP.NET Core Identity, `Microsoft.AspNetCore.Identity.EntityFrameworkCore` 8.0.0 |
| Data access | EF Core 8.0.0 with `Microsoft.EntityFrameworkCore.SqlServer` 8.0.0, SQL Server |
| Tooling | `Microsoft.EntityFrameworkCore.Tools` 8.0.0, `Microsoft.VisualStudio.Web.CodeGeneration.Design` 8.0.7 |
| Front end | Razor views, Bootstrap 5.1.0 and jQuery 3.6.0 (both vendored in `wwwroot/lib`) |

## Project layout

```
ITI_MVC_WebApp.sln
ITI_MVC/
  Controllers/          AccountController, CustomerController, HomeController
  Models/               ApplicationUser, Role, Category, Product, ProductImage,
                        ShoppingCart, OrderHeader, OrderDetail, ErrorViewModel
  ViewModels/           AccountViewModel, LoginViewModel
  Data/                 ApplicationDbContext (IdentityDbContext)
  Repository/           IRepository<T> and Repository<T>
  Services/             IShoppingCartService and ShoppingCartService
  DatabaseInitializer/  IDbInitializer and DbInitializer (migrate and seed)
  Utility/              StaticDetails (role name constants)
  Migrations/           initial migration
  Views/                Razor views for Home, Account, Customer and the shared layout
  wwwroot/              Bootstrap, jQuery, site CSS and JS
  Program.cs            composition root: DI, Identity, EF Core, request pipeline
```

## How the pieces fit

**Repository pattern.** `Repository/IRepository/IRepository.cs` defines a generic `IRepository<T>` with `GetAll`, `Get`, `Add`, `Remove` and `RemoveRange`. `Repository/Repository.cs` implements it over a `DbSet<T>` and supports eager loading through a comma separated `includeProperties` string. It is registered as an open generic in `Program.cs` with `AddScoped(typeof(IRepository<>), typeof(Repository<>))`, so any entity can be injected as `IRepository<Entity>`.

**Services.** `ShoppingCartService` depends on `IRepository<ShoppingCart>` instead of using the `DbContext` directly, which is the point of the repository layer. It is registered as `IShoppingCartService` in `Program.cs`.

**ViewModels.** `AccountViewModel` and `LoginViewModel` keep the account forms separate from the Identity entities. `AccountViewModel` carries the registration fields with their validation attributes, and the profile page reuses it.

**Identity.** `ApplicationUser` extends `IdentityUser` with an `Address` property, and `Role` extends `IdentityRole`. `ApplicationDbContext` derives from `IdentityDbContext<ApplicationUser, Role, string>`. `AddIdentity` is configured with `SignIn.RequireConfirmedAccount = false`, so a new account can sign in straight away.

**EF Core migrations.** `Migrations/20250623171002_init.cs` creates the ASP.NET Identity tables plus `Categories`, `Products`, `ProductImages`, `OrderHeaders`, `OrderDetails` and `shoppingCarts`.

**DbInitializer.** `Program.cs` resolves `IDbInitializer` in a scope after the app is built and calls `Initialize()`, which applies pending migrations, creates the `Customer` and `Admin` roles, and creates a seed admin account when one is configured.

**Two ways of reading data.** Most of the customer actions go through `IRepository<ApplicationUser>`, but the list query in `CustomerController.Index` uses `ApplicationDbContext` directly, because it has to go through Identity's `Roles` and `UserRoles` tables to select only users in the `Customer` role.

## Run it locally

### Prerequisites
- .NET 8 SDK
- SQL Server reachable from your machine (LocalDB, Express, Developer or full)

### 1. Set the connection string

`ITI_MVC/appsettings.json` ships with a placeholder:

```json
"ConnectionStrings": {
  "cs": "Server=YOUR_SERVER_NAME;Database=YOUR_DATABASE_NAME;Trusted_Connection=True;TrustServerCertificate=True;MultipleActiveResultSets=True"
}
```

Replace `YOUR_SERVER_NAME` and `YOUR_DATABASE_NAME`. Common values for `YOUR_SERVER_NAME`:

- LocalDB, which ships with Visual Studio: `(localdb)\MSSQLLocalDB`
- A default SQL Server Express instance: `.\SQLEXPRESS`

If you connect with a SQL login instead of Windows authentication, remove `Trusted_Connection=True` and add `User Id=...;Password=...` instead. The database is created by the migration, so `YOUR_DATABASE_NAME` does not need to exist yet.

The project has a `UserSecretsId`, so you can also keep the connection string out of the file entirely:

```bash
cd ITI_MVC
dotnet user-secrets set "ConnectionStrings:cs" "Server=YOUR_SERVER_NAME;Database=YOUR_DATABASE_NAME;Trusted_Connection=True;TrustServerCertificate=True"
```

### 2. Restore and run

```bash
cd ITI_MVC
dotnet restore
dotnet run
```

Open the URL printed in the console. With the `https` launch profile in `Properties/launchSettings.json` that is `https://localhost:7259`, or `http://localhost:5244` with the `http` profile.

The app applies migrations at startup, so there is no separate database step. To run it yourself:

```bash
dotnet ef database update
```

### Seed admin

Optional. To have an admin account created on first run, fill in the `SeedAdmin` section of `ITI_MVC/appsettings.json`:

```json
"SeedAdmin": {
  "Email": "admin@example.com",
  "Password": "ChooseAStrongPassword1!",
  "UserName": "admin",
  "PhoneNumber": "",
  "Address": ""
}
```

If `Email` or `Password` is empty, no admin is created. Keep real credentials out of the repository: put them in `appsettings.Development.json` or in user secrets and uncomment the matching line in `.gitignore` if you use the first option.

### Adding a migration

```bash
dotnet ef migrations add YourMigrationName
dotnet ef database update
```

## Team project

This is a graduation project built by a team at ITI, not solo work. The original repository, with the full commit history and the other team branches, is here: https://github.com/ziadelsayed239/FinalProject_ITI_MVC

This copy is taken from the `youmna` branch, my working branch. The project was built during the ITI program in 2025 and is published here as a single commit.

## My contribution

I built the customer management module:

- `Controllers/CustomerController.cs`: lists the users in the `Customer` role, filters that list by username or email, and handles view, edit and delete for a single customer.
- `Views/Customer/`: the four pages behind it, `Index` with the search box, `Details`, `Edit` and `Delete`.
- The list query reads Identity's `Roles` and `UserRoles` tables to select only customers, while the single-customer actions go through the generic `IRepository<ApplicationUser>`.

The rest of the application was built by the other team members. The original repository linked above has the full history.
