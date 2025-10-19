# User Management API

A comprehensive User Management API developed for TechHive Solutions to handle internal user management operations for HR and IT departments.

## Overview

This API provides robust CRUD (Create, Read, Update, Delete) operations for managing user records efficiently. It includes proper validation, error handling, logging, and comprehensive documentation.

## Features

- **Complete CRUD Operations**: Create, retrieve, update, and delete user records
- **Data Validation**: Comprehensive input validation with meaningful error messages
- **Email Uniqueness**: Ensures email addresses are unique across all users
- **Department Filtering**: Retrieve users by department
- **Comprehensive Logging**: Detailed logging for monitoring and debugging
- **Swagger Documentation**: Interactive API documentation
- **Error Handling**: Proper HTTP status codes and error responses
- **CORS Support**: Cross-origin resource sharing enabled for development

## Project Structure

```
UserManagementAPI/
├── Controllers/
│   └── UsersController.cs      # API endpoints for user operations
├── DTOs/
│   ├── CreateUserDto.cs        # Data transfer object for creating users
│   └── UpdateUserDto.cs        # Data transfer object for updating users
├── Models/
│   └── User.cs                 # User entity model
├── Services/
│   └── UserService.cs          # Business logic for user operations
├── Program.cs                  # Application configuration and startup
├── UserManagementAPI.csproj    # Project file with dependencies
└── README.md                   # This documentation file
```

## API Endpoints

### Base URL
```
https://localhost:7000/api/users
```

### 1. Get All Users
- **GET** `/api/users`
- **Description**: Retrieves a list of all users
- **Response**: Array of user objects
- **Status Codes**: 200 OK, 500 Internal Server Error

### 2. Get User by ID
- **GET** `/api/users/{id}`
- **Description**: Retrieves a specific user by their ID
- **Parameters**: `id` (integer) - User ID
- **Response**: User object
- **Status Codes**: 200 OK, 404 Not Found, 500 Internal Server Error

### 3. Get Users by Department
- **GET** `/api/users/department/{department}`
- **Description**: Retrieves all users in a specific department
- **Parameters**: `department` (string) - Department name
- **Response**: Array of user objects
- **Status Codes**: 200 OK, 500 Internal Server Error

### 4. Create User
- **POST** `/api/users`
- **Description**: Creates a new user
- **Request Body**: CreateUserDto object
- **Response**: Created user object
- **Status Codes**: 201 Created, 400 Bad Request, 409 Conflict, 500 Internal Server Error

### 5. Update User
- **PUT** `/api/users/{id}`
- **Description**: Updates an existing user
- **Parameters**: `id` (integer) - User ID
- **Request Body**: UpdateUserDto object
- **Response**: Updated user object
- **Status Codes**: 200 OK, 400 Bad Request, 404 Not Found, 409 Conflict, 500 Internal Server Error

### 6. Delete User
- **DELETE** `/api/users/{id}`
- **Description**: Deletes a user by ID
- **Parameters**: `id` (integer) - User ID
- **Response**: No content
- **Status Codes**: 204 No Content, 404 Not Found, 500 Internal Server Error

## Data Models

### User Model
```json
{
  "id": 1,
  "firstName": "John",
  "lastName": "Doe",
  "email": "john.doe@techhive.com",
  "department": "IT",
  "jobTitle": "Software Engineer",
  "phoneNumber": "+1-555-0123",
  "createdAt": "2024-01-15T10:30:00Z",
  "updatedAt": "2024-01-15T10:30:00Z",
  "isActive": true
}
```

### CreateUserDto
```json
{
  "firstName": "John",
  "lastName": "Doe",
  "email": "john.doe@techhive.com",
  "department": "IT",
  "jobTitle": "Software Engineer",
  "phoneNumber": "+1-555-0123"
}
```

### UpdateUserDto
```json
{
  "firstName": "John",
  "lastName": "Doe",
  "email": "john.doe@techhive.com",
  "department": "IT",
  "jobTitle": "Senior Software Engineer",
  "phoneNumber": "+1-555-0123",
  "isActive": true
}
```

## Getting Started

