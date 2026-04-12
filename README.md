# COURSE PROJECT: INFORMATION SYSTEM SECURITY

## Topic: Building a University Data Management System with Advanced Security Mechanisms

### 1. Project Introduction
This project focuses on building a Winform application to manage university data, implementing deep security solutions on the Oracle Database platform. The system not only handles management tasks (staff, students, courses, registration) but also applies strict security policies to protect data integrity and privacy according to information security standards.

### 2. Core Security Mechanisms
The system is designed and deployed based on 5 main security pillars:
* **RBAC (Role-Based Access Control):** Grants permissions based on user roles (Student, Lecturer, Academic Staff, Dean, etc.).
* **VPD (Virtual Private Database):** Implements row-level security, ensuring users can only access data within their authority and their respective unit.
* **OLS (Oracle Label Security):** Assigns security labels to data to control access based on the sensitivity of the information.
* **Audit:** Sets up a tracking system for all sensitive operations on the database for monitoring and reviewing purposes.
* **Recovery Data:** Configures automatic periodic backups and supports restoring data to a specific point in time to ensure system availability.

### 3. Team Members

| Student ID | Full Name | Contact Email | Role |
| :--- | :--- | :--- | :--- |
| 22120365 | Nguyen Thi Kieu Tien | kieutien.vl.qtk@gmail.com | Team Leader |
| 22120019 | Ban Huu Bang | banhuubang01@gmail.com | Member |
| 22120095 | Nguyen Xuan Hanh | hanhtyr@gmail.com | Member |
| 22120302 | Dang Quy | dangquyy1108@gmail.com | Member |

### 4. Installation and Deployment Guide

#### Step 1: Database Configuration
Requires Oracle Database. Go to the `sql_code` folder and run the files in the exact order below:
1.  `structure_db.sql`: Initializes the database, table structures, and user accounts.
2.  `insert_data.sql`: Inserts sample data into the system.
3.  `data_security_policies.sql`: Sets up data security policies including RBAC and VPD.
4.  `OLS.sql`: Configures Oracle Label Security labels.
5.  `Audit.sql`: Sets up monitoring and data audit policies.

#### Step 2: Run the Application
1.  Open the `.sln` file using Microsoft Visual Studio.
2.  Build and Run the project.

### 5. Test Login Information

To test security policies and permissions, you can use the following accounts:

* **Administrator Account:**
    * Username: `admin`
    * Password: `123`
* **User Account (Staff or Student):**
    * Username: `[User's ID]` (Example: Staff ID or Student ID).
    * Password: `[User's ID]`.

### 6. Technologies Used
* **Programming Language:** C# (.NET Framework)
* **UI Framework:** Windows Forms (Winforms)
* **Database Management System:** Oracle Database (Supporting advanced features: VPD, OLS, Audit, Backup & Recovery)

---
*Note: This project was made for research and study purposes for the Information System Security course.*
