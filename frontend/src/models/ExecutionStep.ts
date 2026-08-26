export interface ExecutionStep {
    order: number;
    action: string;
    nodeId?: string;
    sourceNodeId?: string;
    targetNodeId?: string;
    weight?: number;
}
