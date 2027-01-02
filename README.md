# KafalaHub

KafalaHub is acharity sponsorship and donation platform designed to support children in need by connecting them with sponsors and donors. The platform allows users to explore children's stories and needs, provide financial support, and manage sponsorships and donations through a transparent and organized system.

Its goal is to make supporting children easier by connecting those who want to help with children who need care, education, and essential support.

## Technologies :

### Frontend
- Angular 22
- TypeScript
- HTML and CSS
- Angular Reactive Forms
- Angular Router and Route Guards
- HTTP Interceptors

### Backend
- ASP.NET Core Web API
- C#
- Entity Framework Core
- PostgreSQL
- JWT Authentication
- Onion Architecture

## Project Structure

```text
KafalaHub/
├── frontend/
│   ├── src/
│   ├── package.json
│   └── README.md
│
├── backend/
│   ├── KafalaHub.API/
│   ├── KafalaHub.Core/
│   ├── KafalaHub.infra/
│   └── KafalaHub.slnx
│
└── .gitignore
```

## Authentication Features

- User registration with input validation.
- Duplicate email prevention.
- Secure password hashing.
- Login using email and password.
- JWT access and refresh tokens.
- Forgot password through email.
- Password reset links with a 15-minute expiration and single-use validation.
- Protected routes based on authentication and user roles.
- Session persistence after page refresh.
- Logout functionality.

## Requirements

Before running the project, install:

- Node.js and npm.
- .NET SDK compatible with the solution.
- PostgreSQL.
- Angular CLI (if needed).

## Backend Setup

1. Open a terminal in the backend directory:

```bash
cd backend
```

2. Configure the database connection using .NET User Secrets.

3. Configure the required JWT, frontend, email, and other service settings locally.

4. Restore dependencies:

```bash
dotnet restore KafalaHub.slnx
```

5. Run the API:

```bash
dotnet run --project KafalaHub.API/KafalaHub.API.csproj
```

## Frontend Setup

1. Open a terminal in the frontend directory:

```bash
cd frontend
```

2. Install dependencies:

```bash
npm install
```

3. Configure the API URL in:

`src/environments/environment.ts`

4. Start the Angular application:

```bash
ng serve
```

The frontend connects to the local API at:

`https://localhost:7194/api`

## Environment Configuration

Configure the following settings locally. Do not commit real credentials, passwords, or API keys.

| Setting | Purpose |
|---|---|
| `ConnectionStrings:DefaultConnection` | PostgreSQL database connection |
| `JwtSettings` | JWT authentication configuration |
| `FrontendSettings` | Frontend application URL |
| `Ai` | AI service configuration |
| Email service settings | Email delivery configuration |

Use .NET User Secrets or environment variables for sensitive values.

## Security

- Passwords are stored as hashes, never as plain text.
- Authentication tokens are used for protected API requests.
- Sensitive configuration values must not be committed to GitHub.
- Protected backend endpoints reject unauthenticated requests.

## Running the Project

Start the backend API first, then start the Angular frontend.

Make sure PostgreSQL is running and the local configuration is completed before testing the application.