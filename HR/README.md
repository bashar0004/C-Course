# C# Course 📘

My notes and examples from the course, grouped by topic.

**Jump to:** [🟢 Basics](#-1-basics) · [🟡 OOP](#-2-oop) · [🔴 Delegates and Events](#-3-delegates-and-events) · [▶️ Run](#️-run-an-example) · [💡 Remember](#-remember)

---

## 🟢 1. Basics
📂 Folder: `01_Basics`

### 📄 Loops_And_Switch.cs
| Topic | Look for |
|---|---|
| `switch` | `MoneyChange` |
| `for`, Fibonacci | `FibonacciNumber` |
| `foreach` | `ForEach` |
| `if`, `continue`, `%` | `PrintEven`, `IsEven`, `PrintOdd` |

### 📄 DataTypes_And_Conversion.cs
| Topic | Look for |
|---|---|
| `short`, `int`, `long`, bits | `Numbers` |
| Casting, boxing, `TryParse` | `TypeConversion` |

---

## 🟡 2. OOP
📂 Folder: `02_OOP`

> 💡 A class is a user-defined type.

| Topic | File | Look for |
|---|---|---|
| Objects, `this`, `static` | Employee.cs | `Employee`, `TAX` |
| `ref`, `out` | Employee.cs, EmployeeInput.cs | `DoSomthing`, `EmployeeInfo` |
| `ToString`, finalizer, overloading notes | Employee.cs | `~Employee` |
| Reading input, `List<T>` | EmployeeInput.cs | `AddEmployeeObj` |
| Constructor overloading, `this(...)` | Date.cs | `Date` |
| Properties, encapsulation, operator overloading | Dolar.cs | `Amount`, `operator +` |
| Console menu | DolarMenu.cs | `RunMenu` |
| Indexer, computed property | Ip.cs | `this[int index]`, `Address` |
| Structs, value types, `const`, returning a new value | DigitalSize.cs | `DigitalSize`, `Add` |
| `enum`, casting an enum to `int` | Enums.cs | `Months` |
| `[Flags]`, bitwise OR, `HasFlag` | Enums.cs, Date.cs | `Days`, `CheckIfWeekEndDay` |
| `Enum.TryParse`, `Enum.IsDefined` | Date.cs | `CheckIfWeekEndDay` |

---

## 🔴 3. Delegates and Events
📂 Folder: `03_Delegates_And_Events`

| Topic | File | Look for |
|---|---|---|
| Multicast delegate | Multicast.cs | `RunMulticastExample` |
| Delegate as a parameter, lambdas | Report.cs | `IllegibleSales`, `RunReport` |
| Events | Stock.cs | `OnPriceChanged` |

---

## ▶️ Run an example
**1.** Call it inside `Main` in `Program.cs`, for example:
- `ForEach();`
- `RunMenu();`
- `Report.RunReport();`

**2.** Run:
```
dotnet run --project .
```

---

## 💡 Remember
A multicast delegate that returns `bool` runs all its methods, but you only get the **last** result.
To get every result, use `GetInvocationList()` (see `RunReport` in Report.cs).
