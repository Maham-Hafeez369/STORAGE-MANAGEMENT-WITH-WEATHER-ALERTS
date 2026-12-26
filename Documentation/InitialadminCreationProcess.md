## Initial Administrator Account Setup

### Why is an Initial Administrator Required?

The application does not support public user registration. Only an authenticated Administrator can create new user accounts and assign roles.

However, this creates an initial setup requirement: before anyone can log in as an Administrator, the system needs its first Administrator account.

To solve this, the application provides a one-time initialization method named `CreateInitialAdminAsync()` in `UserService`.

### How to Create the First Administrator

Follow these steps when setting up the application for the first time.

**Step 1: Make sure the database is configured**

- Create the `coldstoredb` database.
- Execute the database schema and seed scripts.
- Ensure the `Roles` table contains the Administrator role with `role_id = 1`.
- Configure the MySQL connection string using User Secrets.

**Step 2: Temporarily add initialization code**

Open `Program.cs` and add the following code immediately after:

```csharp
var app = builder.Build();
```

Add:

```csharp
using (var scope = app.Services.CreateScope())
{
    var userService = scope.ServiceProvider
        .GetRequiredService<IUserService>();

    var request = new CreateUserRequest
    {
        FullName = "System Administrator",
        Email = "admin@example.com",
        Password = "ChangeThisPassword123!",
        RoleId = 1
    };

    await userService.CreateInitialAdminAsync(request);
}
```

Replace the example name, email, and password with your own Administrator credentials before running the application.

**Step 3: Run the application**

From the `CompleteWebApi` project directory, execute:

```powershell
dotnet run
```

The initialization code calls `CreateInitialAdminAsync()`, which:

1. Checks whether an Administrator account already exists.
2. Stops creation if an Administrator already exists.
3. Hashes the supplied password using ASP.NET Core's `PasswordHasher<User>`.
4. Creates the Administrator account with `role_id = 1`.
5. Saves the account in the `users` table.

**Step 4: Remove the temporary initialization code**

After the first Administrator has been created successfully:

- Stop the application.
- Remove the temporary initialization block from `Program.cs`.
- Save the file.
- Run the application again normally.

This prevents the initialization process from running every time the application starts.

**Step 5: Log in as Administrator**

Send a POST request to:

```http
POST /api/auth/login
```

Example request body:

```json
{
  "email": "admin@example.com",
  "password": "YourActualPassword"
}
```

If the credentials are valid, the API returns a JWT access token along with the user's information.

The Administrator can subsequently use this token when accessing protected endpoints.

### Important Notes

- The initial Administrator is created only once.
- Passwords are stored as hashes, never as plain text.
- The JWT is generated during login, not during account creation.
- The temporary initialization code must be removed after successful account creation.
- Never commit real passwords, JWT signing keys, or other secrets to source control.
- New user accounts are intended to be created by authenticated Administrators; public self-registration is not supported.