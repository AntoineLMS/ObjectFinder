# ObjectFinder

A .NET console application that reads a tree-shaped description of a building and tells the user how to reach a chosen item, step by step.

## Solution overview

**How it works**

1. On startup, the app loads the data file: either the path given on the command line, or the `Data.txt` shipped with the project.
2. The file is parsed into a list of items. Each item has a name and the ordered list of steps that lead to it.
3. The items are shown in alphabetical order in a numbered menu.
4. The user types a number to see the path to that item, or `q` to quit. Invalid input shows an error and the menu appears again.

**Parsing**

Each line is either a step (marked with `+`) or an item (marked with `Item:`). The depth of a line is the length of its prefix divided by 3 (`├──`, `|  `, `└──`, or 3 spaces per level).
The parser keeps the current path as a list of steps:
- a step one level deeper is appended to the path;
- a step at the same level or a shallower one first cuts the path back to that depth, then is appended;
- an item gets a copy of the current path.

**Architecture**
The code is split into small, single-purpose parts:

| Folder / file | Role |
|---|---|
| `Model/Item.cs` | An item: its name and its path |
| `Services/IDataSource.cs` | Interface for where items come from |
| `Services/FileDataService.cs` | Reads the text file |
| `Services/FileDataParser.cs` | Turns the lines into `Item`s |
| `View/IUserInterface.cs` | Interface for user interaction |
| `View/ConsoleAppUserInterface.cs` | Console version of the interface |
| `App.cs` | Application logic: menu loop and input checks |
| `Program.cs` | Entry point: finds the file, wires the dependencies, handles errors |


## Build and run

**Prerequisite:** [.NET 10 SDK](https://dotnet.microsoft.com/download) (`dotnet --version` to check).

```bash
git clone https://github.com/AntoineLMS/ObjectFinder.git
cd ObjectFinder

# Build
dotnet build

# Run with the bundled Data.txt
dotnet run

# Run with a custom data file
dotnet run -- path/to/MyData.txt
```

You can also run the built executable directly:

```bash
./bin/Debug/net10.0/ObjectFinder            # Linux / macOS
bin\Debug\net10.0\ObjectFinder.exe          # Windows
```
