-- =============================================================================
--  ColdStoreApi - sample data.  Run AFTER 01_schema.sql
--  Safe to re-run: it clears all tables first.
--  Every demo user has the password:  Password@123  (BCrypt hash below)
-- =============================================================================
USE coldstoredb;

SET FOREIGN_KEY_CHECKS = 0;
TRUNCATE TABLE notifications;
TRUNCATE TABLE alert_acknowledgements;
TRUNCATE TABLE alerts;
TRUNCATE TABLE alert_rules;
TRUNCATE TABLE weather_readings;
TRUNCATE TABLE stock_movements;
TRUNCATE TABLE products;
TRUNCATE TABLE sensor_readings;
TRUNCATE TABLE sensors;
TRUNCATE TABLE room_requirements;
TRUNCATE TABLE storage_rooms;
TRUNCATE TABLE locations;
TRUNCATE TABLE users;
TRUNCATE TABLE roles;
SET FOREIGN_KEY_CHECKS = 1;

-- ------------------------------------ roles ----------------------------------
INSERT INTO roles (role_id, role_name, description) VALUES
    (1, 'Administrator',   'Manages locations and users'),
    (2, 'LocationManager', 'Manages rooms of a location'),
    (3, 'RoomOperator',    'Manages products and stock in rooms');

-- ------------------------------------ users ----------------------------------
INSERT INTO users (user_id, full_name, email, password_hash, role_id, is_active) VALUES
    (1, 'Ayesha Khan', 'admin@coldstore.pk',    '$2b$11$bAWE56V8FFAjg94ZlfooNuBajkHxG0RD4ZCwwvORzHmUWRnpyd.5m', 1, 1),
    (2, 'Bilal Ahmed', 'bilal@coldstore.pk',    '$2b$11$bAWE56V8FFAjg94ZlfooNuBajkHxG0RD4ZCwwvORzHmUWRnpyd.5m', 2, 1),
    (3, 'Sana Malik',  'sana@coldstore.pk',     '$2b$11$bAWE56V8FFAjg94ZlfooNuBajkHxG0RD4ZCwwvORzHmUWRnpyd.5m', 2, 1),
    (4, 'Usman Raza',  'usman@coldstore.pk',    '$2b$11$bAWE56V8FFAjg94ZlfooNuBajkHxG0RD4ZCwwvORzHmUWRnpyd.5m', 3, 1),
    (5, 'Hina Tariq',  'hina@coldstore.pk',     '$2b$11$bAWE56V8FFAjg94ZlfooNuBajkHxG0RD4ZCwwvORzHmUWRnpyd.5m', 3, 1),
    (6, 'Imran Shah',  'imran@coldstore.pk',    '$2b$11$bAWE56V8FFAjg94ZlfooNuBajkHxG0RD4ZCwwvORzHmUWRnpyd.5m', 3, 1),
    (7, 'Old Operator','old.operator@coldstore.pk', '$2b$11$bAWE56V8FFAjg94ZlfooNuBajkHxG0RD4ZCwwvORzHmUWRnpyd.5m', 3, 0);

-- ---------------------------------- locations --------------------------------
INSERT INTO locations (location_id, city_name, country, latitude, longitude,
                       time_zone_id, provider_place_id, manager_user_id, is_active) VALUES
    (1, 'Lahore',  'Pakistan', 31.520400, 74.358700, 'Asia/Karachi', 'OM-1172451', 2, 1),
    (2, 'Karachi', 'Pakistan', 24.860700, 67.001100, 'Asia/Karachi', 'OM-1174872', 3, 1),
    (3, 'Multan',  'Pakistan', 30.157500, 71.524900, 'Asia/Karachi', 'OM-1169825', 2, 1);

