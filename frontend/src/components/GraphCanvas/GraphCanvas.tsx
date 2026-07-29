import { GraphMapper } from "../../helpers/GraphMapper";
import { ReactFlow, Background, Controls } from "@xyflow/react";
import { useGraphContext } from "../../context/GraphContext";
import { useState, useEffect } from "react";
import GraphNode from "../GraphNode/GraphNode";

const nodeTypes = {
    graphNode: GraphNode
};

interface GraphCanvasProps {
    onConnectRequest: (
        source: string,
        target: string,
    ) => void;
}

export default function GraphCanvas({ onConnectRequest }: GraphCanvasProps) {
const {graph, nodeStates,updateNodePosition, removeNode} = useGraphContext();
const nodes = GraphMapper.toFlowNodes(graph.nodes, nodeStates);
const edges = GraphMapper.toFlowEdges(graph.edges);
const [selectedNodeId, setSelectedNodeId] = useState<string | null>(null);
useEffect(()=> {
    function handleKeyDown(event: KeyboardEvent){
        if(event.key !== "Delete")
            return;

        if(!selectedNodeId)
            return;

        removeNode(selectedNodeId);
        setSelectedNodeId(null);
    }

    window.addEventListener("keydown",handleKeyDown);

    return () => {
        window.removeEventListener("keydown",handleKeyDown);
    };
}, [selectedNodeId, removeNode]);

    return (
        <div
            style={{
                width: '100%',
                height: '600px',
            }}
        >
            <ReactFlow
                nodes={nodes}
                edges={edges}
                nodeTypes={nodeTypes}
                fitView
                onNodeDragStop={(_, node) => { 
                    updateNodePosition(node.id, node.position.x, 
                    node.position.y);
                }}
                onConnect={(connection) => {
                    if (!connection.source || !connection.target)
                        return;
                    onConnectRequest(connection.source, connection.target);
                }} 
                onNodeClick={(_, node) => {
                    setSelectedNodeId(node.id);
                }} 
            >
                <Background />
                <Controls />
            </ReactFlow>
        </div>
    );
}