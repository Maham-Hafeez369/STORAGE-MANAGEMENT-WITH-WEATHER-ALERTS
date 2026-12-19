-- ============================================================
-- Seed data. Run after 01_create_schema.sql
-- ============================================================
USE ColdStoreDB;

INSERT INTO `Role` (RoleName, Description) VALUES
  ('Administrator',   'Manages locations and users'),
  ('LocationManager', 'Manages rooms of assigned locations'),
  ('RoomOperator',    'Manages products and stock in assigned locations');

INSERT INTO AlertRule (RuleName, ConditionType, Severity, IsActive) VALUES
  ('Temperature above room maximum', 'TEMPERATURE_ABOVE_MAX', 'CRITICAL', TRUE),
  ('Temperature below room minimum', 'TEMPERATURE_BELOW_MIN', 'CRITICAL', TRUE),
  ('Humidity above room maximum',    'HUMIDITY_ABOVE_MAX',    'WARNING',  TRUE),
  ('Humidity below room minimum',    'HUMIDITY_BELOW_MIN',    'WARNING',  TRUE);

-- The first Administrator user is NOT inserted here, because the password
-- must be stored as a hash. Create it from the app on first start
-- (credentials from user-secrets / environment variables, never from Git).
