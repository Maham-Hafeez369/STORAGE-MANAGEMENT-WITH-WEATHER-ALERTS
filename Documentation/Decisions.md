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