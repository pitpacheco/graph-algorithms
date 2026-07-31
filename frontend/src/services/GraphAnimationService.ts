import { NodeState } from "../models/NodeState";
import { EdgeState } from "../models/EdgeState";
import type { AnimationFrame } from "../models/AnimationFrame";
import type { Edge } from "../models/Edge";

export class GraphAnimationService {
    static buildVisitedFrames(
        visitedNodes: string[],
        visitedEdges: Edge[]
    ): AnimationFrame[]{
        const frames: AnimationFrame[] = [];
        const currentNodeState: Record<string, NodeState> = {};
        const currentEdgeState: Record<string, EdgeState> = {};
        
        for(let i = 0; i < visitedNodes.length; i++){
            const node = visitedNodes[i];
            currentNodeState[node] = NodeState.Visited;

            if(i < visitedEdges.length){
                const edge = visitedEdges[i];
                currentEdgeState[
                    `${edge.sourceId}-${edge.targetId}`
                ] = EdgeState.Traversed;
            }
            frames.push({
                nodeStates: {...currentNodeState},
                edgeStates: {...currentEdgeState}
            });
        }
        return frames;
    }
    static buildShortestPathFrames(
        shortestPath: string[]
    ): AnimationFrame[]{
        const frames: AnimationFrame[] = [];
        const currentNodeState: Record<string, NodeState> = {};
        const currentEdgeState: Record<string, EdgeState> = {};

        for(let i = 0; i < shortestPath.length; i++){
            const node = shortestPath[i];
            currentNodeState[node] = NodeState.ShortestPath;
            
            if (i > 0){
                const previous = shortestPath[i - 1];
                currentEdgeState[
                    `${previous}-${node}`
                ] = EdgeState.ShortestPath;
            }
            
            frames.push({
                nodeStates: {...currentNodeState},
                edgeStates: {...currentEdgeState}
            });

        }
        return frames;
    }
    static buildSpanningTreeFrames(){}
}