-- -------------------------------- storage_rooms ------------------------------
INSERT INTO storage_rooms (room_id, location_id, room_name, capacity_kg, capacity_m3,
                           operational_status, is_active) VALUES
    (1, 1, 'Vaccine Room A',  5000.00, 40.00, 'OPERATIONAL',    1),
    (2, 1, 'Dairy Room B',    8000.00, 60.00, 'OPERATIONAL',    1),
    (3, 2, 'Seafood Room 1', 10000.00, 80.00, 'OPERATIONAL',    1),
    (4, 2, 'Frozen Room 2',  12000.00, 90.00, 'MAINTENANCE',    1),
    (5, 3, 'Fruit Room 1',    6000.00, 50.00, 'OPERATIONAL',    1),
    (6, 3, 'Spare Room',      3000.00, 25.00, 'OUT_OF_SERVICE', 0);

-- ------------------------------ room_requirements ----------------------------
--  Ids 1-6 are the current limits of rooms 1-6.
--  Id 7 is an OLD version for room 1 (effective_to is filled in).
INSERT INTO room_requirements (requirement_id, room_id, min_temperature, max_temperature,
                               min_humidity, max_humidity, effective_from, effective_to) VALUES
    (1, 1,   2.00,   8.00, 40.00, 60.00, '2026-07-01', NULL),
    (2, 2,   1.00,   5.00, 60.00, 80.00, '2026-01-01', NULL),
    (3, 3,   0.00,   4.00, 70.00, 90.00, '2026-01-01', NULL),
    (4, 4, -25.00, -18.00, 50.00, 70.00, '2026-01-01', NULL),
    (5, 5,   4.00,  10.00, 85.00, 95.00, '2026-01-01', NULL),
    (6, 6,   2.00,   8.00, 40.00, 70.00, '2026-01-01', NULL),
    (7, 1,   1.00,   9.00, 40.00, 70.00, '2026-01-01', '2026-06-30');

-- ----------------------------------- sensors ---------------------------------
INSERT INTO sensors (sensor_id, room_id, sensor_name, sensor_type, status, installed_at) VALUES
    (1, 1, 'R1-Sensor-01', 'COMBINED', 'ACTIVE',   '2026-01-10 09:00:00'),
    (2, 2, 'R2-Sensor-01', 'COMBINED', 'ACTIVE',   '2026-01-10 09:30:00'),
    (3, 3, 'R3-Sensor-01', 'COMBINED', 'ACTIVE',   '2026-01-12 10:00:00'),
    (4, 4, 'R4-Sensor-01', 'COMBINED', 'INACTIVE', '2026-01-12 10:30:00'),
    (5, 5, 'R5-Sensor-01', 'COMBINED', 'ACTIVE',   '2026-02-01 11:00:00');

-- -------------------------------- sensor_readings ----------------------------
--  Readings 3, 5 and 7 are outside the room limits (they cause the alerts below).
INSERT INTO sensor_readings (sensor_reading_id, sensor_id, temperature, humidity, measured_at) VALUES
    ( 1, 1,   5.20, 52.00, NOW() - INTERVAL 30 HOUR),
    ( 2, 1,   6.10, 55.00, NOW() - INTERVAL 6 HOUR),
    ( 3, 1,   9.40, 58.00, NOW() - INTERVAL 2 HOUR),
    ( 4, 2,   3.00, 70.00, NOW() - INTERVAL 30 HOUR),
    ( 5, 2,   6.80, 72.00, NOW() - INTERVAL 5 HOUR),
    ( 6, 3,   1.50, 80.00, NOW() - INTERVAL 30 HOUR),
    ( 7, 3,   1.80, 92.00, NOW() - INTERVAL 20 HOUR),
    ( 8, 3,   1.70, 84.00, NOW() - INTERVAL 3 HOUR),
    ( 9, 5,   7.00, 90.00, NOW() - INTERVAL 4 HOUR),
    (10, 4, -20.10, 60.00, NOW() - INTERVAL 4 HOUR);

