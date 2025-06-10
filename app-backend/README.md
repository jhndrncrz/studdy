# Studdy - Study Buddy Networking App

## Overview
Studdy is a social media networking application designed to connect students with study buddies. The application allows users to find and match with peers who share similar academic interests and study goals.

## Project Structure
The project follows a clean architecture approach, ensuring separation of concerns and maintainability. Below is the folder structure:

```
studdy-app
├── src
│   ├── Studdy.Presentation                # API project
│   ├── Studdy.Application         # Application layer with CQRS
│   ├── Studdy.Domain              # Domain layer with entities
│   └── Studdy.Infrastructure      # Infrastructure layer for data access
├── tests
│   ├── Studdy.Presentation.Tests           # Tests for API project
│   ├── Studdy.Application.Tests    # Tests for Application layer
│   └── Studdy.Domain.Tests        # Tests for Domain layer
└── Studdy.sln                    # Solution file
```

## Getting Started

### Prerequisites
- .NET SDK (version 6.0 or later)
- A code editor (e.g., Visual Studio Code)

### Setup Instructions
1. Clone the repository:
   ```
   git clone <repository-url>
   cd studdy-app
   ```

2. Restore the dependencies:
   ```
   dotnet restore
   ```

3. Run the application:
   ```
   dotnet run --project src/Studdy.Presentation/Studdy.Presentation.csproj
   ```

4. Access the API at `http://localhost:5000`.

## Features
- User registration and authentication
- Matchmaking based on study preferences
- User profiles with academic interests

## Contributing
Contributions are welcome! Please open an issue or submit a pull request for any enhancements or bug fixes.

## License
This project is licensed under the MIT License. See the LICENSE file for details.