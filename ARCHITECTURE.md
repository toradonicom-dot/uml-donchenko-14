# Архитектура телемедицинской платформы (вариант 14)

## 1. Модель C4
- **Context:** система взаимодействует с Пациентом, Врачом, ЕМИАС, Платёжным шлюзом и Сервисом видеосвязи. См. `06-c4/01-context.puml`.
- **Container:** веб-клиент (React), Backend API (Kotlin), БД (PostgreSQL), очередь (RabbitMQ). См. `06-c4/02-container.puml`.
- **Component:** внутри Backend API — контроллеры, сервисы, репозитории. См. `06-c4/03-component.puml`.
- **Dynamic:** сценарий видеоконсультации. См. `06-c4/04-dynamic.puml`.

## 2. Сравнение C4-PlantUML и Structurizr DSL
См. `06-c4/comparison.md`.

## 3. Архитектурные решения
- ADR-0001: выбор PostgreSQL.
- ADR-0002: асинхронная интеграция с ЕМИАС через RabbitMQ.
- ADR-0003: использование WebRTC.

## 4. Аудит согласованности
См. `consistency-check.md`.
