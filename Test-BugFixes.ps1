# PowerShell script to test the debugged User Management API
# This script tests all the bug fixes and improvements made to the API

Write-Host "Testing Debugged User Management API..." -ForegroundColor Green
Write-Host "Make sure the API is running on http://localhost:5000" -ForegroundColor Yellow
Write-Host ""

$baseUrl = "http://localhost:5000"
$apiUrl = "$baseUrl/api/users"
$testResults = @()

function Test-Endpoint {
    param(
        [string]$TestName,
        [string]$Method,
        [string]$Url,
        [string]$Body = $null,
        [string]$ExpectedStatus = "200",
        [string]$ContentType = "application/json"
    )
    
    try {
        Write-Host "Testing: $TestName" -ForegroundColor Cyan
        
        if ($Method -eq "GET") {
            $response = Invoke-WebRequest -Uri $Url -Method GET -ErrorAction Stop
        } elseif ($Method -eq "POST") {
            $response = Invoke-WebRequest -Uri $Url -Method POST -Body $Body -ContentType $ContentType -ErrorAction Stop
        } elseif ($Method -eq "PUT") {
            $response = Invoke-WebRequest -Uri $Url -Method PUT -Body $Body -ContentType $ContentType -ErrorAction Stop
        } elseif ($Method -eq "DELETE") {
            $response = Invoke-WebRequest -Uri $Url -Method DELETE -ErrorAction Stop
        }
        
        $statusCode = $response.StatusCode
        $result = if ($statusCode.ToString() -eq $ExpectedStatus) { "PASS" } else { "FAIL" }
        $testResults += @{ Test = $TestName; Result = $result; Status = $statusCode; Expected = $ExpectedStatus }
        
        Write-Host "  Result: $result (Status: $statusCode, Expected: $ExpectedStatus)" -ForegroundColor $(if ($result -eq "PASS") { "Green" } else { "Red" })
        
    } catch {
        $statusCode = $_.Exception.Response.StatusCode.value__
        $result = if ($statusCode.ToString() -eq $ExpectedStatus) { "PASS" } else { "FAIL" }
        $testResults += @{ Test = $TestName; Result = $result; Status = $statusCode; Expected = $ExpectedStatus }
        
        Write-Host "  Result: $result (Status: $statusCode, Expected: $ExpectedStatus)" -ForegroundColor $(if ($result -eq "PASS") { "Green" } else { "Red" })
    }
    Write-Host ""
}

# Test 1: Health Check
Test-Endpoint "Health Check" "GET" "$baseUrl/health" -ExpectedStatus "200"

# Test 2: Get All Users
Test-Endpoint "Get All Users" "GET" $apiUrl -ExpectedStatus "200"

# Test 3: Get User by Valid ID
Test-Endpoint "Get User by Valid ID" "GET" "$apiUrl/1" -ExpectedStatus "200"

# Test 4: Get User by Invalid ID (negative)
Test-Endpoint "Get User by Invalid ID (negative)" "GET" "$apiUrl/-1" -ExpectedStatus "400"

# Test 5: Get User by Invalid ID (zero)
Test-Endpoint "Get User by Invalid ID (zero)" "GET" "$apiUrl/0" -ExpectedStatus "400"

# Test 6: Get User by Non-existent ID
Test-Endpoint "Get User by Non-existent ID" "GET" "$apiUrl/999" -ExpectedStatus "404"

# Test 7: Get Users by Valid Department
Test-Endpoint "Get Users by Valid Department" "GET" "$apiUrl/department/IT" -ExpectedStatus "200"

# Test 8: Get Users by Invalid Department (empty)
Test-Endpoint "Get Users by Invalid Department (empty)" "GET" "$apiUrl/department/" -ExpectedStatus "400"

# Test 9: Create User with Valid Data
$validUser = @{
    firstName = "Test"
    lastName = "User"
    email = "test.user@techhive.com"
    department = "QA"
    jobTitle = "QA Engineer"
    phoneNumber = "+1-555-0126"
} | ConvertTo-Json
Test-Endpoint "Create User with Valid Data" "POST" $apiUrl $validUser -ExpectedStatus "201"

# Test 10: Create User with Invalid Data (empty first name)
$invalidUser1 = @{
    firstName = ""
    lastName = "User"
    email = "invalid.user@techhive.com"
    department = "QA"
} | ConvertTo-Json
Test-Endpoint "Create User with Empty First Name" "POST" $apiUrl $invalidUser1 -ExpectedStatus "400"

