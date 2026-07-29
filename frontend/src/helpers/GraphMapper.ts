import type { Node} from "../models/Node";
import type { Edge } from "../models/Edge";
import type { NodeState } from "../models/NodeState";
import type { 
    Node as FlowNode,
    Edge as FlowEdge
} from "@xyflow/react";

export class GraphMapper {
    static toFlowNodes(nodes: Node[], 
        nodeStates: Record<string, NodeState>): FlowNode[]{
        return nodes.map(node=> {
            const state = nodeStates[node.id];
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
    static toFlowEdges(edges: Edge[]): FlowEdge[]{
        return edges.map(edge=> ({
            id: `${edge.sourceId}-${edge.targetId}`,
            source: edge.sourceId,
            target: edge.targetId,
            label: edge.weight.toString(),
            labelStyle: {
                fontWeight: "bold",
                fontSize: 14
            },
            labelBgPadding: [8, 4],
            labelBgBorderRadius: 4
        }));
    }
}