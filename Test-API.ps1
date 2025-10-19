# PowerShell script to test the User Management API
# Make sure the API is running before executing this script

Write-Host "Testing User Management API..." -ForegroundColor Green
Write-Host "Make sure the API is running on https://localhost:7000" -ForegroundColor Yellow
Write-Host ""

# Skip SSL certificate validation for local development
[System.Net.ServicePointManager]::ServerCertificateValidationCallback = {$true}

$baseUrl = "https://localhost:7000"
$apiUrl = "$baseUrl/api/users"

try {
    Write-Host "1. Testing Health Check..." -ForegroundColor Cyan
    $healthResponse = Invoke-RestMethod -Uri "$baseUrl/health" -Method GET
    Write-Host "Health Check Response: $($healthResponse | ConvertTo-Json)" -ForegroundColor Green
    
    Write-Host "`n2. Testing GET All Users..." -ForegroundColor Cyan
    $users = Invoke-RestMethod -Uri $apiUrl -Method GET
    Write-Host "Found $($users.Count) users" -ForegroundColor Green
    
    Write-Host "`n3. Testing GET User by ID..." -ForegroundColor Cyan
    if ($users.Count -gt 0) {
        $firstUser = $users[0]
        $userById = Invoke-RestMethod -Uri "$apiUrl/$($firstUser.id)" -Method GET
        Write-Host "Retrieved user: $($userById.firstName) $($userById.lastName)" -ForegroundColor Green
    }
    
    Write-Host "`n4. Testing GET Users by Department..." -ForegroundColor Cyan
    $itUsers = Invoke-RestMethod -Uri "$apiUrl/department/IT" -Method GET
    Write-Host "Found $($itUsers.Count) IT users" -ForegroundColor Green
    
    Write-Host "`n5. Testing POST Create User..." -ForegroundColor Cyan
    $newUser = @{
        firstName = "Test"
        lastName = "User"
        email = "test.user@techhive.com"
        department = "QA"
        jobTitle = "QA Engineer"
        phoneNumber = "+1-555-0999"
    } | ConvertTo-Json
    
    $createdUser = Invoke-RestMethod -Uri $apiUrl -Method POST -Body $newUser -ContentType "application/json"
    Write-Host "Created user with ID: $($createdUser.id)" -ForegroundColor Green
    
    Write-Host "`n6. Testing PUT Update User..." -ForegroundColor Cyan
    $updateData = @{
        jobTitle = "Senior QA Engineer"
        isActive = $true
    } | ConvertTo-Json
    
    $updatedUser = Invoke-RestMethod -Uri "$apiUrl/$($createdUser.id)" -Method PUT -Body $updateData -ContentType "application/json"
    Write-Host "Updated user job title to: $($updatedUser.jobTitle)" -ForegroundColor Green
    
    Write-Host "`n7. Testing DELETE User..." -ForegroundColor Cyan
    $deleteResponse = Invoke-WebRequest -Uri "$apiUrl/$($createdUser.id)" -Method DELETE
    if ($deleteResponse.StatusCode -eq 204) {
        Write-Host "User deleted successfully" -ForegroundColor Green
    }
    
    Write-Host "`nAll tests completed successfully!" -ForegroundColor Green
    
} catch {
    Write-Host "Error occurred: $($_.Exception.Message)" -ForegroundColor Red
    Write-Host "Make sure the API is running and accessible at $baseUrl" -ForegroundColor Yellow
}

Write-Host "`nAPI Testing Complete!" -ForegroundColor Magenta
