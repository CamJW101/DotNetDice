# Dice Rolling Simulator

A .NET console application that simulates rolling two 6-sided dice and displays the results as a histogram.

## Description

This is a proof-of-concept application for a college programming course. The program simulates rolling two 6-sided dice multiple times and tracks the frequency of each sum (2-12). Results are displayed as a histogram where each asterisk (*) represents 1% of the total rolls.

## Features

- Simulates rolling two 6-sided dice (not one 12-sided die)
- User can specify the number of rolls to simulate
- Tracks all possible sums (2 through 12)
- Displays results as a percentage-based histogram
- Uses object-oriented design with separate classes

## How to Run

1. Make sure you have .NET 10.0 SDK installed
2. Clone this repository
3. Navigate to the project directory
4. Run the application:
   ```
   dotnet run
   ```

## Sample Output

```
Welcome to the dice throwing simulator!
How many dice rolls would you like to simulate? 1000
DICE ROLLING SIMULATION RESULTS
Each "*" represents 1% of the total number of rolls.
Total number of rolls = 1000.
2: ***
3: *****
4: *******
5: **********
6: *****************
7: *****************
8: ***************
9: **********
10: ********
11: *****
12: **
Thank you for using the dice throwing simulator. Goodbye!
```

## Project Structure

- `Program.cs` - Main class that handles user input and output
- `DiceRoller.cs` - Separate class that performs the dice rolling simulation
- `DotNetDice.csproj` - Project configuration file
