-- ============================================================
-- Cold Storage Weather Alerts - MySQL schema
-- Requires MySQL 8.0.16+ (CHECK constraints are enforced from there)
-- All DATETIME values are stored in UTC.
-- Run order: 01_create_schema.sql, then 02_seed_data.sql
-- ============================================================

CREATE DATABASE IF NOT EXISTS ColdStoreDB
  CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci;
USE ColdStoreDB;

-- ------------------------------------------------------------
-- Users and roles
-- ------------------------------------------------------------
CREATE TABLE `Role` (
  RoleId      INT AUTO_INCREMENT PRIMARY KEY,
  RoleName    VARCHAR(50)  NOT NULL,
  Description VARCHAR(255) NULL,
  CONSTRAINT UQ_Role_RoleName UNIQUE (RoleName)
) ENGINE=InnoDB;

CREATE TABLE `User` (
  UserId       INT AUTO_INCREMENT PRIMARY KEY,
  FullName     VARCHAR(100) NOT NULL,
  Email        VARCHAR(150) NOT NULL,
  PasswordHash VARCHAR(255) NOT NULL,
  RoleId       INT          NOT NULL,
  IsActive     BOOLEAN      NOT NULL DEFAULT TRUE,
  CreatedAt    DATETIME     NOT NULL DEFAULT (UTC_TIMESTAMP()),
  UpdatedAt    DATETIME     NULL,
  CONSTRAINT UQ_User_Email UNIQUE (Email),
  CONSTRAINT FK_User_Role FOREIGN KEY (RoleId) REFERENCES `Role` (RoleId)
) ENGINE=InnoDB;

-- ------------------------------------------------------------
-- Locations and rooms
-- ------------------------------------------------------------
CREATE TABLE Location (
  LocationId      INT AUTO_INCREMENT PRIMARY KEY,
  CityName        VARCHAR(100) NOT NULL,
  Country         VARCHAR(100) NOT NULL,
  Latitude        DECIMAL(9,6) NOT NULL,
  Longitude       DECIMAL(9,6) NOT NULL,
  TimeZoneId      VARCHAR(64)  NOT NULL,            -- IANA zone, e.g. Asia/Karachi
  ProviderPlaceId VARCHAR(100) NULL,
  IsActive        BOOLEAN      NOT NULL DEFAULT TRUE,  -- added for activate/deactivate
  CONSTRAINT CK_Location_Lat CHECK (Latitude  BETWEEN -90  AND 90),
  CONSTRAINT CK_Location_Lon CHECK (Longitude BETWEEN -180 AND 180)
) ENGINE=InnoDB;

CREATE TABLE UserLocation (
  UserId     INT NOT NULL,
  LocationId INT NOT NULL,
  PRIMARY KEY (UserId, LocationId),
  CONSTRAINT FK_UserLocation_User     FOREIGN KEY (UserId)     REFERENCES `User` (UserId),
  CONSTRAINT FK_UserLocation_Location FOREIGN KEY (LocationId) REFERENCES Location (LocationId)
) ENGINE=InnoDB;

CREATE TABLE StorageRoom (
  RoomId            INT AUTO_INCREMENT PRIMARY KEY,
  LocationId        INT          NOT NULL,
  RoomName          VARCHAR(100) NOT NULL,
  CapacityKg        DECIMAL(12,2) NOT NULL,
  CapacityM3        DECIMAL(12,2) NOT NULL,
  OperationalStatus VARCHAR(20)  NOT NULL DEFAULT 'OPERATIONAL',
  IsActive          BOOLEAN      NOT NULL DEFAULT TRUE,   -- added for activate/deactivate
  CONSTRAINT UQ_StorageRoom_Name UNIQUE (LocationId, RoomName),
  CONSTRAINT CK_StorageRoom_Cap CHECK (CapacityKg > 0 AND CapacityM3 > 0),
  CONSTRAINT CK_StorageRoom_Status CHECK (OperationalStatus IN ('OPERATIONAL','MAINTENANCE','OUT_OF_SERVICE')),
  CONSTRAINT FK_StorageRoom_Location FOREIGN KEY (LocationId) REFERENCES Location (LocationId)
) ENGINE=InnoDB;

