import type { AnimationFrame } from "../models/AnimationFrame";
import type { Edge } from "../models/Edge";
import type { ExecutionStep } from "../models/ExecutionStep";
import type { GraphResult } from "../models/GraphResult";
import { AnimationBuilder } from "./AnimationBuilder";

export class GraphAnimationService {
    static buildExecutionFrames(
        executionSteps: ExecutionStep[]
    ): AnimationFrame[]{
        const builder = new AnimationBuilder();

        const orderedSteps = [...executionSteps].sort((a, b) => a.order - b.order);
          
        for(const step of orderedSteps){
            switch (step.action){
                case 'VisitedNode':
                    if(step.nodeId){
                        builder.visitNode(step.nodeId);
                    }
                    break;
                case 'RelaxEdge':
                    if(step.sourceNodeId && step.targetNodeId){
                        builder.relaxEdge(
                            step.sourceNodeId,
                            step.targetNodeId
                        );
                    }   
                    break;
                case 'CycleEdge':
                case 'CycleDetected':
                    if(step.sourceNodeId && step.targetNodeId){
                        builder.cycleEdge(
                            step.sourceNodeId,
                            step.targetNodeId
                        );
                    }
            }
        }
        return builder.build();
    }

    static buildShortestPathFrames(
        shortestPath: string[]
    ): AnimationFrame[]{
        const builder = new AnimationBuilder();
        
        for(let i = 0; i < shortestPath.length; i++){
            builder.shortestPathNode(shortestPath[i]);
            
            if (i > 0){
                builder.shortestPathEdge(
                    shortestPath[i - 1],
                    shortestPath[i]
                );
            }
        }
        return builder.build();
    }
    static buildSpanningTreeFrames(
        spanningTree: Edge[]
    ): AnimationFrame[] {
        const builder = new AnimationBuilder();

        for (const edge of spanningTree){
            builder.spanningTreeEdge(
                edge.sourceId, 
                edge.targetId
            );
        }
        return builder.build();
    }

    static buildStronglyConnectedComponentsFrames(
        components: string[][]
    ): AnimationFrame[] {
        const builder = new AnimationBuilder();

        for (const component of components){
            builder.stronglyConnectedComponent(component);
        }
        return builder.build();
    }

    static buildTopologicalSortFrames(
        path: string[]
    ): AnimationFrame[] {
        const builder = new AnimationBuilder();

        for (const nodeId of path){
            builder.topologicalNode(nodeId);
        }
        return builder.build();
    }

    static buildAlgorithmFrames(
        algorithm: string, 
        result: GraphResult
    ): AnimationFrame[] {

        switch(algorithm.toLowerCase()){
            case "dijkstra":
            case "astar":
            case "bellmanford":
            case "bfs":
            case "dfs":
            case "floydwarshall":
                return this.buildExecutionFrames(
                    result.executionSteps
                ).concat(
                    this.buildShortestPathFrames(
                        result.shortestPath
                    )
                );
            case "prim":
            case "kruskal":
                return this.buildExecutionFrames(
                    result.executionSteps
                ).concat(
                    this.buildSpanningTreeFrames(
                        result.spanningTree
                    )
                );
            case "kosaraju":
                return this.buildExecutionFrames(
                    result.executionSteps
                ).concat(
                    this.buildStronglyConnectedComponentsFrames(
                        result.stronglyConnectedComponents
                    )
                );
            case 'topologicalSort':
                return this.buildTopologicalSortFrames(result.path);
            case "cycle":
                return this.buildExecutionFrames(result.executionSteps);
            default:
                return this.buildExecutionFrames(
                    result.executionSteps
                );
        }
    }
}
