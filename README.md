# 🚀 Software Architecture & Engineering Lab

<p align="center">
  <img src="https://img.shields.io/badge/.NET-Software%20Architecture-512BD4?style=for-the-badge&logo=dotnet&logoColor=white" />
  <img src="https://img.shields.io/badge/C%23-Development-239120?style=for-the-badge&logo=csharp&logoColor=white" />
  <img src="https://img.shields.io/badge/Docker-Containers-2496ED?style=for-the-badge&logo=docker&logoColor=white" />
  <img src="https://img.shields.io/badge/Azure-Cloud%20Computing-0078D4?style=for-the-badge&logo=microsoftazure&logoColor=white" />
</p>

<p align="center">
  <strong>Un laboratorio práctico para aprender, experimentar y aplicar principios de arquitectura de software, patrones de diseño y buenas prácticas de ingeniería.</strong>
</p>

---

## 📖 About This Repository

Este repositorio es un espacio de aprendizaje y experimentación enfocado en el diseño y desarrollo de aplicaciones modernas utilizando **.NET y C#**.

El objetivo es comprender cómo diseñar soluciones escalables, mantenibles, testeables y preparadas para entornos de producción, explorando diferentes estilos arquitectónicos, patrones de diseño, principios de ingeniería y herramientas del ecosistema .NET.

No se trata solamente de aprender a escribir código, sino de entender **por qué, cuándo y cómo aplicar cada concepto en proyectos reales**.

## 🗺️ Learning Roadmap

Los temas están organizados por áreas de conocimiento para facilitar el aprendizaje progresivo.

### 1. 🏗️ Software Architecture

Exploración de diferentes estilos y enfoques arquitectónicos.

| Tema | Descripción |
|---|---|
| N-Layer Architecture | Separación de responsabilidades por capas. |
| Clean Architecture | Independencia de frameworks e infraestructura. |
| Hexagonal Architecture | Puertos y adaptadores. |
| Onion Architecture | Organización del dominio y dependencias. |
| Microservices Architecture | Diseño de sistemas distribuidos. |
| Monolithic Architecture | Aplicaciones monolíticas y sus características. |

### 2. 🧩 Design Patterns

Implementación de patrones de diseño aplicados al desarrollo de software.

- Dependency Injection (DI).
- Repository Pattern.
- Unit of Work Pattern.
- Factory Pattern.
- Strategy Pattern.
- Adapter Pattern.
- Decorator Pattern.
- CQRS (Command Query Responsibility Segregation).
- Mediator Pattern.

### 3. 💎 SOLID Principles

Estudio y aplicación de los cinco principios fundamentales de diseño orientado a objetos.

| Principio | Concepto |
|---|---|
| S — Single Responsibility | Responsabilidad única. |
| O — Open/Closed | Abierto a extensión, cerrado a modificación. |
| L — Liskov Substitution | Sustitución de Liskov. |
| I — Interface Segregation | Segregación de interfaces. |
| D — Dependency Inversion | Inversión de dependencias. |

### 4. 🛡️ API Engineering

Construcción de APIs RESTful siguiendo buenas prácticas y estándares.

- RESTful API Design.
- API Versioning.
- HTTP Methods & Status Codes.
- Middleware Pipeline.
- Global Exception Handling.
- Request & Response Models.
- FluentValidation.
- Swagger / OpenAPI.
- ReDoc.
- Pagination, Filtering & Sorting.
- Authentication & Authorization.

### 5. ⚡ Performance & Resilience

Implementación de mecanismos para mejorar la disponibilidad, estabilidad y rendimiento de las aplicaciones.

- Health Checks.
- Rate Limiting.
- Caching Strategies.
- Redis Integration.
- Retry Pattern.
- Circuit Breaker.
- Timeout Pattern.
- Fallback Pattern.
- Resilience Pipelines.
- Polly.

### 6. 🧪 Testing & Quality Assurance

Prácticas enfocadas en garantizar la calidad y confiabilidad del software.

- Test-Driven Development (TDD).
- Unit Testing.
- Integration Testing.
- Mocking & Test Doubles.
- xUnit.
- Moq.
- Bogus (Fake Data Generation).
- Code Coverage.
- Static Code Analysis.
- Code Quality Metrics.

### 7. 🐳 DevOps & Cloud

Aprendizaje de herramientas y procesos para empaquetar, desplegar y ejecutar aplicaciones.

- Docker.
- Docker Compose.
- Containerization.
- Multi-stage Docker Builds.
- Environment Configuration.
- CI/CD Fundamentals.
- Microsoft Azure.
- Cloud Deployment.
- Application Configuration & Secrets.

---

## 🛠️ Technology Stack

Tecnologías y herramientas utilizadas durante el proceso de aprendizaje.

