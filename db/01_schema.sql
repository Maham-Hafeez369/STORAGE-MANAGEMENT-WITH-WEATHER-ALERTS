-- =============================================================================
--  ColdStoreApi - schema (matches ERD v3)
--  Run this FIRST, in MySQL Workbench or:  mysql -u root -p < 01_schema.sql
-- =============================================================================

CREATE DATABASE IF NOT EXISTS coldstoredb
  CHARACTER SET utf8mb4
  COLLATE utf8mb4_unicode_ci;

USE coldstoredb;

-- -----------------------------------------------------------------------------
--  Notes
--   * snake_case column names are the MySQL convention. Dapper maps them to
--     PascalCase C# properties when Program.cs sets
--     DefaultTypeMap.MatchNamesWithUnderscores = true.
--   * DECIMAL for temperature, humidity and quantities - never FLOAT/DOUBLE.
--   * Foreign keys have no ON DELETE action, so MySQL refuses to delete a parent
--     row that still has children. The API catches this and deactivates instead.
--   * Current stock is NOT stored. It is SUM(IN) - SUM(OUT) over stock_movements
--     (see sp_room_stock at the bottom).
--   * is_active on locations, storage_rooms and products supports the
--     activate / deactivate functionality (not drawn in the ERD).
-- -----------------------------------------------------------------------------

-- ---------------------------------- roles ------------------------------------
CREATE TABLE IF NOT EXISTS roles (
    role_id      INT           NOT NULL AUTO_INCREMENT,
    role_name    VARCHAR(50)   NOT NULL,
    description  VARCHAR(255)  NULL,
    PRIMARY KEY (role_id),
    UNIQUE KEY uq_roles_name (role_name)
) ENGINE = InnoDB;

-- ---------------------------------- users ------------------------------------
CREATE TABLE IF NOT EXISTS users (
    user_id        INT           NOT NULL AUTO_INCREMENT,
    full_name      VARCHAR(100)  NOT NULL,
    email          VARCHAR(150)  NOT NULL,
    password_hash  VARCHAR(255)  NOT NULL,
    role_id        INT           NOT NULL,
    is_active      BOOLEAN    NOT NULL DEFAULT 1,
    created_at     DATETIME      NOT NULL DEFAULT CURRENT_TIMESTAMP,
    updated_at     DATETIME      NULL,
    PRIMARY KEY (user_id),
    UNIQUE KEY uq_users_email (email),
    KEY ix_users_role (role_id),
    CONSTRAINT fk_users_role FOREIGN KEY (role_id) REFERENCES roles (role_id)
) ENGINE = InnoDB;



CREATE TABLE IF NOT EXISTS manager (
    manager_id   INT PRIMARY KEY,
    FOREIGN KEY (manager_id) REFERENCES users(user_id) ON DELETE CASCADE
);

CREATE TABLE IF NOT EXISTS operator (
    operator_id   INT PRIMARY KEY,
    FOREIGN KEY (operator_id) REFERENCES users(user_id) ON DELETE CASCADE
);



-- -------------------------------- locations ----------------------------------
CREATE TABLE IF NOT EXISTS locations (
    location_id        INT            NOT NULL AUTO_INCREMENT,
    city_name          VARCHAR(100)   NOT NULL,
    country            VARCHAR(100)   NOT NULL,
    latitude           DECIMAL(9,6)   NOT NULL,
    longitude          DECIMAL(9,6)   NOT NULL,
    time_zone_id       VARCHAR(64)    NOT NULL,
    provider_place_id  VARCHAR(100)   NULL,
    manager_id         INT            NULL,
    is_active          BOOLEAN     NOT NULL DEFAULT 1,
    PRIMARY KEY (location_id),
    UNIQUE KEY uq_locations_manager (manager_id),
    CONSTRAINT fk_locations_manager FOREIGN KEY (manager_id) REFERENCES manager (manager_id),
    CONSTRAINT CK_Location_Lat CHECK (Latitude  BETWEEN -90  AND 90),
    CONSTRAINT CK_Location_Lon CHECK (Longitude BETWEEN -180 AND 180)

) ENGINE = InnoDB;

