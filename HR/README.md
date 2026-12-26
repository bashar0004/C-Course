# C# Course 📘

My notes and examples from the course, grouped by topic.

## 🗺️ Where to revise

### 🟢 1. Basics (`01_Basics`)
| Topic | File | Look for |
|---|---|---|
| `switch` | Loops_And_Switch.cs | `MoneyChange` |
| `for`, Fibonacci | Loops_And_Switch.cs | `FibonacciNumber` |
| `foreach` | Loops_And_Switch.cs | `ForEach` |
| `if`, `continue`, `%` | Loops_And_Switch.cs | `PrintEven`, `IsEven`, `PrintOdd` |
| `short`, `int`, `long`, bits | DataTypes_And_Conversion.cs | `Numbers` |
| Casting, boxing, `TryParse` | DataTypes_And_Conversion.cs | `TypeConversion` |

### 🟡 2. OOP (`02_OOP`)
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

### 🔴 3. Delegates and Events (`03_Delegates_And_Events`)
| Topic | File | Look for |
|---|---|---|
| Multicast delegate | Multicast.cs | `RunMulticastExample` |
| Delegate as a parameter, lambdas | Report.cs | `IllegibleSales`, `RunReport` |
| Events | Stock.cs | `OnPriceChanged` |

## ▶️ Run an example
Call it inside `Main` in `Program.cs`, then:

```
dotnet run --project .
```
Examples: `ForEach();`, `RunMenu();`, `Report.RunReport();`

## 🔍 Check these while revising
- `PrintOdd` never does `counter++`, so every line is numbered 1.
- The comments above `CalculateSalary` mention `ref`, but that method has no parameters.
- A multicast delegate that returns `bool` runs all its methods, but you only get the **last** result.
