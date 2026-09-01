export const EdgeState = {
    Traversed: "traversed",
    Relaxed: "relaxed",
    ShortestPath: "shortestPath",
    SpanningTree: "spanningTree",
    Cycle: "cycle",
} as const

export type EdgeState = typeof EdgeState[keyof typeof EdgeState]