-- ------------------------------ storage_rooms --------------------------------
CREATE TABLE IF NOT EXISTS storage_rooms (
    room_id             INT            NOT NULL AUTO_INCREMENT,
    location_id         INT            NOT NULL,
    room_name           VARCHAR(100)   NOT NULL,
    capacity_kg         DECIMAL(12,2)  NOT NULL,
    capacity_m3         DECIMAL(12,2)  NOT NULL,
    occupied_kg         DECIMAL(12,2)  NOT NULL DEFAULT 0,
    occupied_m3         DECIMAL(12,2)  NOT NULL DEFAULT 0,
    operational_status  VARCHAR(20)    NOT NULL DEFAULT 'OPERATIONAL',
    is_active           BOOLEAN     NOT NULL DEFAULT 1,
    operator_id          INT            NULL,
    PRIMARY KEY (room_id),
    CONSTRAINT fk_rooms_location FOREIGN KEY (location_id) REFERENCES locations (location_id),
    CONSTRAINT fk_room_operator FOREIGN KEY (operator_id) REFERENCES operator (operator_id),
    CONSTRAINT CK_StorageRoom_Status CHECK (operational_status IN ('OPERATIONAL','MAINTENANCE','OUT_OF_SERVICE')),
    CONSTRAINT UQ_StorageRoom_Name UNIQUE (location_id, room_name),
    CONSTRAINT CK_StorageRoom_Cap CHECK (capacity_kg > 0 AND capacity_m3 > 0),
    CONSTRAINT CK_occupied_Cap CHECK (occupied_kg >= 0 AND occupied_m3 >= 0 AND occupied_kg <= capacity_kg AND occupied_m3 <= capacity_m3)
) ENGINE = InnoDB;

-- ---------------------------- room_requirements ------------------------------
CREATE TABLE IF NOT EXISTS room_requirements (
    requirement_id   INT            NOT NULL AUTO_INCREMENT,
    room_id          INT            NOT NULL,
    min_temperature  DECIMAL(5,2)   NOT NULL,
    max_temperature  DECIMAL(5,2)   NOT NULL,
    min_humidity     DECIMAL(5,2)   NOT NULL,
    max_humidity     DECIMAL(5,2)   NOT NULL,
    effective_from   DATE           NOT NULL,
    effective_to     DATE           NULL,
    active_room_id   INT GENERATED ALWAYS AS (
        CASE
            WHEN effective_to IS NULL THEN room_id
            ELSE NULL
        END
    ) STORED,
    PRIMARY KEY (requirement_id),
    KEY ix_requirements_room (room_id, effective_from),
    CONSTRAINT UQ_RoomRequirement_From UNIQUE (room_id, effective_from),
    CONSTRAINT UQ_Room_One_Current_Requirement UNIQUE (active_room_id),
    CONSTRAINT CK_RoomReq_Temp CHECK (min_temperature <= max_temperature),
    CONSTRAINT CK_RoomReq_Hum  CHECK (min_humidity <= max_humidity AND min_humidity >= 0 AND max_humidity <= 100),
    CONSTRAINT CK_RoomReq_Dates CHECK (effective_to IS NULL OR effective_to >= effective_from),
    CONSTRAINT fk_requirements_room FOREIGN KEY (room_id) REFERENCES storage_rooms (room_id)
) ENGINE = InnoDB;

-- --------------------------------- sensors -----------------------------------
CREATE TABLE IF NOT EXISTS sensors (
    sensor_id     INT           NOT NULL AUTO_INCREMENT,
    room_id       INT           NOT NULL,
    sensor_name   VARCHAR(100)  NOT NULL,
    sensor_type   VARCHAR(30)   NOT NULL,
    status        VARCHAR(20)   NOT NULL DEFAULT 'ACTIVE',
    installed_at  DATETIME      NOT NULL DEFAULT CURRENT_TIMESTAMP,
    PRIMARY KEY (sensor_id),
    KEY ix_sensors_room (room_id),
    CONSTRAINT CK_Sensor_Status CHECK (status IN ('ACTIVE','INACTIVE','FAULTY')),
    CONSTRAINT CK_Sensor_Type   CHECK (sensor_type IN ('TEMPERATURE','HUMIDITY','COMBINED')),
    CONSTRAINT fk_sensors_room FOREIGN KEY (room_id) REFERENCES storage_rooms (room_id),
    CONSTRAINT UQ_Sensor_Room_Name UNIQUE (room_id, sensor_name)
) ENGINE = InnoDB;

