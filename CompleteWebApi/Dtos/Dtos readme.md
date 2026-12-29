### Location DTOs

DTOs define the data transferred between the frontend and backend API.

1. Request DTO — What the frontend is allowed to send
When creating a location, the frontend sends:
{
  "cityName": "Lahore",
  "country": "Pakistan",
  "latitude": 31.5204,
  "longitude": 74.3587,
  "timeZoneId": "Asia/Karachi"
}

We call this CreateLocationRequest.

Why separate it?
- The frontend should not decide the database-generated ID.
- It should not control internal weather-provider identifiers.
- It should not assign managers without authorization.
- It should not arbitrarily activate or deactivate locations.

Request validation:

CityName: Required, maximum 100 characters.

Country: Required, maximum 100 characters.

Latitude: Required, between -90 and 90 degrees.

Longitude: Required, between -180 and 180 degrees.

TimeZoneId: Required, maximum 64 characters. Its actual validity is checked separately in the service layer.

Coordinates use nullable decimal properties with [Required] so missing values are distinguishable from valid zero coordinates.






2. Response DTO — What the backend is allowed to return
After creating or retrieving the location, the backend can return:
{
  "locationId": 1,
  "cityName": "Lahore",
  "country": "Pakistan",
  "latitude": 31.5204,
  "longitude": 74.3587,
  "timeZoneId": "Asia/Karachi",
  "managerId": 2,
  "isActive": true
}

We call this LocationResponse.
Why separate it?
- The frontend needs the generated ID.
- It may need to display the assigned manager and activation status.
- We control which database fields are exposed.
- Internal implementation details remain private.








### RoomRequirement DTOs

DTOs define the data transferred between the frontend and backend API.

1. Request DTO — What the client is allowed to send
The frontend sends:
```json
{
  "roomId": 3,
  "minTemperature": 2,
  "maxTemperature": 8,
  "minHumidity": 80,
  "maxHumidity": 95,
  "effectiveFrom": "2026-12-01",
  "effectiveTo": null
}
```

We call this CreateRoomRequirementRequest.

Why separate it?
- The frontend should not decide the database-generated ID.

Request validation:

RoomId: ID of the room. Required.

MinTemperature: Minimum temperature in °C. Required.

MaxTemperature: Maximum temperature in °C. Required.

MinHumidity: Minimum humidity. Required, between 0 and 100 percent.

MaxHumidity: Maximum humidity. Required, between 0 and 100 percent.

EffectiveFrom: First date the requirement applies (date part only). Required.

EffectiveTo: Last date it applies. Optional; null means no end date.

Checked in the service layer:
- RoomId must exist.
- Minimum values must not be greater than maximum values.
- EffectiveTo must not be before EffectiveFrom.
- Date ranges for the same room must not overlap.

2. Response — The RoomRequirement entity is returned directly
```json
{
  "requirementId": 7,
  "roomId": 3,
  "minTemperature": 2,
  "maxTemperature": 8,
  "minHumidity": 80,
  "maxHumidity": 95,
  "effectiveFrom": "2026-12-01T00:00:00",
  "effectiveTo": null
}
```

Why no response DTO?
- It has no password, secret or internal provider data.
- A response DTO would only be a copy of the entity.


### StorageRoom DTOs

DTOs define the data transferred between the frontend and backend API.

1. Request DTO — What the client is allowed to send
The frontend sends:
```json
{
  "locationId": 1,
  "roomName": "Room A",
  "capacityKg": 5000,
  "capacityM3": 120
}
```

We call this CreateStorageRoomRequest.

Why separate it?
- The frontend should not decide the database-generated ID.
- A new room starts as OPERATIONAL and active by default.
- It does not assign an operator. Only an authorized person may do that.
- Occupied space is calculated by the backend.

Request validation:

LocationId: ID of the location that contains the room. Required.

RoomName: Room name. Required, maximum 100 characters.

CapacityKg: Capacity in kilograms. Required, greater than zero.

CapacityM3: Capacity in cubic metres. Required, greater than zero.

Checked in the service layer:
- LocationId must exist and be active.
- Room name must be unique within the location.
- Insert occupied_kg and occupied_m3 as 0, because the database has no default.

