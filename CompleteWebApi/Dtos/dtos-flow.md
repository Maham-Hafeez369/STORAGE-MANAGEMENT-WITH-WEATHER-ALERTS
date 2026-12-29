1. Data Flow(Alert Table)

Returning alert information:

Database → Backend → Alert → Frontend




2. Data Flow(AlertAcknowledgement Table)

Creating an alert acknowledgement:

Frontend → CreateAlertAcknowledgementRequest → Backend → AlertAcknowledgement → Database

Returning alert acknowledgement information:

Database → Backend → AlertAcknowledgement → Frontend



3. Data Flow(AlertRule Table)

Creating an alert rule:

Frontend → CreateAlertRuleRequest → Backend → AlertRule → Database

Returning alert rule information:

Database → Backend → AlertRule → Frontend



4. Data Flow(Location Table)

Creating a location:

Frontend → CreateLocationRequest → Backend → Database

Returning location information:

Database → Backend → LocationResponse → Frontend


5. Data Flow(Notification Table)

Returning notification information:

Database → Backend → Notification → Frontend


6. Data Flow(Product Table)

Creating a product:

Frontend → CreateProductRequest → Backend → Product → Database

Returning product information:

Database → Backend → Product → Frontend


7. Data Flow(Role Table)

Returning role information:

Database → Backend → Role → Frontend


8. Data Flow(RoomRequirement Table)

Creating a room requirement:

Frontend → CreateRoomRequirementRequest → Backend → RoomRequirement → Database

Returning room requirement information:

Database → Backend → RoomRequirement → Frontend

9. Data Flow(Sensor Table)

Creating a sensor:

Frontend → CreateSensorRequest → Backend → Sensor → Database

Returning sensor information:

Database → Backend → Sensor → Frontend

10. Data Flow(SensorReading Table)

Creating a sensor reading:

Sensor/Simulator → CreateSensorReadingRequest → Backend → SensorReading → Database

Returning sensor reading information:

Database → Backend → SensorReading → Frontend


11. Data Flow(StockMovement Table)

Creating a stock movement:

Frontend → CreateStockMovementRequest → Backend → StockMovement → Database

Returning stock movement information:

Database → Backend → StockMovement → Frontend

Returning current room stock:

Database (sp_room_stock) → Backend → RoomStock → Frontend

12. Data Flow(StorageRoom Table)

Creating a storage room:

Frontend → CreateStorageRoomRequest → Backend → StorageRoom → Database

Returning storage room information:

Database → Backend → StorageRoom → Frontend


13. Data Flow(User Table)

Creating an user:

Frontend → CreateUserRequest → Backend → User → Database

Returning user information:

Database → Backend → User → UserResponse → Frontend



14. Data Flow(WeatherReading Table)

Returning weather reading information:

Database → Backend → WeatherReading → Frontend



























