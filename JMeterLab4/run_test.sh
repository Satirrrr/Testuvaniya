#!/usr/bin/env bash
rm -rf report results/results.jtl
jmeter -n -t lifecell_performance_test.jmx -l results/results.jtl -e -o report
echo "Done. Open report/index.html"