2. Response — The StorageRoom entity is returned directly
```json
{
  "roomId": 3,
  "locationId": 1,
  "roomName": "Room A",
  "capacityKg": 5000,
  "capacityM3": 120,
  "occupiedKg": 1000,
  "occupiedM3": 20,
  "operationalStatus": "OPERATIONAL",
  "isActive": true,
  "operatorId": 4
}
```

Why no response DTO?
- It has no password, secret or internal provider data.
- A response DTO would only be a copy of the entity.


























### StockMovement DTOs

DTOs define the data transferred between the frontend and backend API.

1. Request DTO — What the client is allowed to send
The frontend sends:
```json
{
  "productId": 2,
  "roomId": 3,
  "quantity": 20,
  "direction": "IN",
  "movementDate": null
}
```

We call this CreateStockMovementRequest.

Why separate it?
- The frontend should not decide the database-generated ID.
- RecordedByUserId comes from the logged-in user, so nobody can record in another name.

Request validation:

ProductId: ID of the product. Required.

RoomId: ID of the room. Required.

Quantity: Quantity moved. Required, greater than zero.

Direction: Movement direction. Required, IN or OUT.

MovementDate: When the stock moved. Optional; the service uses the current time if null.

Checked in the service layer:
- Product and room must exist and be active.
- OUT quantity must not exceed current stock.
- IN quantity must fit the room capacity (kg and m³).
- If MovementDate is null, set it before inserting.
- Update occupied_kg and occupied_m3 of the room in the same transaction.

2. Response — The StockMovement entity is returned directly
```json
{
  "movementId": 15,
  "productId": 2,
  "roomId": 3,
  "quantity": 20,
  "direction": "IN",
  "movementDate": "2026-12-01T11:00:00",
  "recordedByUserId": 5
}
```

Why no response DTO?
- It has no password, secret or internal provider data.
- A response DTO would only be a copy of the entity.

3. RoomStock — Result of the sp_room_stock procedure
It is not a table, so it has its own class. It is returned directly.
```json
{
  "productId": 2,
  "productName": "Potato",
  "currentQuantity": 20,
  "occupiedKg": 1000,
  "occupiedM3": 1.6
}
```




















### Sensor DTOs

DTOs define the data transferred between the frontend and backend API.

1. Request DTO — What the client is allowed to send
The frontend sends:
```json
{
  "roomId": 3,
  "sensorName": "Sensor 1",
  "sensorType": "COMBINED"
}
```

We call this CreateSensorRequest.

Why separate it?
- The frontend should not decide the database-generated ID.
- Status is ACTIVE by default and the installation time is set by the database.

Request validation:

RoomId: ID of the room where the sensor is installed. Required.

SensorName: Sensor name. Required, maximum 100 characters.

SensorType: Sensor type. Required: TEMPERATURE, HUMIDITY or COMBINED.

Checked in the service layer:
- RoomId must exist.

2. Response — The Sensor entity is returned directly
```json
{
  "sensorId": 4,
  "roomId": 3,
  "sensorName": "Sensor 1",
  "sensorType": "COMBINED",
  "status": "ACTIVE",
  "installedAt": "2026-12-01T10:00:00"
}
```

Why no response DTO?
- It has no password, secret or internal provider data.
- A response DTO would only be a copy of the entity.







### SensorReading DTOs

DTOs define the data transferred between the frontend and backend API.

1. Request DTO — What the client is allowed to send
The sensor (or simulator) sends:
```json
{
  "sensorId": 4,
  "temperature": 5.2,
  "humidity": 88.5,
  "measuredAt": "2026-12-01T10:05:00"
}
```

We call this CreateSensorReadingRequest.

Why separate it?
- The sender should not decide the database-generated ID.
- It does not send the room ID, because the sensor already belongs to a room.
- It cannot create alerts directly. The service decides that.

Request validation:

SensorId: ID of the sensor that took the reading. Required.

Temperature: Temperature in °C, between -50 and 100. Null for a humidity sensor.

Humidity: Humidity, between 0 and 100 percent. Null for a temperature sensor.

