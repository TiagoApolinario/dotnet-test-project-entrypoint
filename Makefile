COVERAGE_DIR := TestResults
REPORT_DIR   := coverage-report

.PHONY: test coverage

test:
	dotnet test

coverage:
	dotnet tool restore
	rm -rf $(COVERAGE_DIR) $(REPORT_DIR)
	dotnet test --collect:"XPlat Code Coverage" --results-directory $(COVERAGE_DIR) --settings coverage.runsettings
	dotnet reportgenerator \
		-reports:"$(COVERAGE_DIR)/**/coverage.cobertura.xml" \
		-targetdir:"$(REPORT_DIR)" \
		-reporttypes:Html
	xdg-open $(REPORT_DIR)/index.html 2>/dev/null || open $(REPORT_DIR)/index.html 2>/dev/null || true
