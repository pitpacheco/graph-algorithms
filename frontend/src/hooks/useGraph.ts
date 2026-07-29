import { useState } from "react";
import { GraphService } from "../services/GraphService";
import type { GraphResult } from "../models/GraphResult";
import type { GraphExecutionRequest } from "../models/GraphExecutionRequest";
import { useGraphContext } from "../context/GraphContext";
import { GraphAnimationService } from "../services/GraphAnimationService";

export function useGraph() {
    const [algorithm, setAlgorithm] = useState("dijkstra");
    const [startNode, setStartNode] = useState("A");
    const [goalNode, setGoalNode] = useState("D");
    const [result, setResult] = useState<GraphResult>();
    const [loading, setLoading] = useState(false);

    const {graph} = useGraphContext();

    async function execute(){
            const request: GraphExecutionRequest = {
                algorithm,
                startNodeId: startNode,
                goalNodeId: goalNode,
                graph
            };
            setLoading(true);
            try {
                const { data } = await GraphService.executeAlgorithm(request);
                setResult(data);
                const frames = GraphAnimationService.buildVisitedFrames(
                    data.visitedNodes
                );
                loading
                setLoading(false);
            } catch (error) {
                setLoading(false);
                console.error(error);
                setResult(undefined);
            }
    }
    return {
        algorithm,
        setAlgorithm,
        
        startNode,
        setStartNode,
        
        goalNode,
        setGoalNode,

        result,
        
        execute
    }
}