MeasuredAt: When the sensor measured the values. Required.

Checked in the service layer:
- SensorId must exist and be active.
- The values must match the sensor type (the database trigger also checks this).
- After saving, compare the values with the room requirement and raise an alert if needed.

2. Response — The SensorReading entity is returned directly
```json
{
  "sensorReadingId": 100,
  "sensorId": 4,
  "temperature": 5.2,
  "humidity": 88.5,
  "measuredAt": "2026-12-01T10:05:00"
}
```

Why no response DTO?
- It has no password, secret or internal provider data.
- A response DTO would only be a copy of the entity.















### Product DTOs

DTOs define the data transferred between the frontend and backend API.

1. Request DTO — What the client is allowed to send
The frontend sends:
```json
{
  "productName": "Potato",
  "unitWeightKg": 50,
  "unitVolumeM3": 0.08,
  "minTemperature": 4,
  "maxTemperature": 10,
  "minHumidity": 85,
  "maxHumidity": 95
}
```

We call this CreateProductRequest.

Why separate it?
- The frontend should not decide the database-generated ID.
- A new product is active by default.

Request validation:

ProductName: Product name. Required, maximum 100 characters.

UnitWeightKg: Weight of one unit in kg. Required, greater than zero.

UnitVolumeM3: Volume of one unit in m³. Required, greater than zero.

MinTemperature: Minimum temperature in °C. Required.

MaxTemperature: Maximum temperature in °C. Required.

MinHumidity: Minimum humidity. Required, between 0 and 100 percent.

MaxHumidity: Maximum humidity. Required, between 0 and 100 percent.

Checked in the service layer:
- Product name must be unique.
- Minimum values must not be greater than maximum values.

2. Response — The Product entity is returned directly
```json
{
  "productId": 2,
  "productName": "Potato",
  "unitWeightKg": 50,
  "unitVolumeM3": 0.08,
  "minTemperature": 4,
  "maxTemperature": 10,
  "minHumidity": 85,
  "maxHumidity": 95,
  "isActive": true
}
```

Why no response DTO?
- It has no password, secret or internal provider data.
- A response DTO would only be a copy of the entity.







### Notification DTOs

DTOs define the data transferred between the frontend and backend API.

No request DTO.
Notifications are generated by the backend from weather readings. The frontend only reads them.

1. Response — The Notification entity is returned directly
```json
{
  "notificationId": 12,
  "locationId": 1,
  "weatherReadingId": 30,
  "title": "Heat warning",
  "message": "High temperature expected this afternoon.",
  "severity": "WARNING",
  "createdAt": "2026-12-01T12:00:00",
  "expiresAt": null
}
```

Why no response DTO?
- It has no password, secret or internal provider data.
- A response DTO would only be a copy of the entity.





### WeatherReading DTOs

DTOs define the data transferred between the frontend and backend API.

No request DTO.
Weather data is fetched by the backend from the weather provider. The frontend must not be able to send fake weather.

1. Response — The WeatherReading entity is returned directly
```json
{
  "weatherReadingId": 30,
  "locationId": 1,
  "applicableAt": "2026-12-01T15:00:00",
  "fetchedAt": "2026-12-01T12:00:00",
  "temperature": 24.5,
  "humidity": 60,
  "readingType": "FORECAST"
}
```

Why no response DTO?
- It has no password, secret or internal provider data.
- A response DTO would only be a copy of the entity.































### Alert DTOs

DTOs define the data transferred between the frontend and backend API.

No request DTO.
Alerts are raised by the backend when a sensor reading breaks a rule. Resolving needs no body: the alert ID comes from the URL, the user from the login, and the time from the server.

1. Response — The Alert entity is returned directly
```json
{
  "alertId": 9,
  "roomId": 3,
  "requirementId": 7,
  "alertRuleId": 1,
  "sensorReadingId": 100,
  "severity": "WARNING",
  "raisedAt": "2026-12-01T10:05:00",
  "currentState": "OPEN",
  "resolvedAt": null,
  "resolvedByUserId": null
}
```

Why no response DTO?
- It has no password, secret or internal provider data.
- A response DTO would only be a copy of the entity.




