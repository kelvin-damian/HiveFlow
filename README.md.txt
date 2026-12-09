# HiveFlow

A web-based team collaboration and task management application designed to help teams organize projects, assign responsibilities, track progress and maintain accountability.

## Project Overview

HiveFlow provides a centralized workspace where project owners and team members can collaborate, manage tasks, monitor progress and maintain visibility across project activities.

## Core Features

- User registration and authentication.
- Project creation and management.
- Project membership and email invitations.
- Task creation, assignment and management.
- Task status tracking.
- Kanban task board.
- Task comments and activity history.
- Role-based and resource-based authorization.

## Technology Stack

| Layer | Technology |
|---|---|
| Frontend | Angular |
| UI | Angular Material, SCSS |
| Backend | ASP.NET Core Web API |
| Language | C# |
| ORM | Entity Framework Core |
| Database | Microsoft SQL Server |
| API | REST |
| Authentication | JWT Bearer |
| Version Control | Git and GitHub |

## Architecture

HiveFlow uses a modular monolith with a layered backend architecture.

- Domain
- Application
- Infrastructure
- API
- Tests

The frontend follows an Angular feature-based architecture.

## Repository Structure

```text
hiveflow/
├── backend/
├── frontend/
├── docs/
├── .github/
├── README.md
├── .gitignore
└── .editorconfig
```

## Documentation

- [Requirements Specification](docs/requirements/requirements-specification.md)
- [Activity Diagrams](docs/requirements/activity-diagrams.md)
- [System Architecture](docs/architecture/system-architecture.md)
- [Database Design](docs/database/database-design.md)
- [API Specification](docs/api/api-specification.md)

## Development Status

**Current phase:** Repository initialization and backend foundation.

Features and implementation instructions will be updated as development progresses.

## Development Setup

Backend and frontend installation instructions will be documented as the application scaffolding is completed.

## Testing

Backend unit and integration testing will use xUnit.

Frontend testing will use the Angular testing tools selected during frontend setup.

## Roadmap

1. Backend foundation and authentication.
2. Project and membership management.
3. Task management and assignment.
4. Angular frontend implementation.
5. Kanban board and collaboration.
6. Testing, security review and deployment.

## License

License to be determined.