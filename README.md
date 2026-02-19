# 🏦 Bank Operation Management System

![C#](https://img.shields.io/badge/c%23-%23239120.svg?style=for-the-badge&logo=c-sharp&logoColor=white)
![.Net](https://img.shields.io/badge/.NET-5C2D91?style=for-the-badge&logo=.net&logoColor=white)
![MicrosoftSQLServer](https://img.shields.io/badge/Microsoft%20SQL%20Server-CC2927?style=for-the-badge&logo=microsoft%20sql%20server&logoColor=white)

An Enterprise-Level Banking Operation Module built with **C# Windows Forms** and **MS SQL Server**, utilizing an **N-Tier Architecture**. This project was developed to manage daily bank branch operations seamlessly, securely, and efficiently.

## 🌟 Key Features

* **ACID Compliant Transactions:** Implemented `System.Transactions.TransactionScope` to ensure atomic banking operations (All-or-Nothing principle). If a money transfer fails mid-process, the entire transaction is rolled back, preventing data inconsistency.
* **Separation of Concerns (SoC):** The project strictly follows Clean Code principles. UI forms have no business logic; they only handle presentation. All calculations and validations are managed by the Business layer.
* **Live Exchange Rates Integration:** Fetches real-time currency rates (USD, EUR, GBP) using external REST APIs (`ExchangeRate-API`) integrated via `HttpClient` and `Newtonsoft.Json`.
* **Dynamic Fee Calculation:** Business services dynamically calculate transaction fees based on transaction types (Transfer, EFT) and amounts.
* **Comprehensive Dashboard:** Real-time statistics showing daily money volume, active customers, and the latest transaction history.

## 🏗️ Architecture (N-Tier)

The solution is divided into 4 decoupled layers:

1. **Entities:** Contains database models (e.g., `Customer`, `Account`, `BankTransaction`) and API response objects (DTOs).
2. **Data Access (DAL):** Handles direct database operations (CRUD) using Entity Framework.
3. **Business:** Contains the core logic. Separated into `Managers` (for database entities) and `Services` (for external APIs and calculations).
4. **UI (User Interface):** Windows Forms application that consumes Business layer services to present data to the end-user.

## 🚀 How to Run the Project

**1. Clone the repository:**
> git clone https://github.com/erenngezerr/Halkbank-Operation-Management-System.git

**2. Setup the Database:**
* Open **MS SQL Server Management Studio (SSMS)**.
* Run the `HalkbankDB_CreateScript.sql` file included in the root directory. This script will automatically create the database, the required tables, and populate it with initial test data.

**3. Restore NuGet Packages:**
* Open the solution in Visual Studio.
* Right-click the Solution and select *Restore NuGet Packages* (Ensure `Newtonsoft.Json` is installed).

**4. Run the Application:**
* Set `Halkbank.OperationManagement.UI` as the Startup Project and press `F5`.

## 🛠️ Technologies Used

* **Language:** C#
* **Framework:** .NET Framework / WinForms
* **Database:** MS SQL Server
* **ORM:** Entity Framework
* **External Libraries:** Newtonsoft.Json
* **Architecture:** N-Tier, Dependency-Aware

---
*Developed by Eren as a comprehensive banking module showcase.*
