# Cold Storage Management with Weather Alerts

## What the system does
A company has cold storage rooms in different cities. Each room must stay within a safe temperature and humidity range. This system manages the rooms and stock, and warns staff when conditions are unsafe.

## Users
| Role | What they do |
|---|---|
| Administrator | Creates users and locations |
| Location Manager | Manages rooms and gets weather warnings |
| Room Operator | Manages products and stock, and handles room alerts |

## Scope
**Included:** locations, rooms, products, stock, weather warnings, room alerts, login.
**Not included:** front-end app, email or SMS, control of cooling machines.

## Technology
| Tool | Why we use it |
|---|---|
| ASP.NET Core (C#) | To build the API |
| MySQL | To store the data |
| Dapper | To run our SQL queries |
| JWT | For secure login |
| Swagger | To document and test the API |
| Open-Meteo | Free weather data |

## How the code is organised
```mermaid
flowchart LR
  A[Controller] --> B[Service] --> C[Repository] --> D[(MySQL)]
```
- **Controller:** receives the request.
- **Service:** checks the rules.
- **Repository:** reads and writes the database.

## Database
![ERD](DB%20design/ERD/ERD_v4.png)

- A location has many rooms.
- Stock is recorded as IN and OUT movements.
- An alert is about a room, based on a sensor reading.
- A notification is about the weather at a location.

## Alerts
| Level | When |
|---|---|
| Warning | Slightly outside the limit (up to 2 °C or 5% humidity) |
| Critical | Further outside the limit |

An alert goes from **Open** to **Acknowledged** to **Resolved**. The same alert is not created again while one is unresolved.

## Weather (planned)
1. The system sends the location's coordinates to Open-Meteo.
2. It receives current and next 24 hour weather.
3. It saves the data.
4. If the weather is risky for a room, it notifies the manager.

## Important situations
| Situation | Our plan |
|---|---|
| Weather service is down | Try again, and use the last saved data for up to 3 hours |
| Too many alerts | Only one unresolved alert per room and rule |
| Forecast and actual weather | A forecast gives a notification; a real sensor reading gives an alert |
| Time zones | Save in UTC and show in local time |
| How others get alerts | They check the API every minute |
| Many rooms | One weather request per location, not per room |
| Checking old alerts | Alerts and readings are kept, not deleted |

## Changes from the original specification
Alerts are linked to sensor readings, and weather is handled separately through notifications. Products do not have a unit of measure yet.

## Current progress
**Built:** login, user and manager creation, location creation, room creation.
**In review:** product creation.
**Planned:** other operations, stock, weather, alerts.