-- ---------------------------------- products ---------------------------------
--  Product 7 is inactive (discontinued) and has no stock movements.
INSERT INTO products (product_id, product_name, unit_of_measure, unit_weight_kg, unit_volume_m3,
                      min_temperature, max_temperature, min_humidity, max_humidity, is_active) VALUES
    (1, 'Measles Vaccine Box',  'box',    2.000, 0.0100,   2.00,   8.00, 40.00, 60.00, 1),
    (2, 'Fresh Milk Carton',    'carton', 12.000, 0.0200,  1.00,   5.00, 60.00, 80.00, 1),
    (3, 'Fresh Fish',           'kg',      1.000, 0.0015,  0.00,   4.00, 70.00, 90.00, 1),
    (4, 'Frozen Chicken',       'carton', 10.000, 0.0300, -25.00, -18.00, 50.00, 70.00, 1),
    (5, 'Mango Crate',          'crate',  15.000, 0.0500,  4.00,  10.00, 85.00, 95.00, 1),
    (6, 'Yogurt Carton',        'carton',  5.000, 0.0100,  1.00,   5.00, 60.00, 80.00, 1),
    (7, 'Discontinued Ice Cream','carton', 4.000, 0.0100, -25.00, -18.00, 50.00, 70.00, 0);

-- ------------------------------- stock_movements -----------------------------
INSERT INTO stock_movements (movement_id, product_id, room_id, quantity, direction,
                             movement_date, recorded_by_user_id) VALUES
    ( 1, 1, 1,  200.000, 'IN',  NOW() - INTERVAL 40 HOUR, 4),
    ( 2, 1, 1,   50.000, 'OUT', NOW() - INTERVAL 30 HOUR, 4),
    ( 3, 1, 1,   30.000, 'IN',  NOW() - INTERVAL 10 HOUR, 4),
    ( 4, 2, 2,  500.000, 'IN',  NOW() - INTERVAL 40 HOUR, 6),
    ( 5, 2, 2,  120.000, 'OUT', NOW() - INTERVAL 28 HOUR, 6),
    ( 6, 6, 2,  200.000, 'IN',  NOW() - INTERVAL 26 HOUR, 6),
    ( 7, 6, 2,   40.000, 'OUT', NOW() - INTERVAL 12 HOUR, 6),
    ( 8, 3, 3,  800.000, 'IN',  NOW() - INTERVAL 36 HOUR, 5),
    ( 9, 3, 3,  250.000, 'OUT', NOW() - INTERVAL 24 HOUR, 5),
    (10, 4, 4,  300.000, 'IN',  NOW() - INTERVAL 48 HOUR, 5),
    (11, 5, 5,  400.000, 'IN',  NOW() - INTERVAL 36 HOUR, 6),
    (12, 5, 5,  100.000, 'OUT', NOW() - INTERVAL 14 HOUR, 6);

-- ------------------------------- weather_readings ----------------------------
--  Normal weather: Lahore 25 C, Karachi 30 C, Multan 37 C.
INSERT INTO weather_readings (weather_reading_id, location_id, applicable_at, fetched_at,
                              temperature, humidity, reading_type) VALUES
    (1, 1, NOW() - INTERVAL 1 HOUR,  NOW() - INTERVAL 1 HOUR, 25.00, 45.00, 'OBSERVED'),
    (2, 1, NOW() + INTERVAL 6 HOUR,  NOW() - INTERVAL 1 HOUR, 26.00, 44.00, 'FORECAST'),
    (3, 2, NOW() - INTERVAL 1 HOUR,  NOW() - INTERVAL 1 HOUR, 30.00, 70.00, 'OBSERVED'),
    (4, 3, NOW() - INTERVAL 1 HOUR,  NOW() - INTERVAL 1 HOUR, 37.00, 35.00, 'OBSERVED'),
    (5, 3, NOW() + INTERVAL 12 HOUR, NOW() - INTERVAL 1 HOUR, 38.00, 33.00, 'FORECAST'),
    (6, 2, NOW() + INTERVAL 6 HOUR,  NOW() - INTERVAL 1 HOUR, 31.00, 72.00, 'FORECAST');

