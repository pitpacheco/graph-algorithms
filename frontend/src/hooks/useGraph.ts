import { useState } from "react";
import { GraphService } from "../services/GraphService";
import type { GraphResult } from "../models/GraphResult";
import type { GraphExecutionRequest } from "../models/GraphExecutionRequest";
import { useGraphContext } from "../context/GraphContext";
import { useAnimationContext } from "../context/AnimationContext";
import { GraphAnimationService } from "../services/GraphAnimationService";
import { useExecutionPolling } from "./useExecutionPolling";

export function useGraph() {
    const [algorithm, setAlgorithm] = useState("dijkstra");
    const [result, setResult] = useState<GraphResult>();
    const [loading, setLoading] = useState(false);

    const {graph, startNodeId, setStartNodeId, goalNodeId, setGoalNodeId} = useGraphContext();
    const animation = useAnimationContext();
    const polling = useExecutionPolling();

    async function execute(){
            const request: GraphExecutionRequest = {
                algorithm,
                startNodeId,
                goalNodeId,
                graph
            };
            setLoading(true);
            try {
                const response = await GraphService.executeAlgorithm(request);
                console.log(response);
                const graphId = response.data.graphId;

                if (!graphId) {
                    setLoading(false);
                    throw new Error("GraphId was not returned by the backend.");
                }

                polling.start(graphId, execution => {
                    setResult(execution.result);

                    const visitedFrames = 
                        GraphAnimationService.buildVisitedFrames(
                            execution.result.visitedNodes,
                            execution.result.visitedEdges
                        );
                    const shortestPathFrames = 
                        GraphAnimationService.buildShortestPathFrames(
                            execution.result.shortestPath
                        );
                    const frames = [
                        ...visitedFrames,
                        ...shortestPathFrames,
                    ];
                    animation.load(frames);
                    animation.play();
                    setLoading(false);
                });
            } catch (error) {
                setLoading(false);
                console.error(error);
                setResult(undefined);
            }
    }
    return {
        algorithm,
        setAlgorithm,
        
        startNode: startNodeId,
        setStartNode: setStartNodeId,
        
        goalNode: goalNodeId,
        setGoalNode: setGoalNodeId,

        result,
        
        execute,
        loading
    }
}
