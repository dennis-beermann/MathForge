This README is currently still AI-generated.

# MathForge

[![Build](https://img.shields.io/github/actions/workflow/status/your-org/MathForge/ci.yml?branch=main)](https://github.com/your-org/MathForge/actions)
[![NuGet](https://img.shields.io/nuget/v/MathForge.svg)](https://www.nuget.org/packages/MathForge/)
[![License: MIT](https://img.shields.io/badge/License-MIT-green.svg)](LICENSE)

**MathForge** is a lightweight C# library for representing, manipulating, and evaluating algebraic expressions.  
It provides a strongly typed abstract syntax tree (AST), visitors for evaluation and transformation, and basic simplification rules.

---

## Features
- Expression AST (`Expr`, `ConstExpr`, `VarExpr`, `BinaryExpr`, `CallExpr`).
- Operators (`BinOp`, `FuncOp`).
- Visitors (numeric evaluation, extensible transformations).
- Easy to extend with your own functions and rules.
- .NET 8.0 and .NET Standard 2.1 compatible.

---

## Quick Start

### Install
(Not published yet — when it is, you’ll use:)

```bash
dotnet add package MathForge
