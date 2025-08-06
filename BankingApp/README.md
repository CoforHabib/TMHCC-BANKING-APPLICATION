# Banking Application API Documentation

## Overview
This is a Banking Application designed for bank employees. It provides various APIs to manage user accounts, transactions, and authentication.

## APIs

### Authentication
- **Login**
  - **URL:** `POST /api/auth/login`
  - **Description:** Authenticates an employee and returns a JWT token.
  
- **Logout**
  - **URL:** `POST /api/auth/logout`
  - **Description:** Logs out an employee and invalidates the JWT token.

### Accounts
- **Create User Account**
  - **URL:** `POST /api/accounts/create`
  - **Description:** Creates a new user account.

- **Delete User Account**
  - **URL:** `DELETE /api/accounts/delete/{accountNo}`
  - **Description:** Deletes a user account by account number.

- **Show User Account**
  - **URL:** `GET /api/accounts/{accountNo}`
  - **Description:** Retrieves details of a user account by account number.

### Transactions
- **Credit**
  - **URL:** `POST /api/transactions/credit`
  - **Description:** Adds balance to a user account.

- **Debit**
  - **URL:** `POST /api/transactions/debit`
  - **Description:** Withdraws balance from a user account.

- **Transfer**
  - **URL:** `POST /api/transactions/transfer`
  - **Description:** Transfers balance from one user account to another.

## Database Schema
The application uses a SQL database to manage data. The schema includes tables for Employee, User, UserOfflineTransaction, and Transfer.

## Setup Instructions
1. Clone the repository.
2. Set up the database using the provided SQL script in `BankingApp.API/Data/DatabaseSchema.sql`.
3. Configure the database connection string in `BankingApp.API/appsettings.json`.
4. Run the application.

## Conclusion
This API provides essential functionalities for bank employees to manage user accounts and transactions efficiently.