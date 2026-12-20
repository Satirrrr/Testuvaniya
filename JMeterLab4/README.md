# Lab 4 – Performance testing with Apache JMeter (variant 12: https://www.lifecell.ua/uk/)

## Before you run (important)
1. Install Java 8+ and Apache JMeter 5.6.x (https://jmeter.apache.org/download_jmeter.cgi).
2. Open https://www.lifecell.ua/uk/ in a browser and copy the real paths of the Tariffs,
   Home Internet and Support pages. Put them into the **User Defined Variables** of the test plan
   (`PATH_TARIFFS`, `PATH_INTERNET`, `PATH_SUPPORT`). The defaults in the file are placeholders.
3. Open `lifecell_performance_test.jmx` in JMeter GUI (File -> Open) and press the green Start button
   for a first check with the Baseline group.

## Test plan structure
- HTTP Request Defaults (host from `${HOST}`, https), Header Manager (User-Agent, Accept-Language),
  Cookie Manager, Cache Manager (cleared every iteration)
- 3 thread groups, executed one after another:
  | Group | Users | Ramp-up | Loops | Purpose |
  |---|---|---|---|---|
  | Baseline | 1 | 1 s | 5 | reference response time without load |
  | Load | 20 | 20 s | 5 | expected normal load |
  | Stress | 50 | 30 s | 3 | find degradation limits |
- 4 requests per iteration: Home, Tariffs, Internet, Support
- Assertions: HTTP 200, home page body contains "lifecell"
- Constant Timer = think time between requests
- Listeners: Summary Report, Aggregate Report, View Results Tree (errors only)

## Run from the command line (HTML dashboard report)
Windows: `run_test.bat`   Linux/Mac: `./run_test.sh`
Open `report/index.html` and take screenshots for the lab report.

## Note on the load
The numbers are deliberately small: this is a public production site of a real company.
Do not increase the users without permission.