-- ----------------------------- sensor_readings -------------------------------
CREATE TABLE IF NOT EXISTS sensor_readings (
    sensor_reading_id  INT           NOT NULL AUTO_INCREMENT,
    sensor_id          INT           NOT NULL,
    temperature        DECIMAL(5,2)  NULL,
    humidity           DECIMAL(5,2)  NULL,
    measured_at        DATETIME      NOT NULL,
    PRIMARY KEY (sensor_reading_id),
    KEY ix_readings_sensor_time (sensor_id, measured_at),
    CONSTRAINT fk_readings_sensor FOREIGN KEY (sensor_id) REFERENCES sensors (sensor_id),
    CONSTRAINT CK_SensorReading_Hum CHECK (Humidity IS NULL OR Humidity BETWEEN 0 AND 100),
    CONSTRAINT CK_SensorReading_Temp CHECK (temperature IS NULL OR temperature BETWEEN -50 AND 100),
    CONSTRAINT CK_SensorReading_NotEmpty CHECK (temperature IS NOT NULL OR humidity IS NOT NULL)
) ENGINE = InnoDB;




-- -------trigger to validate sensor reading and sensot type compatibilty-------

DROP TRIGGER IF EXISTS trg_sensor_reading_before_insert;

DELIMITER //

CREATE TRIGGER trg_sensor_reading_before_insert
BEFORE INSERT ON sensor_readings
FOR EACH ROW
BEGIN
    DECLARE v_sensor_type VARCHAR(30);

    SELECT sensor_type
    INTO v_sensor_type
    FROM sensors
    WHERE sensor_id = NEW.sensor_id;

    IF v_sensor_type = 'TEMPERATURE' THEN

        IF NEW.temperature IS NULL OR NEW.humidity IS NOT NULL THEN
            SIGNAL SQLSTATE '45000'
            SET MESSAGE_TEXT = 'Invalid temperature sensor reading';
        END IF;

    ELSEIF v_sensor_type = 'HUMIDITY' THEN

        IF NEW.humidity IS NULL OR NEW.temperature IS NOT NULL THEN
            SIGNAL SQLSTATE '45000'
            SET MESSAGE_TEXT = 'Invalid humidity sensor reading';
        END IF;

    ELSEIF v_sensor_type = 'COMBINED' THEN

        IF NEW.temperature IS NULL OR NEW.humidity IS NULL THEN
            SIGNAL SQLSTATE '45000'
            SET MESSAGE_TEXT = 'Both temperature and humidity are required';
        END IF;
    ELSE
    SIGNAL SQLSTATE '45000'
    SET MESSAGE_TEXT = 'Unknown sensor type';

    END IF;
END //

DELIMITER ;





-- -------trigger to validate sensor reading and sensot type compatibilty-------

DROP TRIGGER IF EXISTS trg_sensor_reading_before_update;

DELIMITER //

CREATE TRIGGER trg_sensor_reading_before_update
BEFORE UPDATE ON sensor_readings
FOR EACH ROW
BEGIN
    DECLARE v_sensor_type VARCHAR(30);

    SELECT sensor_type
    INTO v_sensor_type
    FROM sensors
    WHERE sensor_id = NEW.sensor_id;

    IF v_sensor_type = 'TEMPERATURE' THEN

        IF NEW.temperature IS NULL OR NEW.humidity IS NOT NULL THEN
            SIGNAL SQLSTATE '45000'
            SET MESSAGE_TEXT = 'Invalid temperature sensor reading';
        END IF;

    ELSEIF v_sensor_type = 'HUMIDITY' THEN

        IF NEW.humidity IS NULL OR NEW.temperature IS NOT NULL THEN
            SIGNAL SQLSTATE '45000'
            SET MESSAGE_TEXT = 'Invalid humidity sensor reading';
        END IF;

    ELSEIF v_sensor_type = 'COMBINED' THEN

        IF NEW.temperature IS NULL OR NEW.humidity IS NULL THEN
            SIGNAL SQLSTATE '45000'
            SET MESSAGE_TEXT = 'Both temperature and humidity are required';
        END IF;
    ELSE
    SIGNAL SQLSTATE '45000'
    SET MESSAGE_TEXT = 'Unknown sensor type';

    END IF;
END //

DELIMITER ;






