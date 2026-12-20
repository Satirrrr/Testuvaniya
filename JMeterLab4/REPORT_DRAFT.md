# Лабораторна робота №4
**Тема:** Тестування продуктивності з використанням JMeter
**Варіант 12:** https://www.lifecell.ua/uk/
**GitHub:** <вставте посилання>

## Мета
Закріпити на практиці тестування Web-додатків з використанням інструмента JMeter.

## Короткі теоретичні відомості
**Тестування продуктивності** — перевірка швидкості, стабільності та масштабованості системи під навантаженням.
Основні види:
- *Load testing* — поведінка при очікуваному навантаженні;
- *Stress testing* — навантаження понад норму для пошуку межі працездатності;
- *Spike testing* — різкі стрибки навантаження;
- *Endurance (soak) testing* — тривала робота під навантаженням.

**Apache JMeter** — безкоштовний Java-інструмент для навантажувального тестування. Ключові поняття:
- **Test Plan** — сценарій тесту;
- **Thread Group** — група віртуальних користувачів (кількість потоків, ramp-up, кількість циклів);
- **Sampler** — запит (HTTP Request);
- **Config Elements** — HTTP Request Defaults, Header/Cookie/Cache Manager;
- **Timer** — затримка між запитами (think time);
- **Assertion** — перевірка відповіді;
- **Listener** — збір і відображення результатів.

Ключові метрики: *Average / Median / 90% Line / 95% Line / 99% Line* (час відповіді), *Min/Max*, *Error %*, *Throughput* (запитів за секунду), *Std. Dev.*

## Хід роботи
1. Встановлено Java та Apache JMeter 5.6.x.
2. Створено Test Plan `lifecell_performance_test.jmx` (файл у репозиторії).
3. Додано HTTP Request Defaults (www.lifecell.ua, https), HTTP Header Manager, Cookie Manager, Cache Manager.
4. Створено три Thread Group: Baseline (1 користувач), Load (20 користувачів, ramp-up 20 с, 5 циклів), Stress (50 користувачів, ramp-up 30 с, 3 цикли).
5. У кожну групу додано 4 HTTP-запити (головна, тарифи, інтернет, підтримка), Response Assertion (код 200; текст «lifecell» на головній) та Constant Timer 1000 мс.
6. Додано Listeners: Summary Report, Aggregate Report, View Results Tree.
7. Тест запущено з командного рядка: `jmeter -n -t lifecell_performance_test.jmx -l results/results.jtl -e -o report`.
8. Проаналізовано HTML-дашборд.

*[Тут вставте скріншоти: структура Test Plan, Thread Group, Summary Report, Aggregate Report, графіки з report/index.html]*

## Результати
| Група | Samples | Average, мс | 90% Line, мс | Error % | Throughput, req/s |
|---|---|---|---|---|---|
| Baseline | | | | | |
| Load | | | | | |
| Stress | | | | | |

*[Заповніть із Aggregate Report після запуску.]*

## Висновки
*[Напишіть за своїми числами. Шаблон:]*
У роботі за допомогою JMeter проведено тестування продуктивності сайту lifecell.ua. Побудовано план з трьох сценаріїв навантаження. Середній час відповіді при одному користувачі становив ___ мс, при 20 користувачах — ___ мс, при 50 — ___ мс. Відсоток помилок: ___ / ___ / ___. Пропускна здатність зросла/не зросла з ___ до ___ запитів/с. Отже, сайт [стабільно працює / починає деградувати] при навантаженні ___. Набуто практичних навичок створення тест-плану, налаштування Thread Group, assertions, збору метрик і формування HTML-звіту.
