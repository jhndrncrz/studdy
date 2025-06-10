# Studdy App - Development Conventions

## Entity Organization Levels

### Level 1: Standalone Entities
Independent entities that can exist on their own and represent core domain concepts.
- **Examples**: Users, Universities, Courses, Activities, Skills
- **Characteristics**: 
  - Can exist independently
  - Represent primary domain concepts
  - Often referenced by other entities
- **Naming**: Singular noun (e.g., `User`, `University`, `Course`)
- **Folder Structure**: `Domain/Features/{EntityName}/`

### Level 2: Secondary Entities (Owned/Dependent)
Entities that only make sense in the context of another entity, showing "essence of ownership".
- **Examples**: UserProfiles, UserMatches, ConversationMessages
- **Characteristics**:
  - Cannot exist without their parent entity
  - Typically represent a one-to-many relationship
  - Always prefixed with the owning entity name
- **Naming**: `{OwnerEntity}{DependentConcept}` (e.g., `UserProfile`, `UserMatch`, `ConversationMessage`)
- **Folder Structure**: `Domain/Features/{OwnerEntity}/{DependentConcept}/`

### Level 3: Junction Entities (Many-to-Many)
Entities that define many-to-many relationships between other entities.
- **Examples**: UsersInConversation, SkillsInUser, CoursesInUniversity
- **Characteristics**:
  - Pure relationship entities
  - Enable many-to-many associations
  - Often contain additional relationship metadata
- **Naming**: `{Entity1}In{Entity2}` (e.g., `UsersInConversation`, `SkillsOfUser`)
- **Folder Structure**: `Domain/Features/Junctions/{Entity1}{Entity2}/`

## Architecture Conventions

### Clean Architecture + CQRS + Vertical Slicing
- **Domain Layer**: Feature-based organization by entity level
- **Application Layer**: CQRS with MediatR, organized by features
- **Infrastructure Layer**: Services and data access implementations
- **Presentation Layer**: Controllers organized by features with explicit routes

### File Organization
- **One public class per file** - Commands, Handlers, Entities, etc. in separate files
- **Feature-based folders** - Group related functionality together, but only AFTER they have been separated by purpose. Meaning, the external folders in a project are always Models, Controllers, Services, etc., and only within them you group by features.
- **Explicit namespaces** - Clear namespace hierarchy reflecting folder structure
- **Request/Response separation** - DTOs in dedicated Models folders

### Naming Conventions
- **Controllers**: `{Feature}Controller` with explicit `[Route("api/{feature}")]`
- **Commands**: `{Action}{Entity}Command` (e.g., `CreateUserCommand`)
- **Queries**: `Get{Entity/Entities}Query` (e.g., `GetUserQuery`, `GetUsersQuery`)
- **Handlers**: `{Command/Query}Handler` (e.g., `CreateUserCommandHandler`)
- **DTOs**: `{Action}{Entity}Request/Response` (e.g., `CreateUserRequest`)

### Repository Pattern
- **No traditional repositories** - EF Core DbContext serves as repository
- **Direct EF Core usage** in command/query handlers for maximum flexibility
- **CQRS handlers** provide focused data access per use case

### Pagination
- **Standardized pagination** using common abstraction
- **Query parameters** for page number and page size
- **Consistent response format** with metadata

### Authentication & Authorization
- **ICurrentUserService** abstraction for accessing current user context
- **BaseController** provides common user access methods
- **JWT-based authentication** with proper claims mapping

## Code Quality Standards
- **Explicit error handling** using Result pattern
- **Validation** using FluentValidation in command/query handlers
- **Dependency injection** for all services and interfaces
- **Async/await** for all I/O operations
- **Nullable reference types** enabled for better null safety
