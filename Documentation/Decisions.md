Our authentication design
(scope)
Operation	            Who can access it?	           Purpose
POST /api/auth/login	Everyone	                  Authenticate an existing account
POST /api/users	        Administrator only	         Create a user and assign a role



Now:
- IUserService handles creating user accounts.
- IAuthService handles login.
Why does CreateUserAsync() return UserResponse?

Because the administrator is creating an account. We return the created user's account information, not an authentication token.


Why do we need both?
Interface	Implementation	Responsibility
IAuthService	AuthService	Login and JWT generation
IUserService	UserService	Creating user accounts



Imagine someone runs the application for the first time.
- No Administrator exists → create the initial Administrator.
- An Administrator already exists → do not create another initial Administrator.



Exceptions:
Exception name	                     HTTP status	                                  Usage
AppException	                     Depends on child	                Base custom exception
ConflictException	                  409	                            Duplicate account/email
UnauthorizedException	              401	                    Invalid login or inactive account
InvalidOperationException	          500	                         Invalid JWT configuration
FormatException	                      500	                           Invalid Base64 JWT key
Exception	                          500	                             Any unexpected exception


# System Design Decisions

1. **Location Time Zone:** Each location will have its own `TimeZoneId` (e.g., `Asia/Karachi` for Lahore). It identifies the location's time zone and will be stored in the `locations` table.

2. **UTC Timestamps:** Weather readings, sensor readings and alerts will use UTC timestamps for consistent storage and comparison across locations.

3. **Local Time Display:** When displaying timestamps, the application will convert UTC into the location's local time using its `TimeZoneId`.

4. **Weather API Handling:** We will check the weather API's timestamp format (UTC or local time) and convert it correctly to UTC before storing it.