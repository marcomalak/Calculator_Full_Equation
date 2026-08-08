# 🧮 Mathematical Expression Evaluator (C#)

A lightweight, robust C# Console Application designed to evaluate infix mathematical expressions using Edsger Dijkstra's **Shunting-Yard Algorithm**. The application features dynamic string tokenization, single-pass validation, and safe evaluation via Postfix (Reverse Polish Notation).

---

## ✨ Features

* **Shunting-Yard Parser:** Converts standard Infix notation (e.g., `10 + 2 * (6 - 3) / 2`) into Postfix notation.


* **Single-Pass $O(N)$ Validation:** Validates input strings in a single pass to check for:


* Invalid characters and symbols.


* Unbalanced or mismatched brackets `()`.


* Consecutive operators (e.g., `5 ++ 3`).


* Invalid operators at expression boundaries.


* Division by zero (`/ 0` or `÷ 0`).




* **Full Operator Precedence:** Accurately respects standard mathematical order of operations (`*`, `/`, `÷` over `+`, `-`).


* **Floating-Point Support:** Correctly handles double-precision floating-point numbers.


* **Graceful Error Handling:** Provides user-friendly error messages without crashing the CLI application loop.



---

## 🏗️ Architecture & Project Structure

The project is structured with a clean separation between the user interface and evaluation logic:

```text
├── Program.cs          # Main interactive CLI loop and dynamic String Tokenizer
└── CheckValidation.cs  # Single-pass validator, Shunting-Yard parser, and Postfix evaluator

```

### Process Flow

1. **Tokenization (`Program.cs`):** Breaks the raw string input into a `List<string>` of numbers, operators, and brackets.


2. **Validation (`CheckValidation.CheckAll`):** Ensures equation syntax correctness before processing.


3. **Infix-to-Postfix (`CheckValidation.ConvertToPostfix`):** Reorders tokens into Postfix (RPN) using operator stacks.


4. **Postfix Evaluation (`CheckValidation.EvaluatePostfix`):** Computes the final numerical result using a value stack.



---

## 🚀 Getting Started

### Prerequisites

* [.NET SDK 6.0+](https://dotnet.microsoft.com/download)
* Any IDE or Code Editor (Visual Studio, Visual Studio Code, JetBrains Rider)

### Installation & Execution

1. **Clone the repository:**
```bash
git clone https://github.com/YOUR_USERNAME/YOUR_REPO_NAME.git
cd YOUR_REPO_NAME

```


2. **Build and Run:**
```bash
dotnet run

```



---

## 💻 Usage Example

```text
----------------------------
Welcome to my calculator
----------------------------
Enter the Equation: 10 + 2 * (6 - 3) / 2
Result = 13

Enter the Equation: 5 / 0
You can't divide by zero!
Please correct the equation and try again.

Enter the Equation: (5 + 3) * x
Error: 'x' is not valid!
Please correct the equation and try again.

```

---

## 🛠️ Tech Stack

* **Language:** C# (.NET)


* **Data Structures:** `List<T>`, `Stack<T>`

* **Algorithms:** Shunting-Yard Algorithm, Postfix Evaluation


* **Complexity:** Time $O(N)$ / Space $O(N)$
