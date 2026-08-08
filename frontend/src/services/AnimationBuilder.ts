import type { AnimationFrame } from "../models/AnimationFrame";
import { EdgeState } from "../models/EdgeState";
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

    public visitNode(nodeId: string):AnimationBuilder{
        this.currentNodeStates[nodeId] = NodeState.Visited;
        this.addFrame();
        return this;
    }

    public visitEdge(sourceId: string, targetId: string): AnimationBuilder {
        this.currentEdgeStates[`${sourceId}-${targetId}`] = EdgeState.Traversed;
        this.addFrame();
        return this;
    }

    public shortestPathNode(nodeId: string): AnimationBuilder {
        this.currentNodeStates[nodeId] = NodeState.ShortestPath;
        this.addFrame();
        return this;
    }

    public shortestPathEdge(
        sourceId: string,
        targetId: string,
    ): AnimationBuilder {
        this.currentEdgeStates[
            `${sourceId}-${targetId}`
        ] = EdgeState.ShortestPath;
        this.addFrame();
        return this;
    }
    public build(): AnimationFrame[] {
        return this.frames;
    }
}