### Backend & Frameworks

<p>
  <img src="https://skillicons.dev/icons?i=cs,dotnet,redis" />
</p>

### Databases & Infrastructure

<p>
  <img src="https://skillicons.dev/icons?i=postgres,mysql,sqlserver,docker" />
</p>

### Testing & Documentation

<p>
  <img src="https://skillicons.dev/icons?i=postman,swagger" />
</p>

### Cloud & DevOps

<p>
  <img src="https://skillicons.dev/icons?i=azure,github,git,githubactions" />
</p>

### Tools & Libraries

| Technology | Purpose |
|---|---|
| Entity Framework Core | Object Relational Mapping (ORM). |
| Dapper | Lightweight SQL mapping. |
| FluentValidation | Validation of application inputs. |
| Bogus | Generation of realistic fake data. |
| xUnit | Unit testing framework. |
| Moq | Mocking dependencies in tests. |
| Polly | Resilience and transient-fault handling. |
| Redis | Distributed caching and data storage. |
| Swagger | API documentation and exploration. |
| ReDoc | OpenAPI documentation. |

---

## 🏛️ Architectural Concepts

Una de las metas principales de este repositorio es comprender cómo se organizan las dependencias entre las diferentes capas de una aplicación.

Ejemplo conceptual de Clean Architecture:

```mermaid
flowchart TD
    API["Presentation / API"]
    APP["Application"]
    DOMAIN["Domain"]
    INFRA["Infrastructure"]
    DB[("Database")]
    EXT["External Services"]

    API --> APP
    INFRA --> APP
    APP --> DOMAIN
    INFRA --> DOMAIN
    INFRA --> DB
    INFRA --> EXT

    style DOMAIN fill:#198754,color:#fff
    style APP fill:#2563eb,color:#fff
    style API fill:#7c3aed,color:#fff
    style INFRA fill:#b45309,color:#fff
```

**Dependency Rule:** las dependencias deben apuntar hacia el núcleo de la aplicación. El dominio no debe depender de detalles de infraestructura o presentación.

---

## 📊 Software Quality & Engineering

También se exploran métricas y prácticas para evaluar la calidad del código y tomar mejores decisiones de diseño.

| Métrica / Concepto | Objetivo |
|---|---|
| Cyclomatic Complexity | Medir la complejidad de las rutas de ejecución. |
| Code Coverage | Medir cuánto código ejecutan las pruebas. |
| Maintainability | Evaluar la facilidad de mantenimiento. |
| Coupling | Analizar el acoplamiento entre componentes. |
| Cohesion | Evaluar la cohesión de las responsabilidades. |
| Technical Debt | Identificar y gestionar deuda técnica. |
| SOLID Compliance | Evaluar el cumplimiento de principios de diseño. |

---

## 🎯 Learning Goals

- [ ] Comprender los principales estilos de arquitectura de software.
- [ ] Diseñar aplicaciones utilizando N-Layer Architecture.
- [ ] Implementar Clean Architecture y arquitectura hexagonal.
- [ ] Comprender cuándo utilizar una arquitectura de microservicios.
- [ ] Aplicar patrones de diseño y principios SOLID.
- [ ] Construir APIs RESTful escalables y versionadas.
- [ ] Implementar validaciones y manejo global de excepciones.
- [ ] Integrar Redis como mecanismo de caché.
- [ ] Implementar Health Checks y Rate Limiting.
- [ ] Aplicar patrones de resiliencia.
- [ ] Desarrollar pruebas utilizando TDD.
- [ ] Implementar pruebas unitarias y de integración.
- [ ] Evaluar métricas de calidad de software.
- [ ] Contenerizar aplicaciones utilizando Docker.
- [ ] Desplegar aplicaciones en Microsoft Azure.

---

## 📚 Learning Philosophy

Este repositorio sigue algunos principios fundamentales:

- **Learn by Doing:** aprender implementando y experimentando.
- **Understand Before Implementing:** comprender el problema antes de aplicar una solución.
- **Clean Code:** escribir código legible, mantenible y organizado.
- **Continuous Improvement:** revisar, refactorizar y mejorar constantemente.
- **Practical Engineering:** aplicar los conceptos en escenarios cercanos a proyectos reales.

---

## 🌱 Purpose

La arquitectura de software no consiste en utilizar la mayor cantidad de patrones o tecnologías posibles, sino en saber tomar decisiones de diseño adecuadas según las necesidades del sistema.

Este laboratorio representa un proceso continuo de aprendizaje, experimentación y crecimiento como desarrollador de software.

<p align="center">
  <strong>Learn. Build. Refactor. Improve. 🚀</strong>
</p>

<p align="center">
  <i>Software Architecture | .NET | Clean Code | Engineering Practices</i>
</p>