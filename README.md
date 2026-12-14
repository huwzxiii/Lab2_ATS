# Лабораторна робота №2 — Web тестування з використанням Selenium

**Варіант 21.** Сайт: https://www.globalsqa.com/angularJs-protractor/BankingProject
Вхід: **Bank Manager Login**, операція: **Sort Post Code**.

Стек: C# (.NET 10), Selenium WebDriver 4, SpecFlow 3.9 (BDD, Gherkin), NUnit 3, FluentAssertions, Page Object Pattern.

## Структура

```
lab2/
├── Lab2.BankingProject.sln
└── BankingProject.Tests/
    ├── Features/SortPostCode.feature      # опис поведінки мовою Gherkin
    ├── StepDefinitions/SortPostCodeSteps.cs  # прив'язка кроків Gherkin до коду
    ├── Pages/                            # Page Objects
    │   ├── BasePage.cs                   # спільні очікування та дії
    │   ├── LoginPage.cs                  # сторінка вибору входу
    │   ├── ManagerPage.cs                # вкладки менеджера
    │   ├── AddCustomerPage.cs            # форма Add Customer
    │   └── CustomersPage.cs              # таблиця клієнтів і сортування
    ├── Hooks/WebDriverHooks.cs           # запуск і закриття браузера для кожного сценарію
    ├── Drivers/DriverFactory.cs          # налаштування ChromeDriver
    └── specflow.json
```

## Сценарії

| Сценарій | Що перевіряє |
|---|---|
| First click on Post Code sorts … descending | 1-й клік: спадання + стрілка "up" |
| Second click on Post Code sorts … ascending | 2-й клік: зростання + стрілка "down" |
| Sort direction toggles on every click (Outline, 4 приклади) | напрямок змінюється при кожному кліку |
| Default customers are shown in the expected Post Code order | точний порядок: E55555, E55656, E725JB, E859AB, E89898 |
| A newly added customer takes the correct place after sorting | новий клієнт з Post Code E00001 стає першим (зростання) та останнім (спадання) |

Разом: 8 тестів.

## Запуск на macOS

Потрібні .NET SDK (8+) і Google Chrome. ChromeDriver Selenium Manager завантажує сам.

```bash
cd ~/Desktop/lab-tests/lab2
dotnet test --logger "console;verbosity=normal"
```

Без вікна браузера:

```bash
HEADLESS=1 dotnet test
```

У VS Code: відкрийте папку `lab2`, встановіть рекомендовані розширення (C# Dev Kit, Cucumber).
Тести видно у вкладці **Testing**. Також можна запустити `Terminal → Run Task → test (with browser)`.

Якщо сценарій падає, скріншот зберігається в `BankingProject.Tests/bin/Debug/net10.0/Screenshots/`.
