# Project Chronos

An autonomous AI agent framework that runs local LLMs (via LLamaSharp/llama.cpp) to decompose user requests into hierarchical task trees, evaluate each step's complexity, and execute or subdivide them automatically — all within the console.

Built in **March 2024**.

## How It Works

1. The user types a natural-language request.
2. A **TaskGenerator** calls the local LLM with function-calling prompts to produce a list of discrete tasks.
3. A **Stepper** iterates through the task list. For each task an **EvaluateStep** asks the LLM whether the task can be executed directly, needs subdivision, or is impossible.
4. Tasks flagged for subdivision are passed to **DevideStep**, which recursively generates subtask trees.
5. A **MemoryManager** provides a simple slot-based RAM abstraction for storing and combining intermediate text results.
6. The **ConsoleManager** renders a live TUI with an ASCII banner, task tree, and token/call metrics.

## Tech Stack

- **Language**: C# / .NET 8
- **LLM Runtime**: [LLamaSharp](https://github.com/SciSharp/LLamaSharp) 0.10.0 (llama.cpp bindings, CUDA 12)
- **Model**: Any GGUF-format model (originally tested with Meta-Llama-3-8B Q4_K_S)
- **Serialization**: Newtonsoft.Json

## Getting Started

1. Place a GGUF model file on disk.
2. Update the model path in `ProjectChronos/Data/Agent.cs` (replace the `PATH_TO_YOUR_GGUF_MODEL` placeholder).
3. Build and run:

```bash
dotnet build
dotnet run --project ProjectChronos
```

## License

MIT

---

> **Archived** — This project is no longer actively maintained. It is published as-is for reference.
