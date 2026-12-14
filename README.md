# Online Marketplace

An electronics marketplace storefront built with ASP.NET Web Forms and C#, with a WCF product service behind the shopping math. Members browse, search, and build a cart. Staff get an inventory dashboard. Account creation is guarded by a custom image captcha.

Live demo: https://pokanoise.github.io/Online-Marketplace/

The demo is a static version of the storefront interface with the same products and cart math. The full application runs in Visual Studio.

## Features

### Storefront

- Product catalog with images, prices, and stock
- Search by name and filter by category
- Quantity selection and add to cart
- Session shopping cart with remove and clear
- Checkout summary
  - Subtotal
  - 10% member discount
  - 8% tax
  - Shipping by ZIP code and weight
- Place order flow that checks stock and reduces inventory

### Accounts

- Member registration with a custom image captcha
- Password strength checking through a WCF service
- SHA-256 password hashing
- Member and staff login with role-based pages
- Change password page

### Staff dashboard

- Inventory table with stock levels
- Low-stock alerts
- Revenue, shipping, and discount calculator testers

### Services

- Product service, WCF
  - Calculate totals with tax
  - Apply member discount
  - Check inventory
  - Shipping cost by ZIP and weight
  - Product price lookup
- Password strength service, WCF
- Word count service, WCF, used for the feedback form

## How checkout works

Checkout is a simulation. Place Order validates stock, reduces inventory, clears the cart, and shows a confirmation. There is no payment step and no order database, so no real transaction is processed. The work shown here is the storefront, cart, inventory, and service layer around that flow.

## Team and contributions

Built by Isaiah Thomas, Adrian Hernandez, and Mark Loffman.

Isaiah Thomas:

- Store code: product, cart, and inventory and stock classes in C#
- ProductService: WCF service for totals with tax, member discount, inventory checks, shipping cost, and price lookup
- Member page: storefront with catalog, search and category filter, session cart, checkout summary, and order placement
- Staff page: inventory dashboard with stock levels, low-stock alerts, and revenue, shipping, and discount calculator testers
- Image captcha: custom user control that generates the captcha image and validates the entered code on registration
- Cookie authentication: sign in cookie storing username and role, guarding the member and staff pages, with logout clearing it

Adrian Hernandez:

- Password strength service: evaluates password strength by length, diversity, and character categories, returning a rating
- PasswordSecurity library: SHA-256 password hashing and verification
- Login page: member and staff sign in with role selection, validated against the XML account files
- XML credential storage for member and staff accounts, with passwords stored as SHA-256 hashes
- Change password page: verifies the current password, enforces the strength rules, and updates the stored hash

Mark Loffman:

- Member registration page: sign up with password strength checking, image captcha verification, and hashed password storage
- Word count service: counts word frequency in feedback text and returns the sorted counts
- Global.asax event handlers: application start time, session and request counters, word count call counter, and member profile count

Everything else, including the main page, was collaboration among all three of us.

## Running it

Requires Visual Studio 2022 on Windows.

1. Open `Online-Marketplace.sln`.
2. Set the Marketplace project as the startup project.
3. Run it. Register a member account, or use the demo accounts in `Marketplace/App_Data`.

The password strength and word count features call external WCF endpoints. If those endpoints are offline, those two checks will not respond, but the storefront, cart, and staff pages run locally.

## Tech

- C# and ASP.NET Web Forms on .NET Framework 4.7.2
- WCF services
- Session-based shopping cart
- XML account storage with SHA-256 password hashing
- HTML and CSS