-- -------------------------------- products -----------------------------------
CREATE TABLE IF NOT EXISTS products (
    product_id       INT            NOT NULL AUTO_INCREMENT,
    product_name     VARCHAR(100)   NOT NULL,
    unit_weight_kg   DECIMAL(10,3)  NOT NULL,
    unit_volume_m3   DECIMAL(10,4)  NOT NULL,
    min_temperature  DECIMAL(5,2)   NOT NULL,
    max_temperature  DECIMAL(5,2)   NOT NULL,
    min_humidity     DECIMAL(5,2)   NOT NULL,
    max_humidity     DECIMAL(5,2)   NOT NULL,
    is_active        BOOLEAN     NOT NULL DEFAULT 1,
    PRIMARY KEY (product_id),
    CONSTRAINT UQ_Product_Name UNIQUE (product_name),
    CONSTRAINT CK_Product_Unit CHECK (unit_weight_kg > 0 AND unit_volume_m3 > 0),
    CONSTRAINT CK_Product_Temp CHECK ((min_temperature <= max_temperature) AND min_temperature >= -50 AND max_temperature <= 100),
    CONSTRAINT CK_Product_Hum  CHECK (min_humidity <= max_humidity AND min_humidity >= 0 AND max_humidity <= 100)

) ENGINE = InnoDB;

-- ----------------------------- stock_movements -------------------------------
CREATE TABLE IF NOT EXISTS stock_movements (
    movement_id           INT            NOT NULL AUTO_INCREMENT,
    product_id            INT            NOT NULL,
    room_id               INT            NOT NULL,
    quantity              DECIMAL(12,3)  NOT NULL,
    direction             VARCHAR(3)     NOT NULL,   -- 'IN' or 'OUT'
    movement_date         DATETIME       NOT NULL DEFAULT CURRENT_TIMESTAMP,
    recorded_by_user_id   INT            NOT NULL,
    PRIMARY KEY (movement_id),
    KEY ix_movements_room_product (room_id, product_id, movement_date),
    KEY ix_movements_user (recorded_by_user_id),
    KEY ix_movements_product (product_id),
    CONSTRAINT CK_StockMovement_Qty CHECK (quantity > 0),
    CONSTRAINT CK_StockMovement_Dir CHECK (direction IN ('IN','OUT')),
    CONSTRAINT fk_movements_product FOREIGN KEY (product_id) REFERENCES products (product_id),
    CONSTRAINT fk_movements_room FOREIGN KEY (room_id) REFERENCES storage_rooms (room_id),
    CONSTRAINT fk_movements_user FOREIGN KEY (recorded_by_user_id) REFERENCES users (user_id)
) ENGINE = InnoDB;


-- ----------------------------- weather_readings ------------------------------
CREATE TABLE IF NOT EXISTS weather_readings (
    weather_reading_id  INT           NOT NULL AUTO_INCREMENT,
    location_id         INT           NOT NULL,
    applicable_at       DATETIME      NOT NULL,
    fetched_at          DATETIME      NOT NULL,
    temperature         DECIMAL(5,2)  NOT NULL,
    humidity            DECIMAL(5,2)  NOT NULL,
    weather_code        INT           NULL,
    reading_type        VARCHAR(10)   NOT NULL, -- 'OBSERVED' or 'FORECAST'
    PRIMARY KEY (weather_reading_id),
    KEY ix_weather_location_time (location_id, reading_type, applicable_at),
    CONSTRAINT CK_Weather_Type CHECK (reading_type IN ('OBSERVED','FORECAST')),
    CONSTRAINT CK_Weather_Hum CHECK (humidity BETWEEN 0 AND 100),
    CONSTRAINT fk_weather_location FOREIGN KEY (location_id) REFERENCES locations (location_id)
) ENGINE = InnoDB;

-- ------------------------------- alert_rules ---------------------------------
CREATE TABLE IF NOT EXISTS alert_rules (
    alert_rule_id   INT           NOT NULL AUTO_INCREMENT,
    rule_name       VARCHAR(100)  NOT NULL,
    condition_type  VARCHAR(50)   NOT NULL,
    severity        VARCHAR(10)   NOT NULL,
    is_active       BOOLEAN    NOT NULL DEFAULT 1,
    PRIMARY KEY (alert_rule_id),
    CONSTRAINT UQ_AlertRule_Name UNIQUE (rule_name),
    CONSTRAINT CK_AlertRule_Sev CHECK (severity IN ('INFO','WARNING','CRITICAL')),
    CONSTRAINT CK_AlertRule_Condition CHECK (condition_type IN ('TEMP_ABOVE_MAX','TEMP_BELOW_MIN','HUMIDITY_ABOVE_MAX','HUMIDITY_BELOW_MIN'))

) ENGINE = InnoDB;


