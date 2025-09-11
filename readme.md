# Internet Checker - WinForms App

This is a simple C# WinForms application that checks your internet connection every 10 seconds.

- Shows **Connected** (Green) or **Disconnected** (Red) on the window.
- Plays a sound only once when the connection status changes (Connected / Disconnected).
- The window stays **always on top**.

## Prerequisites

- **Windows OS**
- **.NET 7 SDK** (or later)
- **VS Code** with C# extension

## 1️⃣ Install .NET SDK

1. Go to [.NET Downloads](https://dotnet.microsoft.com/en-us/download)
2. Download and install **.NET SDK** for Windows.
3. Verify installation in terminal:

```bash
dotnet --version
```

2️⃣ Set up VS Code for C#

Open VS Code

Install the following extensions:

C# (by Microsoft)
Optional: C# Dev Kit for advanced features
Enable Format on Save (optional):
Go to Settings (Ctrl + ,) → search for Format On Save → check Editor: Format On Save

3️⃣Project Setup
1.Open terminal in your desired folder.
2.Create a new WinForms project:

```bash
dotnet new winforms -o InternetChecker
cd InternetChecker
```

3.Replace `Program.cs` with the provided source code.
4.Create a folder `Sounds/` inside the project and add:

- `connected.wav` → sound for connection
- `disconnected.wav` → sound for disconnection

5. Update `InternetChecker.csproj` to include WAV files:

```
<ItemGroup>
  <EmbeddedResource Include="Sounds\connected.wav" />
  <EmbeddedResource Include="Sounds\disconnected.wav" />
</ItemGroup>
```

## 4️⃣ Run the Project

```
dotnet run
```

A window will appear showing the internet status.

- **Green** → Connected
- **Red** → Disconnected

## 5️⃣ Publish to EXE

1. Open terminal in project folder.
2. Publish a ​**self-contained EXE**​:

```
dotnet publish -c Release -r win-x64 --self-contained true /p:PublishSingleFile=true
```

- `-c Release` → Release build
- `-r win-x64` → Windows 64-bit
- `--self-contained true` → includes .NET Runtime in EXE
- `/p:PublishSingleFile=true` → creates a single EXE file

3. Published EXE location:

`InternetChecker\bin\Release\net7.0-windows\win-x64\publish\InternetChecker.exe`

## 6️⃣ Notes

- The program uses **Ping to 8.8.8.8** (Google DNS) to check the internet.
- Sounds are played **only once** per connection status change.
- For smaller EXE size, you can use **framework-dependent publish** if the target system has .NET installed:

```
dotnet publish -c Release -r win-x64 /p:PublishSingleFile=true --self-contained false
```
