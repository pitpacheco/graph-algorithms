import type { AnimationFrame } from "../models/AnimationFrame";
import type { Edge } from "../models/Edge";
import { AnimationBuilder } from "./AnimationBuilder";

export class GraphAnimationService {
    static buildVisitedFrames(
        visitedNodes: string[],
        visitedEdges: Edge[]
    ): AnimationFrame[]{
        const builder = new AnimationBuilder();
          
        for(let i = 0; i < visitedNodes.length; i++){
            builder.visitNode(visitedNodes[i]);
           
            if(i < visitedEdges.length){
                const edge = visitedEdges[i];
                builder.visitEdge(
                    edge.sourceId,
                    edge.targetId
                );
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
    static buildSpanningTreeFrames(){}
}