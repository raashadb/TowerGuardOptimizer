# Tower Guard Optimizer

A C# console application that calculates the minimum number of guards needed.

## Description

This program solves a tower defense problem. Given a series of towers where some are already guarded, it calculates how many additional guards are needed to ensure no two consecutive towers are left unguarded.

## How It Works

1. Enter the total number of towers and number of already guarded towers
2. Enter which towers are already guarded
3. The program calculates how many new guards are needed to fill gaps

## Input

- First line: Total towers `N` and guarded count `M` (space-separated)
- Next M lines: Tower numbers that are already guarded

## Output

The minimum number of additional guards needed.

## Usage

```bash
dotnet run
```

## Example

```
10 3
2
5
8
2
```

(2 additional guards needed to cover the gaps)

## Files

- `Program.cs` - Main application source code
