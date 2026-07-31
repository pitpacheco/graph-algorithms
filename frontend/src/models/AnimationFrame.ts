import type { NodeState } from "./NodeState";
import type { EdgeState } from "./EdgeState";

export interface AnimationFrame{
    nodeStates: Record<string, NodeState>;
    edgeStates: Record<string, EdgeState>;
}