-- ---------------------------------- alerts -----------------------------------
CREATE TABLE IF NOT EXISTS alerts (
    alert_id             INT          NOT NULL AUTO_INCREMENT,
    room_id              INT          NOT NULL,
    requirement_id       INT          NOT NULL,
    alert_rule_id        INT          NOT NULL,
    sensor_reading_id    INT          NOT NULL,
    severity             VARCHAR(10)  NOT NULL,
    raised_at            DATETIME     NOT NULL DEFAULT CURRENT_TIMESTAMP,
    current_state        VARCHAR(15)  NOT NULL DEFAULT 'OPEN',
    resolved_at          DATETIME     NULL,
    resolved_by_user_id  INT          NULL,

    -- Automatically identifies unresolved alerts
    active_key TINYINT
        GENERATED ALWAYS AS (
            IF(current_state <> 'RESOLVED', 1, NULL)
        ) STORED,

    PRIMARY KEY (alert_id),

    KEY ix_alerts_room_state (room_id, current_state),
    KEY ix_alerts_requirement (requirement_id),
    KEY ix_alerts_rule (alert_rule_id),
    KEY ix_alerts_reading (sensor_reading_id),
    KEY ix_alerts_resolved_by (resolved_by_user_id),

    -- Prevents duplicate unresolved alerts per room and rule
    
    CONSTRAINT UQ_Alert_OneActive UNIQUE (room_id, alert_rule_id, active_key),
    CONSTRAINT CK_Alert_Sev   CHECK (severity IN ('INFO','WARNING','CRITICAL')),
    CONSTRAINT CK_Alert_State CHECK (current_state IN ('OPEN','ACKNOWLEDGED','RESOLVED')),
    CONSTRAINT CK_Alert_Resolved CHECK (current_state <> 'RESOLVED' OR resolved_at IS NOT NULL),
    CONSTRAINT fk_alerts_room FOREIGN KEY (room_id) REFERENCES storage_rooms (room_id),
    CONSTRAINT fk_alerts_requirement FOREIGN KEY (requirement_id) REFERENCES room_requirements (requirement_id),
    CONSTRAINT fk_alerts_rule FOREIGN KEY (alert_rule_id) REFERENCES alert_rules (alert_rule_id),
    CONSTRAINT fk_alerts_reading FOREIGN KEY (sensor_reading_id) REFERENCES sensor_readings (sensor_reading_id),
    CONSTRAINT fk_alerts_resolved_by FOREIGN KEY (resolved_by_user_id) REFERENCES users (user_id)

) ENGINE = InnoDB;




DROP TRIGGER IF EXISTS trg_alert_before_insert;

DELIMITER //

CREATE TRIGGER trg_alert_before_insert
BEFORE INSERT ON alerts
FOR EACH ROW
BEGIN
    DECLARE v_count INT;

    SELECT COUNT(*)
    INTO v_count
    FROM sensor_readings sr
    INNER JOIN sensors s
        ON sr.sensor_id = s.sensor_id
    WHERE sr.sensor_reading_id = NEW.sensor_reading_id
      AND s.room_id = NEW.room_id;

    IF v_count = 0 THEN
        SIGNAL SQLSTATE '45000'
        SET MESSAGE_TEXT =
            'Sensor reading does not belong to the specified room';
    END IF;
END //

DELIMITER ;



DROP TRIGGER IF EXISTS trg_alert_before_update;

DELIMITER //

CREATE TRIGGER trg_alert_before_update
BEFORE UPDATE ON alerts
FOR EACH ROW
BEGIN
    DECLARE v_count INT;

    SELECT COUNT(*)
    INTO v_count
    FROM sensor_readings sr
    INNER JOIN sensors s
        ON sr.sensor_id = s.sensor_id
    WHERE sr.sensor_reading_id = NEW.sensor_reading_id
      AND s.room_id = NEW.room_id;

    IF v_count = 0 THEN
        SIGNAL SQLSTATE '45000'
        SET MESSAGE_TEXT =
            'Sensor reading does not belong to the specified room';
    END IF;
END //

DELIMITER ;


-- ------------------------- alert_acknowledgements ----------------------------
--  UNIQUE key on alert_id = one alert has at most one acknowledgement (1:0..1)
CREATE TABLE IF NOT EXISTS alert_acknowledgements (
    acknowledgement_id  INT           NOT NULL AUTO_INCREMENT,
    alert_id            INT           NOT NULL,
    user_id             INT           NOT NULL,
    acknowledged_at     DATETIME      NOT NULL DEFAULT CURRENT_TIMESTAMP,
    note                VARCHAR(500)  NULL,
    PRIMARY KEY (acknowledgement_id),
    UNIQUE KEY uq_ack_alert (alert_id),
    KEY ix_ack_user (user_id),
    CONSTRAINT fk_ack_alert FOREIGN KEY (alert_id) REFERENCES alerts (alert_id),
    CONSTRAINT fk_ack_user FOREIGN KEY (user_id) REFERENCES users (user_id)
) ENGINE = InnoDB;


