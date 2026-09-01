import {Handle, Position} from "@xyflow/react";
import "./GraphNode.css";
import { NodeState, type NodeState as NodeStateType } from "../../models/NodeState";

interface GraphNodeData {
    label: string;
    state?: NodeStateType;
}

interface Props {
    data: GraphNodeData;
}

export default function GraphNode({
    data
}: Props){
    const {label, state} = data;
    return (
        <div className={getClassName(state)}>
            <Handle 
                type="target"
                position={Position.Top}
            />
            <div>
                {label}
            </div>
            <Handle 
                type="source"
                position={Position.Bottom}
            />
        </div>
    );
}

function getClassName(state?: NodeStateType){
    let className = "graph-node";
    switch(state){
        case NodeState.Visited:
            className += " visited";
            break;
        case NodeState.Current:
            className += " current";
            break;
        case NodeState.ShortestPath:
            className += " shortestPath";
            break;
        case NodeState.Start:
            className += " start";
            break;
        case NodeState.Goal:
            className += " goal";
            break;
        case NodeState.Component:
            className += " component";
            break;
        case NodeState.Topological:
            className += " topological";
            break;
    }
    return className;
}