
# Library Management System

This is a **Library Management System** developed using **ASP.NET Core**, **Entity Framework Core**, and **SQL Server**. The application helps in managing books, authors, customers, and library branches.

## Table of Contents

- [Prerequisites](#prerequisites)
- [Setting Up the Project](#setting-up-the-project)
- [Running the Application](#running-the-application)
- [Database Setup](#database-setup)
- [API Endpoints](#api-endpoints)
- [Testing](#testing)
- [License](#license)

## Prerequisites

Before you start, make sure you have the following installed on your machine:

- **.NET 6 or later**: You can install .NET from [here](https://dotnet.microsoft.com/download).
- **SQL Server**: For the database. You can install it from [here](https://www.microsoft.com/en-us/sql-server/sql-server-downloads).
- **Visual Studio** or **VS Code** (optional, but recommended for development).

## Setting Up the Project

1. **Clone the Repository**:
   First, clone the repository to your local machine using the following command:
   
   ```bash
   git clone https://github.com/yourusername/LibraryManagementApp.git
   ```

2. **Install Dependencies**:
   Navigate to the project directory and restore the dependencies:

   ```bash
   cd LibraryManagementApp
   dotnet restore
   ```

3. **Update Connection String**:
   Open the **`appsettings.json`** file and update the **connection string** for your SQL Server:

   ```json
   "ConnectionStrings": {
     "DefaultConnection": "Server=localhost;Database=LibraryManagementDb;Trusted_Connection=True;"
   }
   ```

   Make sure to replace the connection string with your actual **SQL Server** details.

## Running the Application

1. **Build the Application**:
   To build the application, run the following command in your terminal or command prompt:

   ```bash
   dotnet build
   ```

2. **Run the Application**:
   To run the application locally, use the following command:

   ```bash
   dotnet run
   ```

   The application will start on **http://localhost:5000** (or another port if configured differently).

3. **Navigate to the Application**:
   Open your web browser and navigate to **http://localhost:5000** to access the **Library Management System**.

## Database Setup

1. **Create the Database**:
   The application uses **Entity Framework Core** for database migrations. To create and update the database, run the following commands:

   - Add a migration:

     ```bash
     dotnet ef migrations add InitialCreate
     ```

   - Apply the migration to the database:

     ```bash
     dotnet ef database update
     ```

   This will create the database and apply any pending migrations. Make sure your **SQL Server** is running and accessible.

2. **Verify Database**:
   You can verify that the database was created and the tables were set up by checking your **SQL Server** instance.

---

## API Endpoints

Here are the key **API endpoints** available in the application:

### **Books Endpoints**:

- **GET /api/books**: Fetch all books.
- **GET /api/books/{id}**: Fetch a book by its `id`.
- **POST /api/books/create**: Create a new book.
- **PUT /api/books/{id}**: Update an existing book.

### **Authors Endpoints**:

- **GET /api/authors**: Fetch all authors.
- **GET /api/authors/{id}**: Fetch an author by `id`.
- **POST /api/authors/create**: Create a new author.
- **PUT /api/authors/{id}**: Update an existing author.

---

## Testing

To run unit tests or integration tests, you can use the following command:

```bash
dotnet test
```

This will execute all tests defined in the **`Tests`** folder.

---

## License

This project is licensed under the MIT License - see the [LICENSE](LICENSE) file for details.

---

### **Conclusion**:
The **`README.md`** provides an overview of how to set up, run, and use the **Library Management System** application, including instructions for handling the database, running the application, and interacting with the API. 
