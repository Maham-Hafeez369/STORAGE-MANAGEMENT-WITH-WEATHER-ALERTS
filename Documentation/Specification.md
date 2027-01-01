# Cold Storage Management with Weather Alerts

## What the system does
A company has cold storage rooms in different cities. Each room must stay within a safe temperature and humidity range. This system manages the rooms and stock, and warns staff when conditions are unsafe.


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




# Storage Management with Weather Alerts: Specification


## 1. What the system does
A company runs cold storage rooms in several cities. Each room must stay within a temperature and humidity range. The system manages locations, rooms, products and stock, fetches outside weather for each location, and warns staff about unsafe conditions through an API.

## 2. Users
| Role | Responsibility |
|---|---|
| Administrator | Creates users, managers and locations |
| Location Manager | Looks after one location and its rooms; receives weather notifications |
| Room Operator | Records stock and handles room alerts |

The brief asks for a "regional manager". We call this role Location Manager because each manager is responsible for one location.

## 3. Scope
| Area | Status |
|---|---|
| Login with JWT | Built |
| Create and list managers | Built |
| Create and list locations | Built |
| Create rooms | Built (all room endpoints are Administrator only for now) |
| Fetch weather, save current readings | Built |
| Current and forecast weather notifications | Built (no endpoint to read them yet) |
| Create room operators | Planned |
| Update, delete, activate and deactivate master data | Planned |
| Room requirements, products, stock in and out, room contents | Planned |
| Room alerts: raise, list, filter, acknowledge, resolve | Planned |

**Out of scope:** front-end application, email or SMS, controlling cooling machines, physical sensor hardware.

## 4. Assumptions
- One location has one manager, and one manager has one location.
- Sensor readings are entered through the API or seed data; no real sensors are connected.
- One weather reading describes the outside conditions for the whole location.
- The system runs as a single instance.

## 5. Data model and reasons
| Decision | Reason |
|---|---|
| Rooms belong to a location | Rooms on one site share the same outside weather |
| `manager` and `operator` tables | A location or room can only point to a user with the right role |
| Requirements have effective dates | Old alerts stay explainable after limits change |
| Stock is stored only as movements | Current stock is derived, so it cannot be edited directly |
| Alerts (rooms) are separate from notifications (locations) | A room measurement and an outside weather event are different facts |
| Rows are deactivated when they have history | History is needed for audit |

Products still need a **unit of measure** column, which the brief requires.

## 6. Technology choices
| Choice | Why |
|---|---|
| ASP.NET Core Web API (C#) | Required; built-in dependency injection and authentication |
| MySQL 8 | Relational data with foreign keys and constraints |
| Dapper with repository interfaces | Required; we write and control the SQL |
| `BackgroundService` scheduler | Built into .NET; enough for one job in one instance |
| Typed `HttpClient` (`AddHttpClient`) | Reuses connections and is easy to inject |
| Open-Meteo | Free, no API key, gives current and hourly data |
| JWT and role authorization | Stateless login with role checks |
| Swagger | Live API documentation served by the application |

## 7. Alerting rules
### Weather notifications (built)
| Event | Condition | Severity |
|---|---|---|
| ExtremeHeat | Temperature above 40 °C | CRITICAL |
| ExtremeCold | Temperature below 5 °C | WARNING |
| Storm | Weather code 95, 96 or 99 | CRITICAL |

Each rule is checked for the current reading (`CURRENT`) and for the next 24 hours (`FORECAST`).

### Room alerts (planned)
| Condition | Severity |
|---|---|
| Temperature outside the room limit by up to 2 °C, or humidity by up to 5 points | WARNING |
| Further outside the limit | CRITICAL |

### Weather threat to a room (proposed, required by the brief)
| Condition | Severity |
|---|---|
| Extreme heat now or forecast, and room temperature within 2 °C of its maximum | WARNING |
| Extreme cold now or forecast, and room temperature within 2 °C of its minimum | WARNING |
| Either event, and the room is already outside its limit | CRITICAL |

These alerts must store the weather reading that caused them.

## 8. The problems in the brief
**The weather service fails.** Built: timeouts, network errors and bad responses are logged, and the next attempt is 30 minutes later. Notifications are left unchanged. Planned: after 3 hours without fresh data, mark weather information as stale.

**Alert storms.** Built: only one active notification per location, event and scope. It ends when the condition is no longer true. Planned for room alerts: one unresolved alert per room and rule (the database enforces this), no repeats while unresolved, states Open, Acknowledged, Resolved, with the user, time and note saved on acknowledgement.

**Forecast against actual.** Built: both are reported separately. A forecast notification ends when no hour in the next 24 still matches, even if the event never happened. The row stays as history.

**Time zones.** Decision: store UTC and show local time. Not yet applied everywhere: `fetched_at` and `ended_at` are UTC, `applicable_at` is location time, and `created_at` is database server time.

**Delivery.** Consumers poll the API once a minute. This is simple and needs no subscriber list, but adds up to a minute of delay and repeated requests. The endpoints are planned.

**Scale.** We make one call per location, not per room. At 30-minute intervals that is 48 calls per location per day. 200 rooms with one call each would be 9,600 a day; the same rooms in 10 locations need 480.

**Audit.** Notifications are ended, not deleted. Current ones link to the saved reading. Forecast data is not saved, so a forecast notification cannot yet be fully explained. Planned: save the forecast reading that triggered it. Room alerts will keep the sensor reading, requirement and rule.

## 9. Risks
| Risk | Response |
|---|---|
| Weather service down or rate limiting | Log, retry, mark data as stale |
| One failed check skips the others for a location | Handle errors separately for each check |
| Fixed thresholds do not suit every city or season | Move thresholds to configuration |
| Two copies of the app create duplicate notifications | Run one instance, or add a unique database constraint |
| Readings table keeps growing | Archive old readings that no alert or notification uses |
| Secrets pushed to Git | Keep them in user secrets |

## 10. Changes from the first design
| Change | Reason |
|---|---|
| Room alerts come from sensor readings; weather produces notifications | Outside weather is not the temperature inside a room |
| Forecast is kept in memory | Less data to store; this weakens audit (see section 8) |