# Test 11: Create User with Invalid Data (invalid email)
$invalidUser2 = @{
    firstName = "Test"
    lastName = "User"
    email = "invalid-email"
    department = "QA"
} | ConvertTo-Json
Test-Endpoint "Create User with Invalid Email" "POST" $apiUrl $invalidUser2 -ExpectedStatus "400"

# Test 12: Create User with Invalid Data (invalid department)
$invalidUser3 = @{
    firstName = "Test"
    lastName = "User"
    email = "invalid.dept@techhive.com"
    department = "InvalidDepartment"
} | ConvertTo-Json
Test-Endpoint "Create User with Invalid Department" "POST" $apiUrl $invalidUser3 -ExpectedStatus "400"

# Test 13: Create User with Invalid Data (special characters in name)
$invalidUser4 = @{
    firstName = "Test123"
    lastName = "User"
    email = "special.char@techhive.com"
    department = "QA"
} | ConvertTo-Json
Test-Endpoint "Create User with Special Characters in Name" "POST" $apiUrl $invalidUser4 -ExpectedStatus "400"

# Test 14: Create User with Duplicate Email
Test-Endpoint "Create User with Duplicate Email" "POST" $apiUrl $validUser -ExpectedStatus "409"

# Test 15: Create User with Invalid Phone Number
$invalidUser5 = @{
    firstName = "Test"
    lastName = "User"
    email = "invalid.phone@techhive.com"
    department = "QA"
    phoneNumber = "123"
} | ConvertTo-Json
Test-Endpoint "Create User with Invalid Phone Number" "POST" $apiUrl $invalidUser5 -ExpectedStatus "400"

# Test 16: Update User with Valid Data
$updateData = @{
    jobTitle = "Senior QA Engineer"
    isActive = $true
} | ConvertTo-Json
Test-Endpoint "Update User with Valid Data" "PUT" "$apiUrl/4" $updateData -ExpectedStatus "200"

# Test 17: Update User with Invalid ID
Test-Endpoint "Update User with Invalid ID" "PUT" "$apiUrl/-1" $updateData -ExpectedStatus "400"

# Test 18: Update User with Non-existent ID
Test-Endpoint "Update User with Non-existent ID" "PUT" "$apiUrl/999" $updateData -ExpectedStatus "404"

# Test 19: Update User with Invalid Department
$invalidUpdate = @{
    department = "InvalidDepartment"
} | ConvertTo-Json
Test-Endpoint "Update User with Invalid Department" "PUT" "$apiUrl/4" $invalidUpdate -ExpectedStatus "400"

# Test 20: Delete User with Valid ID
Test-Endpoint "Delete User with Valid ID" "DELETE" "$apiUrl/4" -ExpectedStatus "204"

# Test 21: Delete User with Invalid ID
Test-Endpoint "Delete User with Invalid ID" "DELETE" "$apiUrl/-1" -ExpectedStatus "400"

# Test 22: Delete User with Non-existent ID
Test-Endpoint "Delete User with Non-existent ID" "DELETE" "$apiUrl/999" -ExpectedStatus "404"

# Test 23: Create User with Null Body
Test-Endpoint "Create User with Null Body" "POST" $apiUrl $null -ExpectedStatus "400"

# Test 24: Update User with Null Body
Test-Endpoint "Update User with Null Body" "PUT" "$apiUrl/1" $null -ExpectedStatus "400"

Write-Host "Test Summary:" -ForegroundColor Magenta
Write-Host "=============" -ForegroundColor Magenta

$passCount = ($testResults | Where-Object { $_.Result -eq "PASS" }).Count
$failCount = ($testResults | Where-Object { $_.Result -eq "FAIL" }).Count
$totalCount = $testResults.Count

Write-Host "Total Tests: $totalCount" -ForegroundColor White
Write-Host "Passed: $passCount" -ForegroundColor Green
Write-Host "Failed: $failCount" -ForegroundColor Red
Write-Host "Success Rate: $([math]::Round(($passCount / $totalCount) * 100, 2))%" -ForegroundColor Yellow

Write-Host "`nDetailed Results:" -ForegroundColor Magenta
foreach ($result in $testResults) {
    $color = if ($result.Result -eq "PASS") { "Green" } else { "Red" }
    Write-Host "  $($result.Test): $($result.Result) (Status: $($result.Status), Expected: $($result.Expected))" -ForegroundColor $color
}

Write-Host "`nAPI Debugging and Optimization Complete!" -ForegroundColor Magenta
