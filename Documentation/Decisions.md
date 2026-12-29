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