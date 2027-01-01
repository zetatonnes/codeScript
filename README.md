# codeScript
a custom interpreter, i know "code" is a stupid name, its just simple
# CodeScript 🚀

A lightweight, custom scripting language interpreter built from scratch in C#. Type your commands line-by-line in the console and run `compile` to execute your script.

## ✨ Features

* **Variables:** Store and retrieve integer (`code<int>`) and string (`code<string>`) values in memory.
* **Console Output:** Print raw text or stored variables with `code.Print()`.
* **Counting Loops:** Count from `1` up to any target number using `code.repeat`.

## 📖 Syntax & Examples

### 1. Declaring Variables
```text
code<int> score = 100
code<string> player = "Hero"

code.Print("Hello World!")
code.Print(player)
code.Print(score)


3. Counting Loops (code.repeat)

Counts from 1 until the specified number is reached:
code.repeat 5

output:
1
2
3
4
5

example
code<string> title = "CodeScript v1.2"
code<int> level = 3
code.Print(title)
code.Print("Starting countdown:")
code.repeat 3
compile

🛠️ How to Run

1. Make sure you have the .NET SDK installed.
2. Clone this repository:bash
git clone https://github.com
Use code with caution.
3. Navigate into the project folder and run it:bash
cd CodeScript
dotnet run
Use code with caution.

📜 Version History

• v1.0: Early prototype featuring a basic code.repeat counter (initially scrapped).
• v1.1: Added variable storage (code<int>, code<string>) and code.Print().
• v1.2: Brought back code.repeat with dynamic number limits.

*(Just swap out `YOUR-USERNAME` with your actual GitHub username in the clone link!)*

