import type { AnimationFrame } from "../models/AnimationFrame";
import type { EdgeState } from "../models/EdgeState";
import { NodeState } from "../models/NodeState";

export class AnimationBuilder {
    private readonly frames: AnimationFrame[] = [];
    private readonly currentNodeStates: Record<string, NodeState> = {}
    private readonly currentEdgeStates: Record<string, EdgeState> = {}

    private addFrame(): void {
        this.frames.push({
            nodeStates: {...this.currentNodeStates},
            edgeStates: {...this.currentEdgeStates},
        });
    }

    private visitNode(nodeId: string):AnimationBuilder{
        this.currentNodeStates[nodeId] = NodeState.Visited;
        this.addFrame();
        return this;
    }
}