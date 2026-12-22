# WellBeing Pharmacy

A full-stack online pharmacy e-commerce web application developed using ASP.NET Core MVC 10, C#, Entity Framework Core, and Microsoft SQL Server.

The application provides an online shopping experience for customers and a management dashboard for administrators. It includes product management, shopping cart functionality, checkout, order management, inventory tracking, customer profiles, and product reviews.

## Project Overview

**Project Name:** WellBeing Pharmacy  
**Project Type:** E-Commerce Web Application  
**Framework:** ASP.NET Core MVC 10  
**Database:** Microsoft SQL Server  
**Architecture:** Model-View-Controller (MVC)

## Features

### 1. User Authentication and Authorization
- Customer registration and login.
- Secure authentication using ASP.NET Core Identity.
- Role-based authorization for Admin and Customer.
- Admin and Customer roles.

### 2. Product Management
- Add, edit, and delete products.
- Upload product images.
- Manage product prices and stock quantities.
- Organize products into categories.

### 3. Product Browsing
- Browse available pharmacy products.
- Search products.
- Filter and sort product listings.
- View individual product details.

### 4. Shopping Cart
- Add products to the cart.
- Update product quantities.
- Remove products from the cart.
- Validate stock availability.

### 5. Checkout and Orders
- Customer checkout.
- Cash on Delivery payment option.
- Automatic order creation.
- Order item records.
- Stock reduction after successful order placement.
- Order history and order details.

### 6. Customer Profile Management
- Manage customer profile information.
- Add and manage delivery addresses.
- View personal order history.

### 7. Reviews and Ratings
- Customers can submit product reviews.
- Prevent duplicate reviews by the same customer for a product.
- Admin approval and rejection of reviews.
- Admin review moderation.

### 8. Admin Dashboard
- View important store statistics.
- Monitor recent orders.
- Manage customer orders.
- Update order and payment statuses.
- Manage inventory.
- Generate sales reports.

### 9. Sales Reports
- Date-based sales reporting.
- Revenue calculation.
- Average order value reporting.

## Technology Stack

| Technology | Purpose |
|---|---|
| C# | Backend programming |
| ASP.NET Core MVC 10 | Web application framework |
| Entity Framework Core | ORM and database operations |
| Microsoft SQL Server | Database |
| ASP.NET Core Identity | Authentication and authorization |
| HTML5 | Page structure |
| CSS3 | Styling |
| JavaScript | Client-side functionality |
| Bootstrap | Responsive UI |
| Git | Version control |
| GitHub | Source code hosting |
| Docker | Containerization |
| GitHub Actions | CI automation |
| xUnit | Automated unit testing |

## Project Structure

```text
WellBeingPharmacy/
│
├── .github/
│   └── workflows/
│       └── dotnet.yml
│
├── Controllers/
│   ├── AccountController.cs
│   ├── AdminDashboardController.cs
│   ├── AdminOrdersController.cs
│   ├── AdminReviewsController.cs
│   ├── CartController.cs
│   ├── CategoriesController.cs
│   ├── CheckoutController.cs
│   ├── HomeController.cs
│   ├── InventoryController.cs
│   ├── OrdersController.cs
│   ├── ProductsController.cs
│   ├── ProfileController.cs
│   ├── ReviewsController.cs
│   ├── SalesReportsController.cs
│   └── ShopController.cs
│
├── Data/
│   └── ApplicationDbContext.cs
│
├── Migrations/
│   ├── InitialCreate
│   ├── AddIdentity
│   ├── AddOrderTables
│   ├── AddCustomerProfileAndAddress
│   ├── AddProductReviews
│   └── ApplicationDbContextModelSnapshot.cs
│
├── Models/
│   ├── CartItem.cs
│   ├── Category.cs
│   ├── CustomerAddress.cs
│   ├── CustomerProfile.cs
│   ├── ErrorViewModel.cs
│   ├── Order.cs
│   ├── OrderItem.cs
│   ├── Product.cs
│   └── Review.cs
│
├── ViewModels/
│   ├── AdminDashboardViewModel.cs
│   └── SalesReportViewModel.cs
│
├── Views/
│
├── wwwroot/
│   └── images/
│
├── WellBeingPharmacy.Tests/
│   ├── UnitTest1.cs
│   └── WellBeingPharmacy.Tests.csproj
│
├── .dockerignore
├── .gitignore
├── Dockerfile
├── Program.cs
├── WellBeingPharmacy.csproj
└── README.md
```

