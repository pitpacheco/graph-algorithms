import type { Node} from "../models/Node";
import type { Edge } from "../models/Edge";
import { NodeState, type NodeState as NodeStateType } from "../models/NodeState";
import type { 
    Node as FlowNode,
    Edge as FlowEdge
} from "@xyflow/react";
import { EdgeState } from "../models/EdgeState";

export class GraphMapper {
    static toFlowNodes(
        nodes: Node[], 
        nodeStates: Record<string, NodeStateType>,
        startNodeId: string,
        goalNodeId: string
    ): FlowNode[]{
        return nodes.map(node=> {
            let state = nodeStates[node.id];
            if(!state && node.id === startNodeId){
                state = NodeState.Start;
            }

            if(!state && node.id === goalNodeId){
                state = NodeState.Goal;
            }

            if (state === NodeState.Topological)
            {
                 // El estilo se manejara en el componente GraphNode
            }

            return {
                id: node.id,
                type:"graphNode",
                data: {
                    label: node.id,
                    state
                },
                position: { x: node.x, y: node.y },
            };  
        });
    }
    static toFlowEdges(
        edges: Edge[],
        edgeStates: Record<string, EdgeState>,
    ): FlowEdge[] {
        return edges.map(edge => {
            const id = `${edge.sourceId}-${edge.targetId}`;
            const state = edgeStates[id]; 
            /*console.log(
                "🔥 MAPPER EDGE:",
                id,
                "STATE:",
                state,
                "SPANNING:",
                EdgeState.SpanningTree
            );*/
            let style = {
                stroke: "#9ca3af",
                strokeWidth: 2
            }; 
            if(state === EdgeState.Traversed) 
            {
                style = {
                    stroke: "#2563eb",
                    strokeWidth: 4
                };
            }
            if (state === EdgeState.Relaxed)
            {
                style = {
                    stroke: "#f59e0b",
                    strokeWidth: 3
                };
            }
            if (state === EdgeState.ShortestPath)
            {
                style = {
                    stroke: "#22c55e",
                    strokeWidth: 5
                }; 
            }
            if (state === EdgeState.SpanningTree)
            {
                style = {
                    stroke: "#a855f7",
                    strokeWidth: 5
                }; 
            }
            if (state === EdgeState.Cycle)
            {
                style = {
                    stroke: "#dc2626",
                    strokeWidth: 4
                };
            }

            
            /*console.log("🔥 FINAL STYLE:", id, style);
            console.log("🔥 EDGE STATE:", id, state);*/
            return {
                    id,
                    source: edge.sourceId,
                    target: edge.targetId,
                    label: edge.weight.toString(),
                    style,
                    animated: state === EdgeState.Relaxed || 
                              state === EdgeState.Traversed || 
                              state === EdgeState.ShortestPath || 
                              state === EdgeState.SpanningTree || 
                              state === EdgeState.Cycle,
                    labelStyle: {
                        fontWeight: "bold",
                        fontSize: 14
                    },
                    labelBgPadding: [8, 4],
                    labelBgBorderRadius: 4
                };
        });
    }
}