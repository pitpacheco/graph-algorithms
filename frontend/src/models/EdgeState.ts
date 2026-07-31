export const EdgeState = {
    Traversed: "traversed",
    ShortestPath: "shortestPath",
} as const

export type EdgeState = typeof EdgeState[keyof typeof EdgeState]