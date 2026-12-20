@echo off
REM Run from this folder. JMeter's bin directory must be in PATH (or edit the line below).
if exist report rmdir /s /q report
if exist results\results.jtl del results\results.jtl
"C:\JMeter\apache-jmeter-5.6.3\bin\jmeter.bat" -n -t lifecell_performance_test.jmx -l results\results.jtl -e -o report
echo Done. Open report\index.html
