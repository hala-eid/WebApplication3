# GeocoderProxy Web API

This is a **.NET 6 Web API** project that acts as a proxy for the Amazon Geocoder endpoint. It accepts geocoding requests, forwards them to the Amazon API, and returns a strongly typed response.

## Features
- Accepts POST requests with fields:
  - `address`
  - `consignee_tel`
  - `date`
  - `dest_city`
  - `dest_country`
  - `id`
- Forwards requests to Amazon Geocoder endpoint with required headers and API key.
- Deserializes Amazon response into a **GeocodeResponse** model.
- Returns typed response to the client.
- Swagger enabled for easy testing.

## Sample Request
```json
{
  "address": "123 Main St",
  "consignee_tel": "1234567890",
  "date": "2025-11-08",
  "dest_city": "Dubai",
  "dest_country": "UAE",
  "id": "D30CC20"
}