### Prerequisites
- .NET 9.0 SDK or later
- Visual Studio 2022, VS Code, or any compatible IDE

### Installation and Setup

1. **Navigate to the project directory**:
   ```bash
   cd Section3/UserManagementAPI
   ```

2. **Restore dependencies**:
   ```bash
   dotnet restore
   ```

3. **Build the project**:
   ```bash
   dotnet build
   ```

4. **Run the application**:
   ```bash
   dotnet run
   ```

5. **Access the API**:
   - API Base URL: `https://localhost:7000`
   - Swagger UI: `https://localhost:7000` (root URL)
   - Health Check: `https://localhost:7000/health`

## Testing the API

### Using Swagger UI
1. Navigate to `https://localhost:7000` in your browser
2. Use the interactive Swagger interface to test all endpoints
3. Click "Try it out" on any endpoint to test with sample data

### Using Postman

#### 1. Get All Users
```
GET https://localhost:7000/api/users
```

#### 2. Get User by ID
```
GET https://localhost:7000/api/users/1
```

#### 3. Get Users by Department
```
GET https://localhost:7000/api/users/department/IT
```

#### 4. Create New User
```
POST https://localhost:7000/api/users
Content-Type: application/json

{
  "firstName": "Alice",
  "lastName": "Johnson",
  "email": "alice.johnson@techhive.com",
  "department": "HR",
  "jobTitle": "HR Specialist",
  "phoneNumber": "+1-555-0126"
}
```

#### 5. Update User
```
PUT https://localhost:7000/api/users/1
Content-Type: application/json

{
  "jobTitle": "Senior Software Engineer",
  "isActive": true
}
```

#### 6. Delete User
```
DELETE https://localhost:7000/api/users/1
```

### Sample Test Data
The API comes pre-loaded with sample users:
- John Doe (IT - Software Engineer)
- Jane Smith (HR - HR Manager)
- Mike Johnson (IT - DevOps Engineer)

## Validation Rules

### Required Fields (for creation)
- `firstName`: Required, max 50 characters
- `lastName`: Required, max 50 characters
- `email`: Required, valid email format, max 100 characters, must be unique
- `department`: Required, max 50 characters

### Optional Fields
- `jobTitle`: Max 100 characters
- `phoneNumber`: Valid phone format, max 20 characters
- `isActive`: Boolean (defaults to true)

## Error Handling

The API provides comprehensive error handling with appropriate HTTP status codes:

- **400 Bad Request**: Invalid input data or validation errors
- **404 Not Found**: Resource not found
- **409 Conflict**: Email already exists
- **500 Internal Server Error**: Server-side errors

Error responses include detailed messages to help with debugging.

## Logging

The API includes comprehensive logging for:
- User operations (create, read, update, delete)
- Error conditions
- Performance monitoring

Logs are written using the built-in .NET logging framework.

## Development Notes

### Code Enhancements Made

1. **Comprehensive Data Validation**:
   - Added data annotations for input validation
   - Implemented email uniqueness checking
   - Added proper error messages for validation failures

2. **Robust Error Handling**:
   - Implemented try-catch blocks in all controller methods
   - Added proper HTTP status codes
   - Included detailed error logging

3. **Enhanced API Documentation**:
   - Added XML documentation comments for all methods
   - Configured Swagger for interactive documentation
   - Included comprehensive README with examples

4. **Service Layer Architecture**:
   - Separated business logic into UserService class
   - Implemented in-memory data storage with sample data
   - Added helper methods for data validation

5. **Security and Best Practices**:
   - Added CORS support for development
   - Implemented proper HTTP methods and status codes
   - Added health check endpoint

6. **Data Transfer Objects (DTOs)**:
   - Created separate DTOs for create and update operations
   - Separated concerns between API contracts and internal models
   - Improved API design and maintainability

## Future Enhancements

Potential improvements for production deployment:
- Database integration (SQL Server, PostgreSQL, etc.)
- Authentication and authorization
- Pagination for large datasets
- Caching implementation
- Unit and integration tests
- Docker containerization
- API versioning
- Rate limiting

## Support

For questions or issues related to this API, please contact the TechHive Solutions API Team.
