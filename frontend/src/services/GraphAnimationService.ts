import { NodeState } from "../models/NodeState";
import type { AnimationFrame } from "../models/AnimationFrame";

export class GraphAnimationService {
    static buildVisitedFrames(
        visitedNodes: string[]
    ): AnimationFrame[]{
        const frames: AnimationFrame[] = [];
        const currentState: Record<string, NodeState> = {};

        for(const node of visitedNodes){
            currentState[node] = NodeState.Visited;
            const nodeStates = {
                ...currentState
            }
            frames.push({
                nodeStates
            });
        }
        return frames;
    }
    static buildShortestPathFrames(){}
    static buildSpanningTreeFrames(){}
}