### AlertAcknowledgement DTOs

DTOs define the data transferred between the frontend and backend API.

1. Request DTO — What the client is allowed to send
The frontend sends:
```json
{
  "alertId": 9,
  "note": "Checking the compressor"
}
```

We call this CreateAlertAcknowledgementRequest.

Why separate it?
- The frontend should not decide the database-generated ID.
- UserId comes from the logged-in user.
- AcknowledgedAt is set by the database.

Request validation:

AlertId: ID of the alert being acknowledged. Required.

Note: Optional note, maximum 500 characters.

Checked in the service layer:
- The alert must exist and not already be acknowledged.
- The user must be allowed to act on that room.

2. Response — The AlertAcknowledgement entity is returned directly
```json
{
  "acknowledgementId": 6,
  "alertId": 9,
  "userId": 5,
  "acknowledgedAt": "2026-12-01T10:10:00",
  "note": "Checking the compressor"
}
```

Why no response DTO?
- It has no password, secret or internal provider data.
- A response DTO would only be a copy of the entity.




### AlertRule DTOs

DTOs define the data transferred between the frontend and backend API.

1. Request DTO — What the client is allowed to send
The frontend sends:
```json
{
  "ruleName": "High temperature",
  "conditionType": "TEMP_ABOVE_MAX",
  "severity": "WARNING"
}
```

We call this CreateAlertRuleRequest.

Why separate it?
- The frontend should not decide the database-generated ID.
- A new rule is active by default.

Request validation:

RuleName: Rule name. Required, maximum 100 characters, unique.

ConditionType: Required: TEMP_ABOVE_MAX, TEMP_BELOW_MIN, HUMIDITY_ABOVE_MAX or HUMIDITY_BELOW_MIN.

Severity: Required: INFO, WARNING or CRITICAL.

Checked in the service layer:
- Rule name must be unique.

2. Response — The AlertRule entity is returned directly
```json
{
  "alertRuleId": 1,
  "ruleName": "High temperature",
  "conditionType": "TEMP_ABOVE_MAX",
  "severity": "WARNING",
  "isActive": true
}
```

Why no response DTO?
- It has no password, secret or internal provider data.
- A response DTO would only be a copy of the entity.












### Role DTOs

DTOs define the data transferred between the frontend and backend API.

No request DTO.
Roles are fixed system data inserted by a seed script. If the frontend could create roles, someone could invent a role with extra permissions.

1. Response — The Role entity is returned directly
```json
{
  "roleId": 1,
  "roleName": "Manager",
  "description": "Manages a location"
}
```

Why no response DTO?
- It has no password, secret or internal provider data.
- A response DTO would only be a copy of the entity.




### User DTOs

DTOs define the data transferred between the frontend and backend API.

1. Request DTO — What the client is allowed to send
The frontend sends:
```json
{
  "fullName": "Ali Khan",
  "email": "ali@example.com",
  "password": "ExamplePass123",
  "roleId": 2
}
```

We call this CreateUserRequest.

Why separate it?
- The frontend should not decide the database-generated ID.
- It must never send a password hash. The service creates it.
- New users are active by default, and the dates are set by the server.
- Only an authorized user (admin) may choose a role. Check this on the endpoint.

Request validation:

FullName: Full name of the user. Required, maximum 100 characters.

Email: Email address. Required, valid format, maximum 150 characters.

Password: Plain password, sent over HTTPS. Required, 8 to 100 characters. The service hashes it.

RoleId: ID of an existing role. Required.

Checked in the service layer:
- Email must not already be registered.
- RoleId must exist.
- Hash the password before saving.
- If the role is manager or operator, also insert the user ID into the manager or operator table (same transaction).

2. Response DTO — What the backend is allowed to return
```json
{
  "userId": 5,
  "fullName": "Ali Khan",
  "email": "ali@example.com",
  "roleId": 2,
  "isActive": true,
  "createdAt": "2026-12-01T10:00:00",
  "updatedAt": null
}
```

We call this UserResponse.
Why separate it?
- The User entity contains PasswordHash, which must never leave the backend.


