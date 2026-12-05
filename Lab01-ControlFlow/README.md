# Lab 01: Control Structures Review

<!-- AI BADGE: replace this comment with the Level 1 badge image from the course's AI policy badges. -->
**AI Level 1: AI as helper.** You may use AI to explain concepts and error messages. You may **not** use it to write your solution code. Fill in the `AI use:` line at the top of `LoyaltyRewards.cs` (write `none` if you used none).

**Module:** 01, C# Review &nbsp;·&nbsp; **Reading:** Chapter 3, *Controlling Flow, Converting Types, and Handling Exceptions* (selection statements, iteration statements, `TryParse`, throwing exceptions) &nbsp;·&nbsp; **Competency:** 1

## Goals

By the end of this lab you can:

- Choose between `if`, a `switch` statement and a `switch` expression for a decision.
- Choose between `while`, `do`/`while`, `for` and `foreach` for a loop.
- Validate input with `TryParse` instead of letting the program crash.
- Throw an exception when a method gets a value it can't handle.

## What's in this folder

| Path | What it is |
|---|---|
| `Lab01.App/StoreRules.cs` | **Part A.** Seven methods to fill in. |
| `Lab01.App/LoyaltyRewards.cs` | **Part B.** Three methods to design and write. |
| `Lab01.App/Program.cs` | A menu that runs your code. You finish the Part B option. |
| `Lab01.Tests/` | Automatic checks. Don't edit these files. |

Run the program: `dotnet run --project Lab01-ControlFlow/Lab01.App`
Run the tests: `dotnet test` (or the Test Explorer in your editor). To run only one part: `dotnet test --filter Part=A`

## Part A: Store rules (guided, 10 points)

Each method in `StoreRules.cs` has a comment that says exactly what it must do. Replace each `throw new NotImplementedException();` with your code, using the structure named below. Each one mirrors an example in Chapter 3.

| Step | Method | Use | Chapter 3 topic |
|---|---|---|---|
| A1 | `ShippingCost` | `if` / `else if` / `else`, and `throw` | Selection: `if` |
| A2 | `StoreHours` | `switch` statement with stacked `case` labels | Selection: `switch` statement |
| A3 | `MemberDiscountRate` | `switch` expression, including a `null` case | Selection: pattern matching and `switch` expressions |
| A4 | `CountLowStock` | `foreach` with an `if` inside | Iteration: `foreach` |
| A5 | `RunningTotals` | `for` loop with an index | Iteration: `for` |
| A6 | `YearsToDouble` | `while` loop, and `throw` | Iteration: `while` |
| A7 | `ReadQuantity` | `do` / `while` with `int.TryParse` | Iteration: `do`; Converting: `TryParse` |

Work in order, and **commit after each step**. When a step's tests turn green, move on.

**Done when:** every Part A check is green on GitHub.

## Part B: Loyalty rewards calculator (your own work, 30 points)

The store gives members points for purchases. Write the three methods in `LoyaltyRewards.cs`, then finish the menu option in `Program.cs`.

### Rules

1. A purchase earns **1 point per whole dollar**. Cents don't count: $10.75 earns 10.
2. Points are multiplied by the member's tier: **Bronze ×1, Silver ×1.5, Gold ×2**. Round down to a whole number.
3. Any single purchase of **$100.00 or more** earns **25 bonus points** on top. The bonus is not multiplied.
4. Tier names ignore upper/lower case and extra spaces (`" gold "` is Gold).
5. A member's reward depends on their total points:

   | Total points | Reward |
   |---|---|
   | under 500 | No reward yet |
   | 500 to 1,499 | $5 off coupon |
   | 1,500 to 2,999 | $15 off coupon |
   | 3,000 or more | $40 off coupon |

### Steps

- **B1.** `PointsForPurchase(amount, tier)`: points for one purchase, using rules 1 to 4.
- **B2.** `TotalPoints(purchases, tier)`: total points for an array of purchases. Reuse B1.
- **B3.** `RewardLevel(points)`: the reward text from rule 5.
- **B4.** In `Program.cs`, replace the body of `PartBCalculator()` with an interactive calculator that:
  - asks for the member's tier;
  - reads purchase amounts one at a time until the user enters a blank line;
  - rejects anything that isn't a valid amount, with a helpful message, using `decimal.TryParse` (the program must never crash on bad input);
  - shows the points for each purchase as it's entered;
  - at the end, shows the number of purchases, the total points and the reward.
- **B5.** Two decisions are yours. At the top of `LoyaltyRewards.cs`, say what your code does and why:
  - What happens with a tier that isn't Bronze, Silver or Gold?
  - What happens with an amount of $0.00 or less?

The automatic checks for Part B are **basic on purpose**: they only confirm that your methods exist and give sensible answers. Your instructor grades the rest by reading and running your code.

### Sample run (your wording can differ)

```
Member tier (Bronze, Silver or Gold): silver
Purchase amount (blank to finish): 10
  15 points
Purchase amount (blank to finish): 150
  250 points
Purchase amount (blank to finish): abc
  Invalid amount. Type a number greater than 0.
Purchase amount (blank to finish):
2 purchases, 265 points: No reward yet
```

## Submit

1. All Part A checks green, Part B finished, `AI use:` line filled in.
2. Tag the final commit `lab01` and push the tag (`git tag lab01`, then `git push origin lab01`).
3. Copy the URL of that commit from GitHub and submit it in Canvas.

## Rubric (40 points)

| Criterion | Points | Full credit looks like |
|---|---|---|
| Part A: store rules | 10 | Every Part A check passes (partial credit by check). |
| Part B: works to spec | 15 | Points, totals and rewards follow every rule; the calculator handles bad input without crashing; all Part B checks pass. |
| Part B: control structures | 10 | Each decision and loop is a sensible choice (for example, a `switch` expression for tiers, a loop that ends on a blank line); B2 reuses B1. |
| Part B: code quality | 5 | Clear names, no copy-pasted blocks, the two design choices and the `AI use:` line are filled in, and commits show the work in steps. |
