.PHONY: build test demo clean

SOLUTION := src/CheckDependencies.sln
DEMO_DIR := samples/demo-workspace
DEMO_OUT := demo-output

build:
	dotnet build $(SOLUTION) --configuration Release

test:
	dotnet test $(SOLUTION) --verbosity minimal

demo:
	dotnet run --project src/CheckNugetPackages.DotNetCliTool -- $(DEMO_DIR) --report-type csv html md json --report-directory $(DEMO_OUT)

clean:
	dotnet clean $(SOLUTION)
	rm -rf $(DEMO_OUT)
