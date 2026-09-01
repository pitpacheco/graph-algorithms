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

    public relaxEdge(sourceId: string, targetId: string): AnimationBuilder {
        this.currentEdgeStates[`${sourceId}-${targetId}`] = EdgeState.Relaxed;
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

    public spanningTreeEdge(
        sourceId: string,
        targetId: string,
    ): AnimationBuilder{
        console.log(
            "🔥 SPANNING TREE EDGE:",
            sourceId,
            targetId,
            "STATE:",
            EdgeState.SpanningTree
        );
        this.currentEdgeStates[
            `${sourceId}-${targetId}`
        ] = EdgeState.SpanningTree;
        this.addFrame();
        return this;
    }

    public stronglyConnectedComponent(
        nodeIds: string[],
    ): AnimationBuilder {
        for (const nodeId of nodeIds) {
            this.currentNodeStates[nodeId] = NodeState.Component;
        }
        this.addFrame();
        return this;
    }

    public reset(): AnimationBuilder {
        Object.keys(this.currentNodeStates).forEach(
            key  => delete this.currentNodeStates[key]
        );
        
        Object.keys(this.currentEdgeStates).forEach(
            key  => delete this.currentEdgeStates[key]
        );

        this.addFrame();
        return this;
    }

    public cycleEdge(
        sourceId: string,
        targetId: string,
    ): AnimationBuilder {
        this.currentEdgeStates[
            `${sourceId}-${targetId}`
        ] = EdgeState.Cycle;
        this.addFrame();
        return this;
    }

    public topologicalNode(nodeId: string): AnimationBuilder {
        this.currentNodeStates[nodeId] = NodeState.Topological;
        this.addFrame();
        return this;
    }
}