# 🌟 Star Report (Async Report Generator)

## 📖 About

**Star Report** is a robust Proof of Concept (PoC) designed to
demonstrate asynchronous processing and event-driven architecture using
**.NET 9** and **RabbitMQ**.

The application simulates a real-world scenario where generating complex
reports is resource-intensive. Instead of blocking the user interface,
the system uses a queue-based approach (Fire-and-Forget) to handle heavy
workloads in the background, ensuring scalability and a responsive User
Experience (UX).

------------------------------------------------------------------------

## 🚀 Features

-   ⚛️ **Modern UI:** Built with React 18 and TypeScript (Vite) for a
    fast and responsive interface.\
-   ⚙️ **Event-Driven Backend:** Decoupled architecture using RabbitMQ
    to handle communication between the API and Workers.\
-   👷 **Background Workers:** Dedicated .NET 9 Worker Services to
    process "heavy" tasks without blocking the main API.\
-   🐳 **Full Docker Support:** Orchestrated with Docker Compose for a
    single-command setup.\
-   🔄 **Resilience:** Implements retry policies and Dead Letter Queues
    (DLQ) for robust message handling.

------------------------------------------------------------------------

## 🛠️ Technologies

  Layer               Technology
  ------------------- -------------------------------
  Front-End           React, TypeScript, Vite
  Back-End (API)      .NET 9 Web API (Minimal APIs)
  Back-End (Worker)   .NET 9 Worker Service
  Message Broker      RabbitMQ
  Database            SQL Server 2022
  Orchestration       Docker Compose

------------------------------------------------------------------------

## ⚙️ How to Run

### 🧰 Requirements

-   Docker & Docker Compose\
-   .NET 9 SDK *(Optional, for local development without Docker)*\
-   Node.js 18+ *(Optional, for local frontend development)*

------------------------------------------------------------------------

## 📥 Installation

Clone the repository:

``` bash
git clone https://github.com/luisstarlino/star-report.git
cd star-report
```

Setup environment variables *(optional, defaults are defined in
docker-compose.yml)*.

------------------------------------------------------------------------

## ▶️ Run with Docker (Recommended)

The easiest way to run the entire solution (Database, RabbitMQ, API,
Worker, and Frontend) is via Docker Compose:

``` bash
docker compose up -d --build
```

Access the services:

-   **Frontend:** http://localhost:3000\
-   **API Swagger:** http://localhost:5000/swagger\
-   **RabbitMQ Dashboard:** http://localhost:15672
    -   User: `guest`\
    -   Pass: `guest`

------------------------------------------------------------------------

## 📂 Project Structure

    StarReport/
    │
    ├── src/
    │   ├── StarReport.Api/       # .NET 9 Web API (Producer)
    │   ├── StarReport.Worker/    # .NET 9 Worker Service (Consumer)
    │   └── StarReport.Shared/    # Shared DTOs and Contracts
    │
    ├── web/                      # React Frontend Application
    ├── docker-compose.yml        # Infrastructure Orchestration
    └── README.md                 # Project Documentation

------------------------------------------------------------------------

## 📊 Workflow Architecture

A simplified view of how data flows through the Star Report system:

1.  User requests a report via React UI.\
2.  API receives the request, saves a **Pending** status to SQL Server.\
3.  API publishes a **ReportRequestedEvent** to RabbitMQ.\
4.  API returns **202 Accepted** immediately.\
5.  Worker consumes the message from the queue.\
6.  Worker processes the heavy logic (simulated delay).\
7.  Worker updates the database status to **Completed**.

------------------------------------------------------------------------

## 🧠 Next Steps

-   [ ] Implement SignalR for real-time notifications to the frontend\
-   [ ] Add MassTransit for advanced message bus configuration\
-   [ ] Implement a "Download" feature for reports (PDF/Excel)\
-   [ ] Add Authentication (JWT)

------------------------------------------------------------------------

## ✨ Contributions

Contributions are welcome!

1.  Fork the repository\

2.  Create a branch:

    ``` bash
    git checkout -b feature/my-new-feature
    ```

3.  Commit your changes:

    ``` bash
    git commit -m "Add some feature"
    ```

4.  Push the branch:

    ``` bash
    git push origin feature/my-new-feature
    ```

5.  Open a Pull Request

------------------------------------------------------------------------

## 📄 License

This project is licensed under the **MIT License**.

------------------------------------------------------------------------

## 🛡️ Contact

**Luis Starlino**\
📧 luis.guilherme009@gmail.com\
💼 LinkedIn