-- ----------------------------------- alert_rules -----------------------------
INSERT INTO alert_rules (alert_rule_id, rule_name, condition_type, severity, is_active) VALUES
    (1, 'Temperature above room maximum', 'TEMPERATURE_ABOVE_MAX', 'CRITICAL', 1),
    (2, 'Temperature below room minimum', 'TEMPERATURE_BELOW_MIN', 'CRITICAL', 1),
    (3, 'Humidity above room maximum',    'HUMIDITY_ABOVE_MAX',    'WARNING',  1),
    (4, 'Humidity below room minimum',    'HUMIDITY_BELOW_MIN',    'WARNING',  1);

-- -------------------------------------- alerts -------------------------------
--  Alert 1 = OPEN, Alert 2 = ACKNOWLEDGED, Alert 3 = RESOLVED
INSERT INTO alerts (alert_id, room_id, requirement_id, alert_rule_id, sensor_reading_id,
                    severity, raised_at, current_state, resolved_at, resolved_by_user_id) VALUES
    (1, 1, 1, 1,  3, 'CRITICAL', NOW() - INTERVAL 2 HOUR,  'OPEN',         NULL,                     NULL),
    (2, 2, 2, 1,  5, 'CRITICAL', NOW() - INTERVAL 5 HOUR,  'ACKNOWLEDGED', NULL,                     NULL),
    (3, 3, 3, 3,  7, 'WARNING',  NOW() - INTERVAL 20 HOUR, 'RESOLVED',     NOW() - INTERVAL 10 HOUR, 3);

-- ------------------------------ alert_acknowledgements -----------------------
INSERT INTO alert_acknowledgements (acknowledgement_id, alert_id, user_id, acknowledged_at, note) VALUES
    (1, 2, 6, NOW() - INTERVAL 4 HOUR,  'Door was left open. Closed it and checking temperature.'),
    (2, 3, 5, NOW() - INTERVAL 18 HOUR, 'Humidifier checked and reset.');

-- ------------------------------------ notifications --------------------------
INSERT INTO notifications (notification_id, location_id, weather_reading_id, title, message,
                           severity, created_at, expires_at) VALUES
    (1, 1, 1, 'Weather update: Lahore',
        'Outside temperature is 25 C. Conditions are normal.',
        'INFO', NOW() - INTERVAL 1 HOUR, NOW() + INTERVAL 12 HOUR),
    (2, 2, 3, 'Weather update: Karachi',
        'Outside temperature is 30 C. Conditions are normal.',
        'INFO', NOW() - INTERVAL 1 HOUR, NOW() + INTERVAL 12 HOUR),
    (3, 3, 5, 'Forecast: Multan',
        'Forecast shows 38 C in the next 12 hours. Keep an eye on rooms near their upper limit.',
        'INFO', NOW() - INTERVAL 1 HOUR, NULL);

-- Quick check of what was loaded
SELECT 'roles' AS tbl, COUNT(*) AS rows_loaded FROM roles
UNION ALL SELECT 'users',                  COUNT(*) FROM users
UNION ALL SELECT 'locations',              COUNT(*) FROM locations
UNION ALL SELECT 'storage_rooms',          COUNT(*) FROM storage_rooms
UNION ALL SELECT 'room_requirements',      COUNT(*) FROM room_requirements
UNION ALL SELECT 'sensors',                COUNT(*) FROM sensors
UNION ALL SELECT 'sensor_readings',        COUNT(*) FROM sensor_readings
UNION ALL SELECT 'products',               COUNT(*) FROM products
UNION ALL SELECT 'stock_movements',        COUNT(*) FROM stock_movements
UNION ALL SELECT 'weather_readings',       COUNT(*) FROM weather_readings
UNION ALL SELECT 'alert_rules',            COUNT(*) FROM alert_rules
UNION ALL SELECT 'alerts',                 COUNT(*) FROM alerts
UNION ALL SELECT 'alert_acknowledgements', COUNT(*) FROM alert_acknowledgements
UNION ALL SELECT 'notifications',          COUNT(*) FROM notifications;
