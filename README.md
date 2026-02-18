# C# Supabase CRUD Tutorial

This repository demonstrates how to use Supabase with a C# (.NET) console application.

We connect to a PostgreSQL database hosted on Supabase and implement full CRUD (Create, Read, Update, Delete) operations step by step.

Youtube channel : https://www.youtube.com/@turtlecode

---

## 🚀 Overview

In this project you will learn how to:

- Create a Supabase project
- Retrieve the .NET Transaction Pooler connection string
- Configure a C# console application
- Connect to a PostgreSQL database
- Perform Create, Read, Update, and Delete operations
- Use parameterized queries for security

---

## 🛠 Technologies

- C# (.NET)
- PostgreSQL
- Npgsql
- Supabase

---

## 📦 Installation & Setup

1. Create a new project on Supabase.
2. Go to the database connection settings.
3. Select **.NET** and **Transaction Pooler**.
4. Copy the generated connection string.
5. Create a C# console project.
6. Install the required PostgreSQL (Npgsql) package.
7. Create an `appsettings.json` file and add your connection string.
8. Replace the password placeholder with your actual database password.
9. Run the project.

---

## 🗄 Database Schema

The example uses a simple `users` table:

- `id` – bigserial primary key
- `name` – text (not null)
- `email` – text (unique, not null)
- `created_at` – timestamptz (default now)

---

## ✅ Features

- Database connection test
- Insert new user
- Update existing user
- Delete user
- Console-based interaction

---

## 📚 Related Video

This repository is based on a step-by-step YouTube tutorial explaining Supabase integration with C#.

---

## ⭐ Support

If you found this project helpful:

- Star this repository
- Subscribe to the YouTube channel
- Keep learning and building 🚀
