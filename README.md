# SimpleBanking API

A minimal dockerized ASP.NET Core REST API for simple banking operations: create accounts, deposit, withdraw, and transfer money. 

## Stack

- ASP.NET Core
- Entity Framework Core
- PostgreSQL

---

## Quick Start (Run Locally with Docker Compose)

> These instructions assume you have **Docker Desktop** installed and running.

### 1) Clone the repo

```bash
git clone https://github.com/F0rsV/SimpleBanking.git
cd SimpleBanking
```

### 2) Build and run containers

```bash
docker compose down -v   # optional: remove old containers and volumes
docker compose build
docker compose up
```

### 3) Open Swagger

Once everything is up, open: http://localhost:8080/swagger
