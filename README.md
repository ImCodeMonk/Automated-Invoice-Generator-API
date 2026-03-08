# Automated Invoice Generator API

This project is a **.NET 8 Web API** that generates professional **PDF invoices dynamically** using QuestPDF.

---

## Features

- Generate invoices dynamically
- Export invoices as PDF
- REST API built with ASP.NET Core
- Clean architecture structure
- Swagger API documentation

---

## Technologies Used

- .NET 8
- ASP.NET Core Web API
- QuestPDF
- Swagger

---

## API Endpoint

Generate Invoice

POST /api/invoice/generate

Example Request

{
  "invoiceNumber": "INV-1001",
  "customerName": "John Doe",
  "items": [
    {
      "description": "Website Development",
      "price": 500
    },
    {
      "description": "Hosting",
      "price": 100
    }
  ]
}

---

## How to Run

Clone repository

git clone https://github.com/ImCodeMonk/Automated-Invoice-Generator-API.git

Run project

dotnet run

Open Swagger

https://localhost:<port>/swagger

---

## Architecture Diagram

                +----------------------+
                |        Client        |
                |  (Postman / Browser) |
                +----------+-----------+
                           |
                           v
                +----------------------+
                |   InvoiceController  |
                |     API Layer        |
                +----------+-----------+
                           |
                           v
                +----------------------+
                |   Invoice Service    |
                |   Business Logic     |
                +----------+-----------+
                           |
                           v
                +----------------------+
                |   Domain Models      |
                |  Invoice / Items     |
                +----------+-----------+
                           |
                           v
                +----------------------+
                |      QuestPDF        |
                |   PDF Generation     |
                +----------+-----------+
                           |
                           v
                +----------------------+
                |      Hangfire        |
                | Background Jobs      |
                +----------+-----------+
                           |
                           v
                +----------------------+
                |     Invoice PDF      |
                |    API Response      |
                +----------------------+

## Author

ImCodeMonk  
https://github.com/ImCodeMonk