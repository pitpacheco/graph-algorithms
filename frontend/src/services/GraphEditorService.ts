import {NodeNameGenerator} from "../helpers/NodeNameGenerator";
import {GraphLayoutHelper} from "../helpers/GraphLayoutHelper";
import type { GraphModel } from "../models/GraphModel";

export class GraphEditorService {
    static addNode (graph: GraphModel):GraphModel{
            const id = NodeNameGenerator.getNextNodeId(
                graph.nodes.map(node => node.id));
            const position = GraphLayoutHelper.getNextPosition(
                graph.nodes.length);
            return {
                ...graph,
                nodes: [
                    ...graph.nodes,
                    { id, 
                      x: position.x, 
                      y: position.y
                    }
                ]
            };
    }
    static addEdge(
        graph: GraphModel,
        sourceId: string,
        targetId: string,
        weight: number,
    ): GraphModel {
        console.log("Nueva arista", sourceId, targetId);

        const exists = graph.edges.some(
            edge => edge.sourceId === sourceId && 
            edge.targetId === targetId
        )

        if(exists){
            return graph;
        }
        if (sourceId === targetId) {
            return graph;
        }
        
        return {
            ...graph,
            edges: [
                ...graph.edges,
                { sourceId, targetId, weight }
            ]
        }
    };
    static removeNode(graph: GraphModel, id: string): GraphModel{
        return {
            ...graph,
            nodes: graph.nodes.filter(node => node.id !== id),
            edges: graph.edges.filter(edge =>
                edge.sourceId !== id && edge.targetId !== id)
        };
    };
    static updateNodePosition(
                graph: GraphModel,
                id: string,
                x: number,
                y: number
           ):GraphModel {
            return {
                ...graph,
                nodes: graph.nodes.map(node=>
                    node.id === id 
                    ? {
                        ...node,
                        x,
                        y
                    } 
                    : node
                )
            };
        };
}