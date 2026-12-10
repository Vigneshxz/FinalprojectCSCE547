# Fitness Manager Desktop

A cross-platform desktop application built with C#, .NET 10, Avalonia UI, and MySQL. It helps manage fitness clients, trainers, and exercises.

## Features

- Dashboard with live database counts
- View and manage clients
- Add, edit, and delete trainers
- Add, edit, and delete exercises
- MySQL database integration

## Architecture

The application uses three layers:

1. **Desktop:** Avalonia UI, views, and ViewModels.
2. **Business:** Application services and business logic.
3. **Data:** MySQL connection, models, and repositories.

## Technologies

- C#
- .NET 10
- Avalonia UI
- MySQL
- MySqlConnector

## Requirements

- .NET 10 SDK
- MySQL Server
- Visual Studio Code or another C# editor

## Database Setup

1. Start your MySQL server.
2. Import the included SQL script:

   `mysql -u root -p < fitness_manager_mp5.sql`

The script creates the `fitness_manager_mp5` database and its tables.

**Warning:** The SQL script drops existing tables before recreating them. Use it only for a fresh setup or when you intend to reset the database.

## Configure the Database Connection

The application reads its connection string from the `FITNESS_MANAGER_CONNECTION_STRING` environment variable.

On macOS or Linux, run:

    read -s MYSQL_PASSWORD

Enter your MySQL password and press Enter. Then run:

    export FITNESS_MANAGER_CONNECTION_STRING="Server=127.0.0.1;Port=3306;Database=fitness_manager_mp5;User ID=root;Password=$MYSQL_PASSWORD;"

    unset MYSQL_PASSWORD

The password is not stored in the source code.

## Build and Run

From the project root:

    dotnet restore
    dotnet build
    dotnet run --project MinorProject7.Desktop

## Publish

macOS ARM64:

    dotnet publish MinorProject7.Desktop/MinorProject7.Desktop.csproj -c Release -r osx-arm64 --self-contained false

Linux x64:

    dotnet publish MinorProject7.Desktop/MinorProject7.Desktop.csproj -c Release -r linux-x64 --self-contained false

## Project Structure

    MinorProject7/
    ├── MinorProject7.Desktop/
    ├── MinorProject7.Business/
    ├── MinorProject7.Data/
    ├── fitness_manager_mp5.sql
    ├── README.md
    └── MinorProject7.slnx

## Cross-Platform Development

The application was developed and executed on macOS using Avalonia UI. Release builds were successfully published for macOS ARM64 and Linux x64.

The Linux build was cross-published from macOS and was not separately executed on a Linux machine.
