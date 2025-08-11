var solution = new Solution();
char start = 'a';
int numSteps = 5000;
var transitions = new List<(char, char, double)>
        {
            ('a', 'a', 0.9),
            ('a', 'b', 0.075),
            ('a', 'c', 0.025),
            ('b', 'a', 0.15),
            ('b', 'b', 0.8),
            ('b', 'c', 0.05),
            ('c', 'a', 0.25),
            ('c', 'b', 0.25),
            ('c', 'c', 0.5)
        };

var result = solution.RunMarkovChain(start, numSteps, transitions);
Console.WriteLine($"State visit counts after {numSteps} steps starting from '{start}':");
foreach (var kvp in result)
{
    Console.WriteLine($"State '{kvp.Key}': {kvp.Value} visits");
}

public class Solution
{
    public Dictionary<char, int> RunMarkovChain(char start, int numSteps,
        List<(char fromState, char toState, double probability)> transitions)
    {
        // Handle edge cases
        if (numSteps < 0 || transitions == null)
            return new Dictionary<char, int>();

        // Step 1: Build transition dictionary
        var transitionMap = new Dictionary<char, List<(char toState, double probability)>>();
        foreach (var (fromState, toState, probability) in transitions)
        {
            if (!transitionMap.ContainsKey(fromState))
                transitionMap[fromState] = new List<(char, double)>();
            transitionMap[fromState].Add((toState, probability));
        }

        // Step 2: Initialize state visit counts
        var stateCounts = new Dictionary<char, int> { { start, 1 } };
        var random = new Random();
        char currentState = start;

        // Step 3: Simulate Markov chain
        for (int step = 0; step < numSteps; step++)
        {
            if (!transitionMap.ContainsKey(currentState))
                break; // Invalid state, stop simulation

            // Get random number and select next state
            double rand = random.NextDouble();
            double cumulative = 0.0;
            char nextState = currentState; // Default to staying in current state

            foreach (var (toState, probability) in transitionMap[currentState])
            {
                cumulative += probability;
                if (rand < cumulative)
                {
                    nextState = toState;
                    break;
                }
            }

            // Update state counts
            if (!stateCounts.ContainsKey(nextState))
                stateCounts[nextState] = 0;
            stateCounts[nextState]++;
            currentState = nextState;
        }

        return stateCounts;
    }
}