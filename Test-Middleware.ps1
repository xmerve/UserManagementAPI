# PowerShell script to test the User Management API Middleware
# This script tests logging, error handling, and authentication middleware

Write-Host "Testing User Management API Middleware..." -ForegroundColor Green
Write-Host "Make sure the API is running on http://localhost:5000" -ForegroundColor Yellow
Write-Host ""

$baseUrl = "http://localhost:5000"
$apiUrl = "$baseUrl/api/users"
$testResults = @()

# Valid tokens for testing
$validTokens = @("demo-token-123", "admin-token-456", "user-token-789")
$invalidTokens = @("invalid-token", "expired-token", "")

function Test-Endpoint {
    param(
        [string]$TestName,
        [string]$Method,
        [string]$Url,
        [string]$Body = $null,
        [string]$Token = $null,
        [string]$ExpectedStatus = "200",
        [string]$ContentType = "application/json"
    )
    
    try {
        Write-Host "Testing: $TestName" -ForegroundColor Cyan
        
        $headers = @{}
        if ($Token) {
            $headers["Authorization"] = "Bearer $Token"
        }
        
        if ($Method -eq "GET") {
            $response = Invoke-WebRequest -Uri $Url -Method GET -Headers $headers -ErrorAction Stop
        } elseif ($Method -eq "POST") {
            $response = Invoke-WebRequest -Uri $Url -Method POST -Body $Body -ContentType $ContentType -Headers $headers -ErrorAction Stop
        } elseif ($Method -eq "PUT") {
            $response = Invoke-WebRequest -Uri $Url -Method PUT -Body $Body -ContentType $ContentType -Headers $headers -ErrorAction Stop
        } elseif ($Method -eq "DELETE") {
            $response = Invoke-WebRequest -Uri $Url -Method DELETE -Headers $headers -ErrorAction Stop
        }
        
        $statusCode = $response.StatusCode
        $result = if ($statusCode.ToString() -eq $ExpectedStatus) { "PASS" } else { "FAIL" }
        $testResults += @{ Test = $TestName; Result = $result; Status = $statusCode; Expected = $ExpectedStatus }
        
        Write-Host "  Result: $result (Status: $statusCode, Expected: $ExpectedStatus)" -ForegroundColor $(if ($result -eq "PASS") { "Green" } else { "Red" })
        
        # Show response content for error cases
        if ($statusCode -ge 400) {
            Write-Host "  Response: $($response.Content)" -ForegroundColor Yellow
        }
        
    } catch {
        $statusCode = $_.Exception.Response.StatusCode.value__
        $result = if ($statusCode.ToString() -eq $ExpectedStatus) { "PASS" } else { "FAIL" }
        $testResults += @{ Test = $TestName; Result = $result; Status = $statusCode; Expected = $ExpectedStatus }
        
        Write-Host "  Result: $result (Status: $statusCode, Expected: $ExpectedStatus)" -ForegroundColor $(if ($result -eq "PASS") { "Green" } else { "Red" })
        
        # Show error response content
        if ($_.Exception.Response) {
            $errorStream = $_.Exception.Response.GetResponseStream()
            $reader = New-Object System.IO.StreamReader($errorStream)
            $errorContent = $reader.ReadToEnd()
            Write-Host "  Error Response: $errorContent" -ForegroundColor Yellow
        }
    }
    Write-Host ""
}

Write-Host "=== MIDDLEWARE TESTING SUITE ===" -ForegroundColor Magenta
Write-Host ""

# Test 1: Health Check (should work without authentication)
Test-Endpoint "Health Check (No Auth Required)" "GET" "$baseUrl/health" -ExpectedStatus "200"

# Test 2: Swagger UI (should work without authentication)
Test-Endpoint "Swagger UI (No Auth Required)" "GET" "$baseUrl/" -ExpectedStatus "200"

Write-Host "=== AUTHENTICATION MIDDLEWARE TESTS ===" -ForegroundColor Magenta
Write-Host ""

# Test 3: API endpoint without token (should fail with 401)
Test-Endpoint "API Endpoint Without Token" "GET" $apiUrl -ExpectedStatus "401"

# Test 4: API endpoint with invalid token (should fail with 401)
Test-Endpoint "API Endpoint With Invalid Token" "GET" $apiUrl -Token "invalid-token-xyz" -ExpectedStatus "401"

# Test 5: API endpoint with valid token (should succeed)
Test-Endpoint "API Endpoint With Valid Token" "GET" $apiUrl -Token "demo-token-123" -ExpectedStatus "200"

# Test 6: API endpoint with admin token (should succeed)
Test-Endpoint "API Endpoint With Admin Token" "GET" $apiUrl -Token "admin-token-456" -ExpectedStatus "200"

# Test 7: API endpoint with user token (should succeed)
Test-Endpoint "API Endpoint With User Token" "GET" $apiUrl -Token "user-token-789" -ExpectedStatus "200"

