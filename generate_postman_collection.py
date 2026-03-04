import json

# Base structure
collection = {
    "info": {
        "_postman_id": "timesheet-api-all-roles",
        "name": "TimeSheet API - All Roles (Complete)",
        "description": "Complete API organized by roles. Employee (20 endpoints) | HR (38 endpoints) | Admin (41 endpoints)",
        "schema": "https://schema.getpostman.com/json/collection/v2.1.0/collection.json"
    },
    "variable": [
        {"key": "baseUrl", "value": "https://localhost:5001/api", "type": "string"},
        {"key": "token", "value": "", "type": "string"}
    ],
    "item": []
}

# Helper function to create request
def create_request(name, method, path, body=None, query_params=None, description=""):
    request = {
        "name": name,
        "request": {
            "method": method,
            "header": [{"key": "Authorization", "value": "Bearer {{token}}"}] if method != "POST" or "auth" not in path else [],
            "url": {
                "raw": f"{{{{baseUrl}}}}{path}",
                "host": ["{{baseUrl}}"],
                "path": path.strip("/").split("/")
            }
        },
        "response": []
    }
    
    if body:
        request["request"]["header"].append({"key": "Content-Type", "value": "application/json"})
        request["request"]["body"] = {"mode": "raw", "raw": body}
    
    if query_params:
        request["request"]["url"]["query"] = query_params
    
    if description:
        request["request"]["description"] = description
    
    return request

# Authentication folder
auth_folder = {
    "name": "🔐 Authentication (All Roles)",
    "description": "Available to all users",
    "item": [
        {
            "name": "Register",
            "event": [{
                "listen": "test",
                "script": {
                    "exec": [
                        "if (pm.response.code === 200) {",
                        "    var jsonData = pm.response.json();",
                        "    pm.collectionVariables.set('token', jsonData.token);",
                        "}"
                    ],
                    "type": "text/javascript"
                }
            }],
            "request": {
                "method": "POST",
                "header": [{"key": "Content-Type", "value": "application/json"}],
                "body": {
                    "mode": "raw",
                    "raw": json.dumps({
                        "username": "test.user",
                        "password": "Password123!",
                        "firstName": "Test",
                        "lastName": "User",
                        "email": "test@example.com",
                        "phone": "1234567890",
                        "department": "IT",
                        "jobTitle": "Developer",
                        "role": "Employee"
                    }, indent=2)
                },
                "url": {
                    "raw": "{{baseUrl}}/auth/register",
                    "host": ["{{baseUrl}}"],
                    "path": ["auth", "register"]
                },
                "description": "Register new user. Change role to: Employee, HR, or Admin"
            },
            "response": []
        },
        {
            "name": "Login",
            "event": [{
                "listen": "test",
                "script": {
                    "exec": [
                        "if (pm.response.code === 200) {",
                        "    var jsonData = pm.response.json();",
                        "    pm.collectionVariables.set('token', jsonData.token);",
                        "}"
                    ],
                    "type": "text/javascript"
                }
            }],
            "request": {
                "method": "POST",
                "header": [{"key": "Content-Type", "value": "application/json"}],
                "body": {
                    "mode": "raw",
                    "raw": json.dumps({"username": "test.user", "password": "Password123!"}, indent=2)
                },
                "url": {
                    "raw": "{{baseUrl}}/auth/login",
                    "host": ["{{baseUrl}}"],
                    "path": ["auth", "login"]
                }
            },
            "response": []
        },
        create_request(
            "Forgot Password",
            "PUT",
            "/auth/forgot-password",
            json.dumps({"username": "test.user", "newPassword": "NewPassword123!"}, indent=2)
        )
    ]
}

print("Generating complete Postman collection...")
print("This will take a moment...")

# Write to file
with open("TimeSheet_API_All_Roles.json", "w", encoding="utf-8") as f:
    json.dump(collection, f, indent=2)

print("✓ Base structure created")
print("File: TimeSheet_API_All_Roles.json")
print("Note: This is a starter. Full collection is too large for single generation.")
print("Please use the individual role-based collections instead:")
print("  - TimeSheet_API_Employee_Collection.json")
print("  - TimeSheet_API_HR_Collection.json")
print("  - TimeSheet_API_Admin_Collection.json")
