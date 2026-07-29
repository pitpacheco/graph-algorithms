import type { NodeState } from "./NodeState";

export interface AnimationFrame{
    nodeStates: Record<string, NodeState>;
}