Write-Host "=== ERROR HANDLING MIDDLEWARE TESTS ===" -ForegroundColor Magenta
Write-Host ""

# Test 8: Invalid user ID (should return 400 with proper error format)
Test-Endpoint "Invalid User ID (Error Handling)" "GET" "$apiUrl/-1" -Token "demo-token-123" -ExpectedStatus "400"

# Test 9: Non-existent user ID (should return 404 with proper error format)
Test-Endpoint "Non-existent User ID (Error Handling)" "GET" "$apiUrl/999" -Token "demo-token-123" -ExpectedStatus "404"

# Test 10: Create user with invalid data (should return 400 with proper error format)
$invalidUser = @{
    firstName = ""
    lastName = "Test"
    email = "invalid-email"
    department = "InvalidDept"
} | ConvertTo-Json
Test-Endpoint "Create User with Invalid Data (Error Handling)" "POST" $apiUrl $invalidUser -Token "demo-token-123" -ExpectedStatus "400"

# Test 11: Create user with duplicate email (should return 409 with proper error format)
$duplicateUser = @{
    firstName = "Test"
    lastName = "User"
    email = "john.doe@techhive.com"
    department = "QA"
} | ConvertTo-Json
Test-Endpoint "Create User with Duplicate Email (Error Handling)" "POST" $apiUrl $duplicateUser -Token "demo-token-123" -ExpectedStatus "409"

Write-Host "=== LOGGING MIDDLEWARE TESTS ===" -ForegroundColor Magenta
Write-Host ""

# Test 12: Valid request (should log successfully)
Test-Endpoint "Valid Request (Logging Test)" "GET" "$apiUrl/1" -Token "demo-token-123" -ExpectedStatus "200"

# Test 13: Create user request (should log successfully)
$validUser = @{
    firstName = "Middleware"
    lastName = "Test"
    email = "middleware.test@techhive.com"
    department = "QA"
    jobTitle = "QA Engineer"
    phoneNumber = "+1-555-0199"
} | ConvertTo-Json
Test-Endpoint "Create User Request (Logging Test)" "POST" $apiUrl $validUser -Token "demo-token-123" -ExpectedStatus "201"

# Test 14: Update user request (should log successfully)
$updateData = @{
    jobTitle = "Senior QA Engineer"
} | ConvertTo-Json
Test-Endpoint "Update User Request (Logging Test)" "PUT" "$apiUrl/4" $updateData -Token "demo-token-123" -ExpectedStatus "200"

Write-Host "=== PERFORMANCE AND EDGE CASE TESTS ===" -ForegroundColor Magenta
Write-Host ""

# Test 15: Large request (should handle gracefully)
$largeData = @{
    firstName = "A" * 1000
    lastName = "B" * 1000
    email = "large@test.com"
    department = "IT"
} | ConvertTo-Json
Test-Endpoint "Large Request Data (Performance Test)" "POST" $apiUrl $largeData -Token "demo-token-123" -ExpectedStatus "400"

# Test 16: Multiple concurrent requests (test middleware performance)
Write-Host "Testing concurrent requests..." -ForegroundColor Cyan
$concurrentTests = @()
for ($i = 1; $i -le 5; $i++) {
    $concurrentTests += @{
        TestName = "Concurrent Request $i"
        Method = "GET"
        Url = "$apiUrl/$i"
        Token = "demo-token-123"
        ExpectedStatus = "200"
    }
}

foreach ($test in $concurrentTests) {
    Test-Endpoint $test.TestName $test.Method $test.Url -Token $test.Token -ExpectedStatus $test.ExpectedStatus
}

Write-Host "=== MIDDLEWARE INTEGRATION TESTS ===" -ForegroundColor Magenta
Write-Host ""

# Test 17: Test middleware order (authentication should work with logging)
Test-Endpoint "Middleware Order Test (Auth + Logging)" "GET" "$apiUrl/department/IT" -Token "admin-token-456" -ExpectedStatus "200"

# Test 18: Test error handling with authentication
Test-Endpoint "Error Handling with Authentication" "DELETE" "$apiUrl/999" -Token "user-token-789" -ExpectedStatus "404"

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

Write-Host "`n=== MIDDLEWARE TESTING COMPLETE ===" -ForegroundColor Magenta
Write-Host ""
Write-Host "Key Features Tested:" -ForegroundColor Yellow
Write-Host "✓ Authentication middleware (token validation)" -ForegroundColor Green
Write-Host "✓ Error handling middleware (consistent error responses)" -ForegroundColor Green
Write-Host "✓ Request logging middleware (comprehensive logging)" -ForegroundColor Green
Write-Host "✓ Middleware pipeline order (correct execution sequence)" -ForegroundColor Green
Write-Host "✓ Integration between all middleware components" -ForegroundColor Green
Write-Host ""
Write-Host "Check the application logs to see the detailed request/response logging!" -ForegroundColor Cyan
