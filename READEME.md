# Codex House Shopping App

Codex is an application designed to help you manage your house shopping activities. With Codex, you can easily keep track of your shopping lists, items to buy, and more.

## Table of Contents

* [Getting Started](#getting-started)
    * [Prerequisites](#prerequisites)
    * [Installation](#installation)
    * [Database Migration](#database-migration)
* [Usage](#usage)
    * [Accessing Swagger](#accessing-swagger)
* [Contribution](#contributing)

## Getting Started

### Prerequisites

Before you begin, ensure you have the following prerequisites:

* .NET Core SDK (version 7.0 or later)
* Entity Framework Core CLI (for managing database migrations)

### Installation

1. Clone the repository:

```bash
git clone https://github.com/your-username/codex.git
```

2. Navigate to the project directory:

```bash
cd codex
```

### Database Migration

To set up the database for the Codex app, follow these steps:

1. Open a terminal and navigate to the project directory.
2. Run the following command to generate database migration:

```bash
dotnet ef migrations add InitialCreate -o infrastructure/databases/migrations --project src/codex.csproj
```
3. Apply the migration to create the database:

```bash
dotnet ef database update --verbose --project src/codex.csproj
```

## Usage

Start using the Codex app by following these steps:

1. Build and run the application:

```bash
dotnet run --project src/codex.csproj
```

### Accessing Swagger

1. Open your web browser and navigate to the following address to access Swagger UI: http://localhost:5000/swagger

Swagger provides a user-friendly interface to explore and interact with the API endpoints of the Codex app. You can use Swagger to create, update, and manage your house shopping lists and items.

## Contributing

If you'd like to contribute to Codex, please fork the repository and create a pull request. We welcome your contributions to make the app even better!
License

This project is licensed under the MIT License.

Happy house shopping with Codex! 🏠🛒

comando para resolver o problema do sonarqube
sudo sysctl -w vm.max_map_count=262144 && sudo sysctl -w fs.file-max=65536 


sonarqube token: sqp_2804b99f337bc9313e43080024162640cb702050
https://community.sonarsource.com/t/sonarqube-fails-to-open-issues-page/18483/3