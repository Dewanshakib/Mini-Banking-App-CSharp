# 🏦 Mini Banking System (C# Console App)

A simple **console-based banking application** written in **C#**.  
This project allows users to create either a **Savings** or **Current** account and perform basic banking operations like **deposit** and **withdraw**.

Perfect for **OOP practice** and beginners learning **.NET console applications**.

---

## ✨ Features

- Choose account type:
  - 1️⃣ Savings Account  
  - 2️⃣ Current Account
- Create account with a custom name
- Hardcoded account numbers:
  - Savings → `SA1001`  
  - Current → `SA2002`
- View current balance
- Deposit money (only positive amounts allowed)
- Withdraw money (prevents overdraft / insufficient balance)
- Clean menu loop until the user exits

---

## 🛠️ Technologies

- **C#** (.NET Console Application)
- Object-Oriented Programming (OOP)
- Console input/output

---

## 📁 Project Structure

```text
Mini-Banking-System/
├── Program.cs                ← Main menu + program logic
├── Savings.cs                ← Savings account class
├── Current.cs                ← Current account class
├── .gitignore
├── Mini-Banking-System.csproj
└── README.md
```
---
## ▶️ How to Run
### Option 1: Using .NET CLI

```
git clone https://github.com/YOUR-USERNAME/Mini-Banking-System.git
cd Mini-Banking-System
```
dotnet restore
dotnet run

---

### Option 2: Using Visual Studio

1. Open the .sln or .csproj file
2. Press F5 to run

---

## 🧪 Sample Run

```
Select Account Type:
1. Savings Account
2. Current Account
1

Enter account name:
Dewan

Account created: Dewan, Account no: SA1001  
Current Balance: 0 Tk

Select Options:
1. Deposit
2. Withdraw
0. Exit
1

Enter the amount to deposit:
3000
Deposit successful  
Current balance: 3000

Select Options:
1. Deposit
2. Withdraw
0. Exit
2

Enter the amount for withdraw:
4000
You don't have sufficient balance for withdraw

Select Options:
1. Deposit
2. Withdraw
0. Exit
0

Thank you for using our banking system
```

---

## 🧠 Learning Goals

### Understand OOP concepts

1. Work with classes & methods
2. Implement basic input validation
3. Build menu-driven console applications

------


