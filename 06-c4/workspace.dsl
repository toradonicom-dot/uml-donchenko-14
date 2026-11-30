workspace "Телемедицинская платформа" "Учебная модель" {
    model {
        patient = person "Пациент" "Записывается на приём"
        doctor = person "Врач" "Проводит приёмы"
        emias = softwareSystem "ЕМИАС" "Гос. система" "Внешняя"
        pay = softwareSystem "Платёжный шлюз" "Оплата" "Внешняя"
        video = softwareSystem "Сервис видеосвязи" "WebRTC" "Внешняя"
        tm = softwareSystem "Телемедицинская платформа" {
            web = container "Веб-клиент" "Личный кабинет" "React"
            api = container "Backend API" "Бизнес-логика" "Kotlin, Spring Boot" {
                cons = component "ConsultationController" "Запись и приём" "Spring MVC"
                consSvc = component "ConsultationService" "Логика консультаций" "Kotlin"
                emiasSvc = component "EmiasService" "Интеграция с ЕМИАС" "Kotlin"
            }
            db = container "Основная БД" "Данные" "PostgreSQL" "Database"
            queue = container "Очередь событий" "События" "RabbitMQ" "Queue"
        }
        patient -> web "Пользуется" "HTTPS"
        doctor -> web "Пользуется" "HTTPS"
        web -> api "Вызывает" "JSON/HTTPS"
        api -> db "Читает и пишет" "JDBC"
        api -> queue "Публикует события" "AMQP"
        api -> emias "Передаёт данные" "HTTPS"
    }
    views {
        systemContext tm "Context" { include * autolayout lr }
        container tm "Containers" { include * autolayout lr }
        component api "Components" { include * autolayout lr }
    }
}