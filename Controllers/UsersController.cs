using Microsoft.AspNetCore.Mvc;
using UserManagementAPI.Models;
using UserManagementAPI.DTOs;
using UserManagementAPI.Services;

namespace UserManagementAPI.Controllers
{
    /// <summary>
    /// Controller for managing user operations
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    [Produces("application/json")]
    public class UsersController : ControllerBase
    {
        private readonly UserService _userService;
        private readonly ILogger<UsersController> _logger;

        /// <summary>
        /// Initializes a new instance of the UsersController
        /// </summary>
        /// <param name="userService">User service for business logic</param>
        /// <param name="logger">Logger for logging operations</param>
        public UsersController(UserService userService, ILogger<UsersController> logger)
        {
            _userService = userService;
            _logger = logger;
        }

        /// <summary>
        /// Gets all users
        /// </summary>
        /// <returns>List of all users</returns>
        /// <response code="200">Returns the list of users</response>
        [HttpGet]
        [ProducesResponseType(typeof(IEnumerable<User>), StatusCodes.Status200OK)]
        public ActionResult<IEnumerable<User>> GetUsers()
        {
            try
            {
                var users = _userService.GetAllUsers();
                _logger.LogInformation("Retrieved {Count} users", users.Count());
                return Ok(users);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving users");
                return StatusCode(500, "An error occurred while retrieving users");
            }
        }

        /// <summary>
        /// Gets a specific user by ID
        /// </summary>
        /// <param name="id">User ID</param>
        /// <returns>User details</returns>
        /// <response code="200">Returns the user</response>
        /// <response code="404">User not found</response>
        [HttpGet("{id}")]
        [ProducesResponseType(typeof(User), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public ActionResult<User> GetUser(int id)
        {
            try
            {
                if (id <= 0)
                {
                    _logger.LogWarning("Invalid user ID: {UserId}", id);
                    return BadRequest("User ID must be a positive integer");
                }

                var user = _userService.GetUserById(id);
                if (user == null)
                {
                    _logger.LogWarning("User with ID {UserId} not found", id);
                    return NotFound($"User with ID {id} not found");
                }

                _logger.LogInformation("Retrieved user {UserId}", id);
                return Ok(user);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unexpected error retrieving user {UserId}", id);
                return StatusCode(500, "An error occurred while retrieving the user");
            }
        }

        /// <summary>
        /// Gets users by department
        /// </summary>
        /// <param name="department">Department name</param>
        /// <returns>List of users in the specified department</returns>
        /// <response code="200">Returns the list of users in the department</response>
        [HttpGet("department/{department}")]
        [ProducesResponseType(typeof(IEnumerable<User>), StatusCodes.Status200OK)]
        public ActionResult<IEnumerable<User>> GetUsersByDepartment(string department)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(department))
                {
                    _logger.LogWarning("Empty or null department parameter");
                    return BadRequest("Department parameter cannot be empty");
                }

                var users = _userService.GetUsersByDepartment(department);
                _logger.LogInformation("Retrieved {Count} users from department {Department}", users.Count(), department);
                return Ok(users);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unexpected error retrieving users from department {Department}", department);
                return StatusCode(500, "An error occurred while retrieving users from the department");
            }
        }

        /// <summary>
        /// Creates a new user
        /// </summary>
        /// <param name="createUserDto">User creation data</param>
        /// <returns>Created user</returns>
        /// <response code="201">User created successfully</response>
        /// <response code="400">Invalid input data</response>
        /// <response code="409">Email already exists</response>
        [HttpPost]
        [ProducesResponseType(typeof(User), StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        public ActionResult<User> CreateUser([FromBody] CreateUserDto createUserDto)
        {
            try
            {
                if (createUserDto == null)
                {
                    _logger.LogWarning("Create user request with null body");
                    return BadRequest("Request body cannot be null");
                }

                if (!ModelState.IsValid)
                {
                    _logger.LogWarning("Invalid model state for user creation: {Errors}", 
                        string.Join(", ", ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage)));
                    return BadRequest(ModelState);
                }

                var user = _userService.CreateUser(createUserDto);
                _logger.LogInformation("Created user {UserId} with email {Email}", user.Id, user.Email);
                
                return CreatedAtAction(nameof(GetUser), new { id = user.Id }, user);
            }
            catch (ArgumentException ex)
            {
                _logger.LogWarning("Invalid argument when creating user: {Message}", ex.Message);
                return Conflict(ex.Message);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unexpected error creating user");
                return StatusCode(500, "An error occurred while creating the user");
            }
        }

        /// <summary>
        /// Updates an existing user
        /// </summary>
        /// <param name="id">User ID</param>
        /// <param name="updateUserDto">User update data</param>
        /// <returns>Updated user</returns>
        /// <response code="200">User updated successfully</response>
        /// <response code="400">Invalid input data</response>
        /// <response code="404">User not found</response>
        /// <response code="409">Email already exists</response>
        [HttpPut("{id}")]
        [ProducesResponseType(typeof(User), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        public ActionResult<User> UpdateUser(int id, [FromBody] UpdateUserDto updateUserDto)
        {
            try
            {
                if (id <= 0)
                {
                    _logger.LogWarning("Invalid user ID: {UserId}", id);
                    return BadRequest("User ID must be a positive integer");
                }

                if (updateUserDto == null)
                {
                    _logger.LogWarning("Update user request with null body for user {UserId}", id);
                    return BadRequest("Request body cannot be null");
                }

                if (!ModelState.IsValid)
                {
                    _logger.LogWarning("Invalid model state for user update: {Errors}", 
                        string.Join(", ", ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage)));
                    return BadRequest(ModelState);
                }

                var user = _userService.UpdateUser(id, updateUserDto);
                if (user == null)
                {
                    _logger.LogWarning("User with ID {UserId} not found for update", id);
                    return NotFound($"User with ID {id} not found");
                }

                _logger.LogInformation("Updated user {UserId}", id);
                return Ok(user);
            }
            catch (ArgumentException ex)
            {
                _logger.LogWarning("Invalid argument when updating user {UserId}: {Message}", id, ex.Message);
                return Conflict(ex.Message);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unexpected error updating user {UserId}", id);
                return StatusCode(500, "An error occurred while updating the user");
            }
        }

        /// <summary>
        /// Deletes a user by ID
        /// </summary>
        /// <param name="id">User ID</param>
        /// <returns>No content if successful</returns>
        /// <response code="204">User deleted successfully</response>
        /// <response code="404">User not found</response>
        [HttpDelete("{id}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public ActionResult DeleteUser(int id)
        {
            try
            {
                if (id <= 0)
                {
                    _logger.LogWarning("Invalid user ID for deletion: {UserId}", id);
                    return BadRequest("User ID must be a positive integer");
                }

                var deleted = _userService.DeleteUser(id);
                if (!deleted)
                {
                    _logger.LogWarning("User with ID {UserId} not found for deletion", id);
                    return NotFound($"User with ID {id} not found");
                }

                _logger.LogInformation("Deleted user {UserId}", id);
                return NoContent();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unexpected error deleting user {UserId}", id);
                return StatusCode(500, "An error occurred while deleting the user");
            }
        }
    }
}
