import { createContext, useContext, useState, type ReactNode } from "react";
import type { GraphModel } from "../models/GraphModel";
import { GraphEditorService } from "../services/GraphEditorService";
import type { NodeState } from "../models/NodeState";
import type { EdgeState } from "../models/EdgeState";

interface GraphContextType {
    graph: GraphModel;
    nodeStates: Record<string, NodeState>;
    startNodeId: string;
    setStartNodeId: React.Dispatch<
        React.SetStateAction<string>
    >;
    goalNodeId: string;
    setGoalNodeId: React.Dispatch<
        React.SetStateAction<string>
    >;
    setNodeStates: React.Dispatch<
    React.SetStateAction<
    Record<string, NodeState>>>;
    edgeStates: Record<string, EdgeState>;
    setEdgeStates: React.Dispatch<
    React.SetStateAction<
    Record<string, EdgeState>>>;
    addNode: () => void;
    removeNode: (id: string) => void;
    updateNodePosition: (
        id: string,
        x: number,
        y: number,
    ) => void;
    addEdge: (
        sourceId: string,
        targetId: string,
        weight: number,
    ) => void;
}

const GraphContext = createContext<GraphContextType | undefined>(undefined);
interface GraphProviderProps {
    children: ReactNode;
}

const initialGraph: GraphModel = {
    nodes: [
        {id: "A", x:100, y:100},
        {id: "B", x:350, y:100},
        {id: "C", x:220, y:300},
        {id: "D", x:600, y:100},
    ],
    edges: [
        { sourceId: "A", targetId: "B", weight: 2 },
        { sourceId: "A", targetId: "C", weight: 5 },
        { sourceId: "B", targetId: "D", weight: 3 },
        { sourceId: "C", targetId: "D", weight: 1 },
    ]  
};



export function GraphProvider({ children }: GraphProviderProps) {
    const [graph, setGraph] = useState<GraphModel>(initialGraph);
    const [nodeStates, setNodeStates] = 
        useState<Record<string, NodeState>>({});
    const [startNodeId, setStartNodeId] = useState<string>("A");
    const [goalNodeId, setGoalNodeId] = useState<string>("D");

    const addNode = () => {
        setGraph(current => GraphEditorService.addNode(current));
    }
    const [edgeStates, setEdgeStates] = 
        useState<Record<string, EdgeState>>({});

    const addEdge = (
        sourceId: string,
        targetId: string,
        weight: number,
    ) => {
        setGraph(current => 
            GraphEditorService.addEdge(current, sourceId, targetId, weight));
        }
    const removeNode = (id: string) => {
        setGraph(current => GraphEditorService.removeNode(current, id));
    }
    const updateNodePosition = (
        id: string,
        x: number,
        y: number,
    ) => {
        setGraph(current => GraphEditorService.updateNodePosition(current, id, x, y));
    }

    return (
        <GraphContext.Provider 
            value={{ 
                graph,
                addNode,
                removeNode,
                updateNodePosition,
                addEdge,
                nodeStates,
                setNodeStates,
                edgeStates,
                setEdgeStates,
                startNodeId,
                setStartNodeId,
                goalNodeId,
                setGoalNodeId,
                }}
        >
            {children}
        </GraphContext.Provider>
    );
}

export function useGraphContext() {
    const context = useContext(GraphContext);
    if (!context) {
        throw new Error("useGraphContext must be used inside GraphProvider.");
    }
    return context;
}