CREATE TABLE RoomRequirement (
  RequirementId  INT AUTO_INCREMENT PRIMARY KEY,
  RoomId         INT          NOT NULL,
  MinTemperature DECIMAL(5,2) NOT NULL,
  MaxTemperature DECIMAL(5,2) NOT NULL,
  MinHumidity    DECIMAL(5,2) NOT NULL,
  MaxHumidity    DECIMAL(5,2) NOT NULL,
  EffectiveFrom  DATE         NOT NULL,
  EffectiveTo    DATE         NULL,                 -- NULL = currently active version
  CONSTRAINT UQ_RoomRequirement_From UNIQUE (RoomId, EffectiveFrom),
  CONSTRAINT CK_RoomReq_Temp CHECK (MinTemperature <= MaxTemperature),
  CONSTRAINT CK_RoomReq_Hum  CHECK (MinHumidity <= MaxHumidity AND MinHumidity >= 0 AND MaxHumidity <= 100),
  CONSTRAINT CK_RoomReq_Dates CHECK (EffectiveTo IS NULL OR EffectiveTo >= EffectiveFrom),
  CONSTRAINT FK_RoomRequirement_Room FOREIGN KEY (RoomId) REFERENCES StorageRoom (RoomId)
) ENGINE=InnoDB;

-- ------------------------------------------------------------
-- Sensors
-- ------------------------------------------------------------
CREATE TABLE Sensor (
  SensorId    INT AUTO_INCREMENT PRIMARY KEY,
  RoomId      INT          NOT NULL,
  SensorName  VARCHAR(100) NOT NULL,
  SensorType  VARCHAR(30)  NOT NULL,                -- e.g. TEMPERATURE, HUMIDITY, COMBINED
  Status      VARCHAR(20)  NOT NULL DEFAULT 'ACTIVE',
  InstalledAt DATETIME     NOT NULL DEFAULT (UTC_TIMESTAMP()),
  CONSTRAINT CK_Sensor_Status CHECK (Status IN ('ACTIVE','INACTIVE','FAULTY')),
  CONSTRAINT FK_Sensor_Room FOREIGN KEY (RoomId) REFERENCES StorageRoom (RoomId)
) ENGINE=InnoDB;

CREATE TABLE SensorReading (
  SensorReadingId INT AUTO_INCREMENT PRIMARY KEY,
  SensorId        INT          NOT NULL,
  Temperature     DECIMAL(5,2) NOT NULL,
  Humidity        DECIMAL(5,2) NOT NULL,
  MeasuredAt      DATETIME     NOT NULL,
  CONSTRAINT CK_SensorReading_Hum CHECK (Humidity BETWEEN 0 AND 100),
  CONSTRAINT FK_SensorReading_Sensor FOREIGN KEY (SensorId) REFERENCES Sensor (SensorId),
  INDEX IX_SensorReading_Sensor_Time (SensorId, MeasuredAt)
) ENGINE=InnoDB;

-- ------------------------------------------------------------
-- Products and stock
-- ------------------------------------------------------------
CREATE TABLE Product (
  ProductId      INT AUTO_INCREMENT PRIMARY KEY,
  ProductName    VARCHAR(100)  NOT NULL,
  UnitOfMeasure  VARCHAR(20)   NOT NULL,            -- e.g. kg, box, carton
  UnitWeightKg   DECIMAL(10,3) NOT NULL,
  UnitVolumeM3   DECIMAL(10,4) NOT NULL,
  MinTemperature DECIMAL(5,2)  NOT NULL,
  MaxTemperature DECIMAL(5,2)  NOT NULL,
  MinHumidity    DECIMAL(5,2)  NOT NULL,
  MaxHumidity    DECIMAL(5,2)  NOT NULL,
  IsActive       BOOLEAN       NOT NULL DEFAULT TRUE,   -- added for deactivate
  CONSTRAINT UQ_Product_Name UNIQUE (ProductName),
  CONSTRAINT CK_Product_Unit CHECK (UnitWeightKg > 0 AND UnitVolumeM3 > 0),
  CONSTRAINT CK_Product_Temp CHECK (MinTemperature <= MaxTemperature),
  CONSTRAINT CK_Product_Hum  CHECK (MinHumidity <= MaxHumidity AND MinHumidity >= 0 AND MaxHumidity <= 100)
) ENGINE=InnoDB;

