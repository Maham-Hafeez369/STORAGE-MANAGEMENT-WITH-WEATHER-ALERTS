# STORAGE-MANAGEMENT-WITH-WEATHER-ALERTS
Predicts weather-driven risks to cold storage stock and exposes alerts through an API.


# run this code in workbench to create roles.
USE coldstoredb;

INSERT INTO roles (role_id, role_name, description)
VALUES
(1, 'Administrator', 'System administrator'),
(2, 'LocationManager', 'Manages an assigned location'),
(3, 'RoomOperator', 'Operates assigned cold storage rooms');