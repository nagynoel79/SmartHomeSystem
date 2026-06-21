# 🏠 SmartHomeSystem

![C#](https://img.shields.io/badge/C%23-.NET%20Framework%204.7.2-239120?style=for-the-badge&logo=csharp&logoColor=white)
![.NET](https://img.shields.io/badge/.NET-Framework-512BD4?style=for-the-badge&logo=dotnet&logoColor=white)
![OOP](https://img.shields.io/badge/OOP-Design%20Patterns-orange?style=for-the-badge)
![License](https://img.shields.io/badge/License-MIT-blue?style=for-the-badge)

A C# console application that demonstrates **three classic Gang-of-Four (GoF) design patterns** through a simulated Smart Home control system. The project was created as an academic assignment and serves as a clean, well-documented reference for understanding structural and behavioural patterns in object-oriented design.

---

## ✨ Features

- 📻 **Radio channel browsing** — iterate over a list of channels without touching the underlying collection
- 📷 **PIN-protected security camera** — a proxy guards access to the real camera feed
- 🔔 **Extensible alert system** — a basic notifier is decorated at runtime with SMS capabilities
- 🗂 Fully documented with XML doc comments on every public API
- 🇬🇧 All code written in clean, professional English

---

## 🧩 Design Patterns

| Pattern | Class(es) | Role |
|---------|-----------|------|
| **Proxy** | `CameraProxy`, `SecurityCamera`, `ICameraStream` | Controls access to the camera behind PIN authentication — the real subject is only instantiated on successful login |
| **Iterator** | `SmartRadio`, `RadioIterator`, `IIterable`, `IIterator` | Traverses the radio channel list without exposing the internal `List<string>` collection to the caller |
| **Decorator** | `BasicNotifier`, `SmsDecorator`, `NotifierDecorator`, `INotifier` | Dynamically extends notification behaviour at runtime — wraps a basic console alert with an additional SMS notification |

---

## 🗂 Project Structure

```
SmartHomeSystem/
├── SmartHomeSystem/
│   ├── Program.cs              # Entry point — orchestrates all three patterns
│   │
│   ├── — Proxy Pattern —
│   ├── ICameraStream.cs        # Subject interface
│   ├── SecurityCamera.cs       # Real subject (actual camera feed)
│   ├── CameraProxy.cs          # Proxy (PIN authentication guard)
│   │
│   ├── — Iterator Pattern —
│   ├── IIterable.cs            # Iterable collection interface
│   ├── IIterator.cs            # Iterator interface
│   ├── SmartRadio.cs           # Concrete iterable (holds channel list)
│   ├── RadioIterator.cs        # Concrete iterator
│   │
│   ├── — Decorator Pattern —
│   ├── INotifier.cs            # Component interface
│   ├── BasicNotifier.cs        # Concrete component (console output)
│   ├── NotifierDecorator.cs    # Abstract base decorator
│   └── SmsDecorator.cs         # Concrete decorator (adds SMS dispatch)
│
└── SmartHomeSystem.slnx        # Solution file
```

---

## 🚀 How to Run

### Prerequisites
- [Visual Studio 2022](https://visualstudio.microsoft.com/) or later  
- **.NET Framework 4.7.2** (included with Visual Studio)

### Steps

1. **Clone the repository**
   ```bash
   git clone https://github.com/nagynoel79/SmartHomeSystem.git
   cd SmartHomeSystem
   ```

2. **Open in Visual Studio**  
   Double-click `SmartHomeSystem.slnx` — or open it via *File → Open → Project/Solution*.

3. **Run the application**  
   Press **F5** (Debug) or **Ctrl + F5** (without debugger).

4. **Interact with the prompts**
   - The radio channel list will be printed automatically.
   - You will be asked to enter a PIN code for the camera. The correct PIN is **`1234`**.
   - If authentication succeeds, a motion alert is sent via both the basic notifier and the SMS decorator.

### Expected Console Output

```
--- Smart Home System Starting ---

Listing available radio channels
Available channel: Retro Radio
Available channel: Petofi Radio
Available channel: Kossuth Radio
Available channel: Radio 1

------------------------------------

Opening security camera

[Security System] Authentication required to access camera!
Please enter PIN code: 1234
Authentication successful!
Camera preview: No motion detected around the property.

------------------------------------

Sending smart alert

[Default Notifier] Message: Alert: Motion detected around the property!
[SMS Notifier] Message sent via SMS: Alert: Motion detected around the property!

Press any key to exit.
```

---

## 📚 What You Will Learn

| Topic | Where |
|-------|-------|
| Proxy Pattern — lazy initialisation & access control | `CameraProxy.cs` |
| Iterator Pattern — decoupling traversal from collection | `RadioIterator.cs`, `SmartRadio.cs` |
| Decorator Pattern — open/closed principle in action | `SmsDecorator.cs`, `NotifierDecorator.cs` |
| Interface-driven programming | All `I*.cs` files |
| XML documentation comments in C# | Every public class & method |

---

## 🛠 Tech Stack

| Technology | Version |
|------------|---------|
| Language | C# |
| Framework | .NET Framework 4.7.2 |
| IDE | Visual Studio 2022 |
| Paradigm | Object-Oriented Programming |

---

## 📄 License

This project is licensed under the **MIT License** — see below for details.

```
MIT License

Copyright (c) 2026 nagynoel79

Permission is hereby granted, free of charge, to any person obtaining a copy
of this software and associated documentation files (the "Software"), to deal
in the Software without restriction, including without limitation the rights
to use, copy, modify, merge, publish, distribute, sublicense, and/or sell
copies of the Software, and to permit persons to whom the Software is
furnished to do so, subject to the following conditions:

The above copyright notice and this permission notice shall be included in all
copies or substantial portions of the Software.

THE SOFTWARE IS PROVIDED "AS IS", WITHOUT WARRANTY OF ANY KIND, EXPRESS OR
IMPLIED, INCLUDING BUT NOT LIMITED TO THE WARRANTIES OF MERCHANTABILITY,
FITNESS FOR A PARTICULAR PURPOSE AND NONINFRINGEMENT. IN NO EVENT SHALL THE
AUTHORS OR COPYRIGHT HOLDERS BE LIABLE FOR ANY CLAIM, DAMAGES OR OTHER
LIABILITY, WHETHER IN AN ACTION OF CONTRACT, TORT OR OTHERWISE, ARISING FROM,
OUT OF OR IN CONNECTION WITH THE SOFTWARE OR THE USE OR OTHER DEALINGS IN THE
SOFTWARE.
```
