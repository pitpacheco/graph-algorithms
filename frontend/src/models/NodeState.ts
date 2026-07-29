export const NodeState = {
    Normal: "normal",
    Visited: "visited",
    Current: "current",
    ShortestPath: "shortestPath",
    Start: "start",
    Goal: "goal",
} as const;

export type NodeState = typeof NodeState[keyof typeof NodeState];