import type { GraphModel } from "./GraphModel";

export interface GraphExecutionRequest {
    algorithm: string;
    startNodeId: string;
    goalNodeId: string;
    graph: GraphModel;
}