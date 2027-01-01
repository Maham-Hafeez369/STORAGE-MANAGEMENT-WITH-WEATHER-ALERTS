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




Event	Condition
ExtremeHeat	Temperature > 40°C
ExtremeCold	Temperature < 5°C
Storm	Weather code is 95, 96, or 99


What happens when a current event is triggered?
We need two operations:
1. Create notification — when an event is triggered and no active notification exists.
2. Deactivate notification — when an event is no longer triggered but an active notification exists.


- Triggered + no active notification → create.
- Triggered + existing active notification → keep it active.
- Not triggered + existing active notification → deactivate.




                  Check event condition
                          |
                  Is isTriggered true?
                    /           \
                  YES            NO
                   |              |
          Active notification?  Active notification?
              /      \             /      \
            YES      NO          YES      NO
             |        |           |        |
           Keep    Create     Deactivate  Do nothing
           it      new one    existing
