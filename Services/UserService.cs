using UserManagementAPI.Models;
using UserManagementAPI.DTOs;
using System.Collections.Concurrent;

namespace UserManagementAPI.Services
{
    /// <summary>
    /// Service for managing user operations
    /// </summary>
    public class UserService
    {
        private readonly ConcurrentDictionary<int, User> _users;
        private readonly ConcurrentDictionary<string, int> _emailIndex;
        private readonly ConcurrentDictionary<string, List<int>> _departmentIndex;
        private int _nextId = 1;
        private readonly object _idLock = new object();

        /// <summary>
        /// Initializes a new instance of the UserService with sample data
        /// </summary>
        public UserService()
        {
            _users = new ConcurrentDictionary<int, User>();
            _emailIndex = new ConcurrentDictionary<string, int>();
            _departmentIndex = new ConcurrentDictionary<string, List<int>>();

            var sampleUsers = new[]
            {
                new User
                {
                    Id = 1,
                    FirstName = "John",
                    LastName = "Doe",
                    Email = "john.doe@techhive.com",
                    Department = "IT",
                    JobTitle = "Software Engineer",
                    PhoneNumber = "+1-555-0123",
                    CreatedAt = DateTime.UtcNow.AddDays(-30),
                    UpdatedAt = DateTime.UtcNow.AddDays(-30),
                    IsActive = true
                },
                new User
                {
                    Id = 2,
                    FirstName = "Jane",
                    LastName = "Smith",
                    Email = "jane.smith@techhive.com",
                    Department = "HR",
                    JobTitle = "HR Manager",
                    PhoneNumber = "+1-555-0124",
                    CreatedAt = DateTime.UtcNow.AddDays(-25),
                    UpdatedAt = DateTime.UtcNow.AddDays(-25),
                    IsActive = true
                },
                new User
                {
                    Id = 3,
                    FirstName = "Mike",
                    LastName = "Johnson",
                    Email = "mike.johnson@techhive.com",
                    Department = "IT",
                    JobTitle = "DevOps Engineer",
                    PhoneNumber = "+1-555-0125",
                    CreatedAt = DateTime.UtcNow.AddDays(-20),
                    UpdatedAt = DateTime.UtcNow.AddDays(-20),
                    IsActive = true
                }
            };

            // Initialize with sample data
            foreach (var user in sampleUsers)
            {
                AddUserToIndexes(user);
            }
            _nextId = 4; // Set next ID to 4 since we have users 1, 2, 3
        }

        /// <summary>
        /// Helper method to add user to all indexes
        /// </summary>
        private void AddUserToIndexes(User user)
        {
            _users.TryAdd(user.Id, user);
            _emailIndex.TryAdd(user.Email.ToLowerInvariant(), user.Id);
            
            _departmentIndex.AddOrUpdate(
                user.Department.ToLowerInvariant(),
                new List<int> { user.Id },
                (key, existingList) =>
                {
                    if (!existingList.Contains(user.Id))
                        existingList.Add(user.Id);
                    return existingList;
                });
        }

        /// <summary>
        /// Helper method to remove user from all indexes
        /// </summary>
        private void RemoveUserFromIndexes(User user)
        {
            _users.TryRemove(user.Id, out _);
            _emailIndex.TryRemove(user.Email.ToLowerInvariant(), out _);
            
            if (_departmentIndex.TryGetValue(user.Department.ToLowerInvariant(), out var departmentList))
            {
                departmentList.Remove(user.Id);
                if (departmentList.Count == 0)
                {
                    _departmentIndex.TryRemove(user.Department.ToLowerInvariant(), out _);
                }
            }
        }

        /// <summary>
        /// Gets all users
        /// </summary>
        /// <returns>List of all users</returns>
        public IEnumerable<User> GetAllUsers()
        {
            return _users.Values.OrderBy(u => u.Id);
        }

        /// <summary>
        /// Gets a user by ID
        /// </summary>
        /// <param name="id">User ID</param>
        /// <returns>User if found, null otherwise</returns>
        public User? GetUserById(int id)
        {
            _users.TryGetValue(id, out var user);
            return user;
        }

        /// <summary>
        /// Gets users by department
        /// </summary>
        /// <param name="department">Department name</param>
        /// <returns>List of users in the specified department</returns>
        public IEnumerable<User> GetUsersByDepartment(string department)
        {
            if (string.IsNullOrWhiteSpace(department))
                return Enumerable.Empty<User>();

            var departmentKey = department.ToLowerInvariant();
            if (!_departmentIndex.TryGetValue(departmentKey, out var userIds))
                return Enumerable.Empty<User>();

            return userIds.Select(id => _users.TryGetValue(id, out var user) ? user : null)
                         .Where(user => user != null)
                         .Cast<User>()
                         .OrderBy(u => u.Id);
        }