-- Current stock is never stored: it is SUM(IN) - SUM(OUT) over this table.
CREATE TABLE StockMovement (
  MovementId       INT AUTO_INCREMENT PRIMARY KEY,
  ProductId        INT           NOT NULL,
  RoomId           INT           NOT NULL,
  Quantity         DECIMAL(12,3) NOT NULL,
  Direction        VARCHAR(3)    NOT NULL,
  MovementDate     DATETIME      NOT NULL DEFAULT (UTC_TIMESTAMP()),
  RecordedByUserId INT           NOT NULL,
  CONSTRAINT CK_StockMovement_Qty CHECK (Quantity > 0),
  CONSTRAINT CK_StockMovement_Dir CHECK (Direction IN ('IN','OUT')),
  CONSTRAINT FK_StockMovement_Product FOREIGN KEY (ProductId) REFERENCES Product (ProductId),
  CONSTRAINT FK_StockMovement_Room    FOREIGN KEY (RoomId) REFERENCES StorageRoom (RoomId),
  CONSTRAINT FK_StockMovement_User    FOREIGN KEY (RecordedByUserId) REFERENCES `User` (UserId),
  INDEX IX_StockMovement_Room_Product (RoomId, ProductId, MovementDate)
) ENGINE=InnoDB;

-- ------------------------------------------------------------
-- Weather
-- ------------------------------------------------------------
CREATE TABLE WeatherReading (
  WeatherReadingId INT AUTO_INCREMENT PRIMARY KEY,
  LocationId       INT          NOT NULL,
  ApplicableAt     DATETIME     NOT NULL,           -- time the value applies to
  FetchedAt        DATETIME     NOT NULL,           -- time we downloaded it
  Temperature      DECIMAL(5,2) NOT NULL,
  Humidity         DECIMAL(5,2) NOT NULL,
  ReadingType      VARCHAR(10)  NOT NULL,
  CONSTRAINT CK_Weather_Type CHECK (ReadingType IN ('OBSERVED','FORECAST')),
  CONSTRAINT CK_Weather_Hum  CHECK (Humidity BETWEEN 0 AND 100),
  CONSTRAINT FK_Weather_Location FOREIGN KEY (LocationId) REFERENCES Location (LocationId),
  INDEX IX_Weather_Location_Time (LocationId, ReadingType, ApplicableAt)
) ENGINE=InnoDB;

-- ------------------------------------------------------------
-- Alerting
-- ------------------------------------------------------------
CREATE TABLE AlertRule (
  AlertRuleId   INT AUTO_INCREMENT PRIMARY KEY,
  RuleName      VARCHAR(100) NOT NULL,
  ConditionType VARCHAR(50)  NOT NULL,
  Severity      VARCHAR(10)  NOT NULL,
  IsActive      BOOLEAN      NOT NULL DEFAULT TRUE,
  CONSTRAINT UQ_AlertRule_Name UNIQUE (RuleName),
  CONSTRAINT CK_AlertRule_Sev CHECK (Severity IN ('INFO','WARNING','CRITICAL'))
) ENGINE=InnoDB;

