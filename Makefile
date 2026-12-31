RELEASE_WIN_DIR = release/bin/windows
RUNTIME_WIN = -r win-x64

RELEASE_LINUX_DIR = release/bin/linux
RUNTIME_LINUX = -r linux-x64

run: 
	@dotnet run

watch:
	@dotnet watch

build:
	@dotnet build

release-window:
	dotnet publish -c Release $(RUNTIME_WIN) -o $(RELEASE_WIN_DIR)

release-linux:
	dotnet publish -c Release $(RUNTIME_LINUX) -o $(RELEASE_LINUX_DIR)

clean:
	rm -rf build/

