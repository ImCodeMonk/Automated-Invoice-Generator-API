# Invoice Generator API

A RESTful API built with .NET for managing invoices and generating PDF invoices.

## Tech Stack

- .NET 8 Web API
- MongoDB
- QuestPDF
- Swagger

## Features

- Create Invoice
- Get All Invoices
- Pagination
- Filter by Client
- Mark Invoice as Paid
- Delete Invoice
- Generate PDF Invoice

## Project Structure

Domain → Entities  
Application → Interfaces  
Infrastructure → Repositories / Services  
Controllers → API Endpoints  

## Setup Instructions

### Clone Repository

```
git clone https://https://github.com/ImCodeMonk/invoice-generator-api.git
```

### Run MongoDB

Make sure MongoDB is running locally:

```
mongodb://localhost:27017
```

### Run API

```
dotnet restore
dotnet run
```

### Open Swagger

```
https://localhost:xxxx/swagger
```

## API Endpoints

Create Invoice

```
POST /api/invoice
```

Get Invoices

```
GET /api/invoice
```

Download Invoice PDF

```
GET /api/invoice/{invoiceId}/pdf
```

## Future Improvements

- Authentication
- Email invoice delivery
- Frontend dashboard