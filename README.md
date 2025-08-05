# StoreManager

A simple ASP.NET Core (.NET 9) Razor Pages project for managing products, categories, and users in a store-like environment.

---

## Project Structure & File Details

### 1. **Controllers**

#### `UserController.cs`
Handles all user-related actions:
- **Index**: Lists all users.
- **Details(int? id)**: Shows details for a specific user.
- **Create (GET/POST)**: Displays and processes the form to add a new user.
- **Edit (GET/POST)**: Displays and processes the form to edit an existing user.
- **Delete (GET/POST)**: Displays confirmation and processes deletion of a user.
- **Register (GET/POST)**: Handles user registration.
- **Login (GET/POST)**: Handles user authentication and sets authentication cookies.
- **Logout**: Signs out the user.

### 2. **Views**

#### Shared Layout
- **`Views/Shared/_Layout.cshtml`**  
  Main layout for all pages.  
  - Shows a sidebar with navigation links for Products, Categories, Users, and Logout (only when authenticated and not on Login/Register).
  - Highlights the active link based on the current controller/action.
  - Contains a top navbar and a main content area.

#### User Views (`Views/User/`)
- **Index.cshtml**: Lists all users in a table with actions for Details, Edit, and Delete.
- **Create.cshtml**: Form to add a new user.
- **Edit.cshtml**: Form to edit an existing user.
- **Details.cshtml**: Shows user details.
- **Delete.cshtml**: Confirms and processes user deletion.
- **Register.cshtml**: User registration form.
- **Login.cshtml**: User login form.

#### Product Views (`Views/Product/`)
- **Index.cshtml**: Lists all products with image, title, price, quantity, category, and actions.
- **Create/Edit/Details/Delete.cshtml**: Standard CRUD forms and views for products.

#### Category Views (`Views/Category/`)
- **Index.cshtml**: Lists all categories with name, description, and actions.
- **Create/Edit/Details/Delete.cshtml**: Standard CRUD forms and views for categories.

#### Shared
- **_ViewImports.cshtml**: Imports namespaces and tag helpers for all views.

### 3. **Models**

- **User.cs**: Represents a user with properties for ID, first name, last name, email, and password.
- **Product.cs**: Represents a product with properties for ID, title, price, quantity, image path, description, and category.
- **Category.cs**: Represents a category with properties for ID, name, and description.

### 4. **wwwroot**

- **lib/**: Contains client-side libraries (e.g., Bootstrap, jQuery).
- **css/site.css**: Custom site styles.
- **js/site.js**: Custom site scripts.

---

## Key Features

- **Authentication**: Users must log in to access management features. Sidebar is hidden on Login/Register.
- **Sidebar Navigation**: Quick access to Products, Categories, Users, and Logout.
- **CRUD Operations**: Full create, read, update, and delete for products, categories, and users.
- **Validation**: Server-side and client-side validation for forms.
- **Consistent Styling**: Uses Bootstrap for a modern, responsive UI.

---

## How Each Action Works

### UserController
- **Index**: `/User/Index` — Shows all users.
- **Details**: `/User/Details/{id}` — Shows details for a user.
- **Create**: `/User/Create` — Add a new user.
- **Edit**: `/User/Edit/{id}` — Edit an existing user.
- **Delete**: `/User/Delete/{id}` — Delete a user.
- **Register**: `/User/Register` — Register a new user.
- **Login**: `/User/Login` — Log in as a user.
- **Logout**: `/User/Logout` — Log out the current user.

### ProductController & CategoryController
- **Index**: List all items.
- **Details**: Show details for an item.
- **Create**: Add a new item.
- **Edit**: Edit an existing item.
- **Delete**: Delete an item.

---

## Notes

- All management actions require authentication.
- The sidebar is context-aware and only appears for authenticated users (except on Login/Register).
- The project is designed for learning and demonstration purposes, not for production use.

---

## Getting Started

1. Clone the repository.
2. Update the database connection string in `appsettings.json`.
3. Run database migrations or use the provided SQL to seed initial data.
4. Build and run the project in Visual Studio 2022.

---

**Project Name:** StoreManager

---