## Database Configuration

The application uses Microsoft SQL Server with Entity Framework Core Code-First.

Database name:

```text
WellBeingPharmacyDB
```

The database context is located at:

```text
Data/ApplicationDbContext.cs
```

### Database Migrations

The project includes the following migrations:

1. InitialCreate
2. AddIdentity
3. AddOrderTables
4. AddCustomerProfileAndAddress
5. AddProductReviews

To apply migrations, run:

```powershell
dotnet ef database update
```

Make sure your SQL Server instance is running and the connection string is correctly configured in `appsettings.json`.

## Installation and Setup

### Prerequisites

- .NET 10 SDK
- Microsoft SQL Server
- Visual Studio or Visual Studio Code
- Git
- Entity Framework Core CLI

### Step 1: Clone the Repository

```powershell
git clone https://github.com/Bug-Hunter-Bilal/WellBeingPharmacy.git
```

### Step 2: Open the Project

```powershell
cd WellBeingPharmacy
```

### Step 3: Configure the Database

Open `appsettings.json` and configure the SQL Server connection string according to your local SQL Server instance.

Do not publish passwords or other sensitive credentials to GitHub.

### Step 4: Restore Dependencies

```powershell
dotnet restore
```

### Step 5: Apply Database Migrations

```powershell
dotnet ef database update
```

### Step 6: Run the Application

```powershell
dotnet run
```

Open the local URL displayed in the terminal.

## Docker Implementation

The application has been containerized using Docker.

The Dockerfile uses a multi-stage build:

1. .NET SDK image to restore, build, and publish the application.
2. ASP.NET Core runtime image to execute the published application.

### Build Docker Image

```powershell
docker build -t wellbeing-pharmacy .
```

### Run Docker Container

```powershell
docker run -d -p 8080:8080 --name wellbeing-pharmacy-container wellbeing-pharmacy
```

Configure the container's SQL Server connection using the appropriate environment configuration before running it.

The containerized application is accessed at:

```text
http://localhost:8080
```

**Note:** The application container requires access to a configured SQL Server database.

## Automated Testing

The project includes an xUnit testing project:

```text
WellBeingPharmacy.Tests
```

The automated tests validate Product model data annotations.

### Test Cases

| Test Case | Expected Result |
|---|---|
| Valid product | Pass |
| Empty product name | Fail validation |
| Negative product price | Fail validation |
| Price above maximum | Fail validation |
| Negative stock quantity | Fail validation |
| Stock above maximum | Fail validation |

### Run Tests

```powershell
dotnet test .\WellBeingPharmacy.Tests\WellBeingPharmacy.Tests.csproj
```

**Latest test result:**

- Total tests: 6
- Passed: 6
- Failed: 0
- Skipped: 0

## GitHub Actions – Continuous Integration

GitHub Actions is configured to automatically build and test the application.

Workflow location:

```text
.github/workflows/dotnet.yml
```

The workflow runs when code is pushed to the `main` branch or a pull request targets `main`.

### CI Pipeline Steps

1. Checkout repository.
2. Install .NET 10 SDK.
3. Restore dependencies.
4. Build the ASP.NET Core application.
5. Run automated xUnit tests.

The workflow has been successfully executed on GitHub.

## Deployment Information

Docker containerization and GitHub Actions CI automation are implemented and tested.

**Azure deployment:** Excluded from the project requirements by the course instructor because an Azure subscription or university-provided student account may not be readily available.

## Screenshots

Add screenshots of the following application pages before final submission:

1. Homepage
2. Shop / Product Listing
3. Product Details
4. Shopping Cart
5. Checkout
6. Customer Login and Registration
7. Customer Profile
8. My Orders
9. Admin Dashboard
10. Product Management
11. Inventory Management
12. Sales Reports
13. Docker Application Running
14. GitHub Actions Successful Workflow
15. Automated Test Results

## GitHub Repository

Source Code:

https://github.com/Bug-Hunter-Bilal/WellBeingPharmacy

## Developer

**Project:** WellBeing Pharmacy  
**GitHub:** [Bug-Hunter-Bilal](https://github.com/Bug-Hunter-Bilal)

---

Developed as a university semester project using ASP.NET Core MVC, C#, SQL Server, Entity Framework Core, Docker, and GitHub Actions.