        /// <summary>
        /// Creates a new user
        /// </summary>
        /// <param name="createUserDto">User creation data</param>
        /// <returns>Created user</returns>
        /// <exception cref="ArgumentException">Thrown when email already exists or invalid data provided</exception>
        public User CreateUser(CreateUserDto createUserDto)
        {
            if (createUserDto == null)
                throw new ArgumentNullException(nameof(createUserDto));

            var emailKey = createUserDto.Email.ToLowerInvariant();
            if (_emailIndex.ContainsKey(emailKey))
                throw new ArgumentException($"Email {createUserDto.Email} already exists");

            int newId;
            lock (_idLock)
            {
                newId = _nextId++;
            }

            var user = new User
            {
                Id = newId,
                FirstName = createUserDto.FirstName.Trim(),
                LastName = createUserDto.LastName.Trim(),
                Email = createUserDto.Email.Trim().ToLowerInvariant(),
                Department = createUserDto.Department.Trim(),
                JobTitle = createUserDto.JobTitle?.Trim(),
                PhoneNumber = createUserDto.PhoneNumber?.Trim(),
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow,
                IsActive = true
            };

            AddUserToIndexes(user);
            return user;
        }

        /// <summary>
        /// Updates an existing user
        /// </summary>
        /// <param name="id">User ID</param>
        /// <param name="updateUserDto">User update data</param>
        /// <returns>Updated user if found, null otherwise</returns>
        /// <exception cref="ArgumentException">Thrown when email already exists</exception>
        public User? UpdateUser(int id, UpdateUserDto updateUserDto)
        {
            if (updateUserDto == null)
                throw new ArgumentNullException(nameof(updateUserDto));

            if (!_users.TryGetValue(id, out var user))
                return null;

            // Check for email conflicts if email is being updated
            if (!string.IsNullOrEmpty(updateUserDto.Email))
            {
                var newEmailKey = updateUserDto.Email.Trim().ToLowerInvariant();
                if (_emailIndex.TryGetValue(newEmailKey, out var existingUserId) && existingUserId != id)
                {
                    throw new ArgumentException($"Email {updateUserDto.Email} already exists");
                }
            }

            var oldEmail = user.Email;
            var oldDepartment = user.Department;

            // Update fields
            if (!string.IsNullOrEmpty(updateUserDto.FirstName))
                user.FirstName = updateUserDto.FirstName.Trim();

            if (!string.IsNullOrEmpty(updateUserDto.LastName))
                user.LastName = updateUserDto.LastName.Trim();

            if (!string.IsNullOrEmpty(updateUserDto.Email))
            {
                var newEmail = updateUserDto.Email.Trim().ToLowerInvariant();
                if (newEmail != oldEmail)
                {
                    user.Email = newEmail;
                    // Update email index
                    _emailIndex.TryRemove(oldEmail, out _);
                    _emailIndex.TryAdd(newEmail, id);
                }
            }

            if (!string.IsNullOrEmpty(updateUserDto.Department))
            {
                var newDepartment = updateUserDto.Department.Trim();
                if (newDepartment != oldDepartment)
                {
                    user.Department = newDepartment;
                    // Update department index
                    if (_departmentIndex.TryGetValue(oldDepartment.ToLowerInvariant(), out var oldDeptList))
                    {
                        oldDeptList.Remove(id);
                        if (oldDeptList.Count == 0)
                        {
                            _departmentIndex.TryRemove(oldDepartment.ToLowerInvariant(), out _);
                        }
                    }
                    
                    _departmentIndex.AddOrUpdate(
                        newDepartment.ToLowerInvariant(),
                        new List<int> { id },
                        (key, existingList) =>
                        {
                            if (!existingList.Contains(id))
                                existingList.Add(id);
                            return existingList;
                        });
                }
            }

            if (updateUserDto.JobTitle != null)
                user.JobTitle = updateUserDto.JobTitle.Trim();

            if (updateUserDto.PhoneNumber != null)
                user.PhoneNumber = updateUserDto.PhoneNumber.Trim();

            if (updateUserDto.IsActive.HasValue)
                user.IsActive = updateUserDto.IsActive.Value;

            user.UpdatedAt = DateTime.UtcNow;

            return user;
        }

        /// <summary>
        /// Deletes a user by ID
        /// </summary>
        /// <param name="id">User ID</param>
        /// <returns>True if user was deleted, false if not found</returns>
        public bool DeleteUser(int id)
        {
            if (!_users.TryGetValue(id, out var user))
                return false;

            RemoveUserFromIndexes(user);
            return true;
        }

        /// <summary>
        /// Checks if email already exists
        /// </summary>
        /// <param name="email">Email to check</param>
        /// <param name="excludeUserId">User ID to exclude from check (for updates)</param>
        /// <returns>True if email exists, false otherwise</returns>
        public bool EmailExists(string email, int? excludeUserId = null)
        {
            if (string.IsNullOrWhiteSpace(email))
                return false;

            var emailKey = email.ToLowerInvariant();
            if (!_emailIndex.TryGetValue(emailKey, out var userId))
                return false;

            return excludeUserId == null || userId != excludeUserId;
        }
    }
}
