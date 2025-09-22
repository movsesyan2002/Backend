# Car Showroom API

A web-based backend application for managing a car showroom. Built with **ASP.NET Core**, **Entity Framework Core**, **PostgreSQL**, and **AutoMapper**, following **Onion Architecture** principles.

---

## Table of Contents

- [Features](#features)
- [Tech Stack](#tech-stack)
- [Architecture](#architecture)
- [Getting Started](#getting-started)
- [API Endpoints](#api-endpoints)
- [Database Structure](#database-structure)
- [Mapping & DTOs](#mapping--dtos)
- [License](#license)

---

## Features

- Manage **cars**, **customers**, and **orders**.
- Track car details including **brand**, **model**, **VIN**, **year**, **color**, and **price**.
- Handle **order creation**, **update**, and **delete**.
- Fetch **orders by customer** and **date range**.
- Uses **DTOs and AutoMapper** for clean data transfer.
- Fully integrated with **PostgreSQL**.

---

## Tech Stack

- **Backend:** ASP.NET Core 8
- **Database:** PostgreSQL
- **ORM:** Entity Framework Core
- **Mapping:** AutoMapper
- **Dependency Injection:** Microsoft.Extensions.DependencyInjection
- **API Documentation:** Swagger / Swashbuckle

---

## Architecture

This project uses **Onion Architecture**:

