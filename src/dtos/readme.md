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
  "managerUserId": 2,
  "isActive": true
}

We call this LocationResponse.
Why separate it?
- The frontend needs the generated ID.
- It may need to display the assigned manager and activation status.
- We control which database fields are exposed.
- Internal implementation details remain private.