-- ------------------------------- notifications -------------------------------
CREATE TABLE IF NOT EXISTS notifications (
    notification_id     INT            NOT NULL AUTO_INCREMENT,
    location_id         INT            NOT NULL,
    weather_reading_id  INT            NULL,
    event_type          VARCHAR(30)    NOT NULL,
    event_scope         VARCHAR(10)    NOT NULL,
    title               VARCHAR(150)   NOT NULL,
    message             VARCHAR(1000)  NOT NULL,
    severity            VARCHAR(10)    NOT NULL,
    is_active           BOOLEAN        NOT NULL DEFAULT 1,
    created_at          DATETIME       NOT NULL DEFAULT CURRENT_TIMESTAMP,
    ended_at            DATETIME       NULL,

    PRIMARY KEY (notification_id),

    KEY ix_notifications_location_time (location_id, created_at),
    KEY ix_notifications_weather (weather_reading_id),

    CONSTRAINT CK_Notification_Sev
        CHECK (severity IN ('INFO','WARNING','CRITICAL')),

    CONSTRAINT CK_Notification_Scope
        CHECK (event_scope IN ('CURRENT','FORECAST')),

    CONSTRAINT fk_notifications_location
        FOREIGN KEY (location_id) REFERENCES locations (location_id),

    CONSTRAINT fk_notifications_weather
        FOREIGN KEY (weather_reading_id) REFERENCES weather_readings (weather_reading_id)
) ENGINE = InnoDB;


DROP TRIGGER IF EXISTS trg_notification_before_insert;

DELIMITER //

CREATE TRIGGER trg_notification_before_insert
BEFORE INSERT ON notifications
FOR EACH ROW
BEGIN
    DECLARE v_count INT;

    -- Validate the weather reading only when an ID is provided.
    IF NEW.weather_reading_id IS NOT NULL THEN

        SELECT COUNT(*)
        INTO v_count
        FROM weather_readings wr
        WHERE wr.weather_reading_id = NEW.weather_reading_id
          AND wr.location_id = NEW.location_id;

        IF v_count = 0 THEN
            SIGNAL SQLSTATE '45000'
            SET MESSAGE_TEXT =
                'Weather reading does not belong to the specified location';
        END IF;

    END IF;
END //

DELIMITER ;


DROP TRIGGER IF EXISTS trg_notification_before_update;

DELIMITER //

CREATE TRIGGER trg_notification_before_update
BEFORE UPDATE ON notifications
FOR EACH ROW
BEGIN
    DECLARE v_count INT;

    -- Validate the weather reading only when an ID is provided.
    IF NEW.weather_reading_id IS NOT NULL THEN

        SELECT COUNT(*)
        INTO v_count
        FROM weather_readings wr
        WHERE wr.weather_reading_id = NEW.weather_reading_id
          AND wr.location_id = NEW.location_id;

        IF v_count = 0 THEN
            SIGNAL SQLSTATE '45000'
            SET MESSAGE_TEXT =
                'Weather reading does not belong to the specified location';
        END IF;

    END IF;
END //

DELIMITER ;

-- -----------------------------------------------------------------------------
--  A stored procedure, so students can see the API call one.
--  Dapper calls it with commandType: CommandType.StoredProcedure
--  Returns the current stock of every product in one room, plus the space used.
-- -----------------------------------------------------------------------------
DROP PROCEDURE IF EXISTS sp_room_stock;
DELIMITER //
CREATE PROCEDURE sp_room_stock(IN p_room_id INT)
BEGIN
    SELECT  p.product_id,
            p.product_name,
            SUM(CASE WHEN m.direction = 'IN' THEN m.quantity ELSE -m.quantity END)
                AS current_quantity,
            SUM(CASE WHEN m.direction = 'IN' THEN m.quantity ELSE -m.quantity END)
                * p.unit_weight_kg AS occupied_kg,
            SUM(CASE WHEN m.direction = 'IN' THEN m.quantity ELSE -m.quantity END)
                * p.unit_volume_m3 AS occupied_m3
    FROM    stock_movements m
    JOIN    products p ON p.product_id = m.product_id
    WHERE   m.room_id = p_room_id
    GROUP BY p.product_id, p.product_name,
             p.unit_weight_kg, p.unit_volume_m3
    HAVING  current_quantity > 0
    ORDER BY p.product_name;
END //
DELIMITER ;
