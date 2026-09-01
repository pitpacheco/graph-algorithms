
export const NodeState = {
    Normal: "normal",
    Visited: "visited",
    Current: "current",
    ShortestPath: "shortestPath",
    Start: "start",
    Goal: "goal",
    Component: "component",
    Topological: "topological",
} as const;

export type NodeState = typeof NodeState[keyof typeof NodeState];