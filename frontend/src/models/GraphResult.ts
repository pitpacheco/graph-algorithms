import type { Edge } from "./Edge";
import type { ExecutionStep } from "./ExecutionStep";

export interface GraphResult {
    success: boolean;
    message: string;
    visitedNodes: string[];
    visitedEdges: Edge[];
    shortestPath: string[];
    path: string[];
    spanningTree: Edge[];
    stronglyConnectedComponents: string[][];
    totalCost: number;
    executionSteps: ExecutionStep[];
}