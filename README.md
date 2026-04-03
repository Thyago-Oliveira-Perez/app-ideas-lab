# 🏗️ Idea-to-System Lab

This repository is based on the
[App Ideas Collection](https://github.com/Thyago-Oliveira-Perez/app-ideas),
but with a different goal:

> Transform simple ideas into **real-world, production-oriented applications**.

---

## 🎯 Purpose

I’m a mid-level **C#/.NET developer**, using this repository to deliberately strengthen my engineering foundation and grow toward senior-level responsibilities.

Instead of solving ideas in the simplest way possible, I focus on:

* Expanding small problems into complete systems
* Designing scalable and maintainable architectures
* Practicing real-world engineering decisions

---

## 💡 Core Concept

Each idea starts simple — but is intentionally evolved.

**Example: Bin2Dec**

A basic implementation would be:

* Read input
* Convert binary → decimal
* Print result

In this repository, the same idea can become:

* A **.NET API** with validation and error handling
* A **React frontend** with proper UX
* Caching strategies for repeated conversions
* Logging and observability
* Tests (unit + integration)
* Dockerized deployment

The goal is not the idea itself —
it’s how far it can be taken.

---

## 🧱 Core Stack

### Backend

* **ASP.NET Core (Web API)**
* C#
* Entity Framework Core
* Authentication & Authorization (JWT, Identity)

### Frontend

* **React**
* TypeScript

### Data & Infrastructure

* PostgreSQL
* Docker
* Caching strategies (in-memory, Redis - when relevant)

### Engineering Practices

* Clean Architecture
* SOLID principles
* Separation of concerns
* Testing (xUnit, integration tests, Jest)
* API design best practices

---

## 🏗️ Project Philosophy

Each project is treated as a **real system**, not a coding exercise.

That means:

* Clear architecture and layering
* Thoughtful trade-offs
* Production-like structure
* Incremental improvements and refactoring
* Documentation of decisions

---

## ✅ Engineering Standards

Across all projects, I aim to consistently apply:

* Input validation and error handling
* Clear API contracts
* Logging and observability
* Test coverage (unit and integration where applicable)
* Clean and readable code
* Meaningful commit history

Each project may evolve these standards further depending on its complexity.

---

## 📂 Repository Structure

```id="k2m4zp"
projects/
  /bin2dec/
    /backend/
    /frontend/
    README.md

  /todo-app/
  /url-shortener/
```

Each project is independent and may include:

* Fullstack implementation
* Architecture notes
* Future improvements
* Scaling considerations

---

## ⚙️ Environment & Tooling

To ensure consistency across all projects, this repository uses **mise** as the version manager.

**mise** allows each project (or the entire repo) to define exact tool versions, making development reproducible and predictable.

### Why mise?

* Consistent runtime versions across environments
* Simple onboarding for new contributors
* Avoids “works on my machine” issues
* Centralized toolchain management

### Tools Managed

* .NET SDK
* Node.js
* Package managers (npm, pnpm, etc.)

### Getting Started

1. Install mise:
   https://mise.jdx.dev/

2. Install all required tools:
   ```bash
   mise install
   ```

3. Activate the environment:
   ```bash
   mise activate
   ```

Each project may define additional requirements if needed.

---

## 📈 Evolution Approach

Projects are not “finished” — they evolve.

A typical progression:

1. Basic implementation
2. Proper structure and validation
3. Fullstack integration
4. Testing
5. Performance improvements
6. Production concerns (caching, logging, etc.)

---

## 🧠 Learning Philosophy

* **Depth over simplicity**
* **Real-world over toy solutions**
* **Systems thinking over isolated code**
* **Consistency over intensity**

---

## 🎯 Long-Term Goal

To become a stronger engineer by:

* Mastering fundamentals deeply
* Improving architectural thinking
* Building production-quality systems from simple ideas
* Gaining confidence in complex, real-world scenarios

---

## 📬 Feedback

Constructive feedback and discussions are always welcome.

---

⭐ If this approach resonates with you, consider giving the repository a star.
