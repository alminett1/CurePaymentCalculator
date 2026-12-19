# Cure Payment Calculator

An ASP.NET Core web app that tracks prevailing wage underpayments and calculates the cure payment owed to each employee: the underpayment plus interest from payday to the cure payment date.

All employees and pay stubs in this project are made up.

## Login Credentials

| Username | Password |
|----------|----------|
| admin    | Password123 |

## Technologies

- ASP.NET Core (.NET 9) with MVC, Razor Pages and a Web API
- Entity Framework Core 9 with SQLite
- Cookie authentication
- Bootstrap
- Visual Studio 2022

## How to Run

1. **Clone the repository**
   ```
   git clone https://github.com/alminett1/CurePaymentCalculator.git
   cd CurePaymentCalculator
   ```

2. **Install the EF Core tool** (one time only)
   ```
   dotnet tool install --global dotnet-ef --version 9.*
   ```

3. **Create or update the database**
   ```
   dotnet ef database update
   ```

4. **Run the app**
   ```
   dotnet run
   ```

5. Open the address shown in the console (for example, `http://localhost:5100`) and log in.

## Features

- **Login and admin area:** Cases, Dashboard and Admin require a login. The password is stored as a SHA-256 hash in `Data/users.json`. The Admin page totals cure payments by employee.
- **CRUD:** Create, view, edit and delete underpayment cases, saved in SQLite (`Data/cure.db`).
- **Interest calculation:** Compounds daily and changes rates when the quarterly federal rate changes.
- **Pay stub upload:** Accepts `.jpg` and `.png` files under 2 MB, saved in `wwwroot/uploads` with a unique name.
- **API:** Returns the cases as JSON, including the interest and cure payment.
- **Dashboard:** A Razor Page that calls the API with JavaScript.
- **Request log:** Every request is written to `logs/app.log`.
- **Usability:** Validation messages on forms, labels on every field, descriptive titles and headings, and keyboard navigation.

## How the Interest Is Calculated

1. Underpayment = (required rate - paid rate) x hours worked
2. Annual interest rate = federal short-term rate + 6%
3. Interest compounds daily, starting the day after payday and ending on the cure payment date
4. Cure payment = underpayment + interest

**Example:** An employee is paid $43.00 instead of $45.50 for 80 hours, so the underpayment is $200.00. At 10% for 90 days, the interest is $4.99 and the cure payment is **$204.99**.

The federal short-term rates come from the [IRS quarterly interest rates](https://www.irs.gov/payments/quarterly-interest-rates) and are stored in `appsettings.json`. New rates need to be added there each quarter.

## Configuration

Settings are in the `SiteOptions` section of `appsettings.json`:

| Setting | Purpose |
|---------|---------|
| `SiteName` | Name shown in the header, page titles and footer |
| `ShowInterestBreakdown` | Feature flag: shows or hides the interest breakdown on the Case Details page |
| `AddedPercent` | Percent added to the federal short-term rate |
| `FederalRates` | Federal short-term rates and the date each one started |

## Endpoints

| Route | Description |
|-------|-------------|
| `/Cases` | List of cases (MVC) |
| `/Dashboard` | Case count and totals (Razor Page) |
| `/Admin` | Totals by employee (Razor Page) |
| `GET /api/cases` | All cases as JSON (login required) |
| `GET /api/cases/{id}` | One case as JSON, or 404 if not found (login required) |
| `GET /health` | App status and version as JSON |

## Project Structure

| Path | Purpose |
|------|---------|
| `Models/` | `CureCase` and `User` |
| `Data/` | `CureDbContext`, the SQLite database and `users.json` |
| `Controllers/CasesController.cs` | CRUD pages |
| `Controllers/CasesApiController.cs` | API endpoints |
| `Views/cases/` | Views for the CRUD pages |
| `Pages/` | Login, Logout, Admin and Dashboard |
| `Services/InterestCalculator.cs` | Interest and cure payment calculation |
| `Services/ImageService.cs` | Checks, saves and deletes pay stub images |
| `Middleware/RequestLoggingMiddleware.cs` | Writes the request log |
| `Options/SiteOptions.cs` | Settings from `appsettings.json` |

## Screenshots

### Login Error
![Login page showing an invalid username or password message](screenshots/login-error.png)

### Cases
![List of underpayment cases](screenshots/cases.png)

### Case Details with Interest Breakdown and Pay Stub
![Case details with the interest breakdown and pay stub image](screenshots/details.png)

### Feature Flag Off
The same page with `ShowInterestBreakdown` set to `false`.

![Case details without the interest breakdown](screenshots/flag-off.png)

### Form Validation
![New Case form showing required field messages](screenshots/validation.png)

### Upload Validation
![Edit form showing that only jpg and png files are allowed](screenshots/upload-error.png)

### Admin Area
![Admin page with cure payments by employee](screenshots/admin.png)

### Dashboard
![Dashboard with total cases and cure payments](screenshots/dashboard.png)

### API: `/api/cases`
![JSON returned by the API](screenshots/api.png)

### Health: `/health`
![JSON returned by the health endpoint](screenshots/health.png)

### Request Log
![Request log entries in logs/app.log](screenshots/log.png)
