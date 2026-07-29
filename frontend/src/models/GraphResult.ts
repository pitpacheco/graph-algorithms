export interface GraphResult {
    success: boolean;
    message: string;
    visitedNodes: string[];
    shortestPath: string[];
    path: string[];
    spanningTree: any[];
    stronglyConnectedComponents: string[][];
    totalCost: number;
}