1. Our application creates a request
   
   Prepares the URL with latitude, longitude and weather parameters.
2. HttpClient sends GET request
   
   Contacts the Open-Meteo server.
3. Open-Meteo returns HTTP response
   
   Contains status code, headers and JSON body.
4. Check response status
   
   Confirm the request succeeded.
5. Deserialize JSON
   
   Convert the JSON into our OpenMeteoResponse object.

(with function name used)

1. GetAsync()

Asynchronously sends HTTP request and receives response

2. HttpResponseMessage

Contains status, headers and response body

3. ReadFromJsonAsync()

Asynchronously reads body and deserializes JSON

4. OpenMeteoResponse

Populated C# object containing current and hourly weather   




Open-Meteo Response
       |
       |--------------------|
       |                    |
    Current               Hourly
       |                    |
    Save in DB          Skip index 0
       |                    |
 Check current          Map next 24 hours
 conditions                  |
                         Keep in memory
                              |
                       Check forecast


WeatherBackgroundService

Calls CreateAsync()

IWeatherReadingRepository

Defines the method contract

WeatherReadingRepository

Implements the database insertion using Dapper

MySQL — weather_readings                       