CREATE TABLE Alert (
  AlertId           INT AUTO_INCREMENT PRIMARY KEY,
  RoomId            INT         NOT NULL,
  RequirementId     INT         NOT NULL,
  AlertRuleId       INT         NOT NULL,
  SensorReadingId   INT         NULL,
  WeatherReadingId  INT         NULL,               -- added: weather-driven alerts
  Severity          VARCHAR(10) NOT NULL,
  RaisedAt          DATETIME    NOT NULL DEFAULT (UTC_TIMESTAMP()),
  CurrentState      VARCHAR(15) NOT NULL DEFAULT 'OPEN',
  ResolvedAt        DATETIME    NULL,
  ResolvedByUserId  INT         NULL,
  -- 1 while the alert is not resolved, NULL once resolved.
  -- With the unique index below, a room can have only ONE unresolved alert per rule.
  ActiveKey         TINYINT GENERATED ALWAYS AS (IF(CurrentState <> 'RESOLVED', 1, NULL)) STORED,
  CONSTRAINT UQ_Alert_OneActive UNIQUE (RoomId, AlertRuleId, ActiveKey),
  CONSTRAINT CK_Alert_Sev   CHECK (Severity IN ('INFO','WARNING','CRITICAL')),
  CONSTRAINT CK_Alert_State CHECK (CurrentState IN ('OPEN','ACKNOWLEDGED','RESOLVED')),
  CONSTRAINT CK_Alert_Source CHECK (SensorReadingId IS NOT NULL OR WeatherReadingId IS NOT NULL),
  CONSTRAINT CK_Alert_Resolved CHECK (CurrentState <> 'RESOLVED' OR ResolvedAt IS NOT NULL),
  CONSTRAINT FK_Alert_Room        FOREIGN KEY (RoomId)           REFERENCES StorageRoom (RoomId),
  CONSTRAINT FK_Alert_Requirement FOREIGN KEY (RequirementId)    REFERENCES RoomRequirement (RequirementId),
  CONSTRAINT FK_Alert_Rule        FOREIGN KEY (AlertRuleId)      REFERENCES AlertRule (AlertRuleId),
  CONSTRAINT FK_Alert_Sensor      FOREIGN KEY (SensorReadingId)  REFERENCES SensorReading (SensorReadingId),
  CONSTRAINT FK_Alert_Weather     FOREIGN KEY (WeatherReadingId) REFERENCES WeatherReading (WeatherReadingId),
  CONSTRAINT FK_Alert_ResolvedBy  FOREIGN KEY (ResolvedByUserId) REFERENCES `User` (UserId),
  INDEX IX_Alert_Room_State (RoomId, CurrentState)
) ENGINE=InnoDB;

CREATE TABLE AlertAcknowledgement (
  AcknowledgementId INT AUTO_INCREMENT PRIMARY KEY,
  AlertId           INT          NOT NULL,
  UserId            INT          NOT NULL,
  AcknowledgedAt    DATETIME     NOT NULL DEFAULT (UTC_TIMESTAMP()),
  Note              VARCHAR(500) NULL,
  CONSTRAINT UQ_AlertAck_Alert UNIQUE (AlertId),    -- 1 alert : 0..1 acknowledgement
  CONSTRAINT FK_AlertAck_Alert FOREIGN KEY (AlertId) REFERENCES Alert (AlertId),
  CONSTRAINT FK_AlertAck_User  FOREIGN KEY (UserId)  REFERENCES `User` (UserId)
) ENGINE=InnoDB;

CREATE TABLE Notification (
  NotificationId   INT AUTO_INCREMENT PRIMARY KEY,
  LocationId       INT          NOT NULL,
  WeatherReadingId INT          NOT NULL,
  Title            VARCHAR(150) NOT NULL,
  Message          VARCHAR(1000) NOT NULL,
  Severity         VARCHAR(10)  NOT NULL,
  CreatedAt        DATETIME     NOT NULL DEFAULT (UTC_TIMESTAMP()),
  ExpiresAt        DATETIME     NULL,
  CONSTRAINT CK_Notification_Sev CHECK (Severity IN ('INFO','WARNING','CRITICAL')),
  CONSTRAINT FK_Notification_Location FOREIGN KEY (LocationId)       REFERENCES Location (LocationId),
  CONSTRAINT FK_Notification_Weather  FOREIGN KEY (WeatherReadingId) REFERENCES WeatherReading (WeatherReadingId),
  INDEX IX_Notification_Location_Time (LocationId, CreatedAt)
) ENGINE=InnoDB;
