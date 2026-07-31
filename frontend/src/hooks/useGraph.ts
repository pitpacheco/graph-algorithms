import { useState } from "react";
import { GraphService } from "../services/GraphService";
import type { GraphResult } from "../models/GraphResult";
import type { GraphExecutionRequest } from "../models/GraphExecutionRequest";
import { useGraphContext } from "../context/GraphContext";
import { useAnimationContext } from "../context/AnimationContext";
import { GraphAnimationService } from "../services/GraphAnimationService";

export function useGraph() {
    const [algorithm, setAlgorithm] = useState("dijkstra");
    const [result, setResult] = useState<GraphResult>();
    const [loading, setLoading] = useState(false);

    const {graph, startNodeId, setStartNodeId, goalNodeId, setGoalNodeId} = useGraphContext();
    const animation = useAnimationContext();

    async function execute(){
            const request: GraphExecutionRequest = {
                algorithm,
                startNodeId,
                goalNodeId,
                graph
            };
            setLoading(true);
            try {
                const { data } = await GraphService.executeAlgorithm(request);
                setResult(data);

                const visitedFrames = 
                    GraphAnimationService.buildVisitedFrames(
                        data.visitedNodes,
                        data.visitedEdges
                    );
                const shortestPathFrames = 
                    GraphAnimationService.buildShortestPathFrames(
                        data.shortestPath
                    );
                const frames = [
                    ...visitedFrames,
                    ...shortestPathFrames,
                ];
                animation.load(frames);
                animation.play();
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
        
        startNode: startNodeId,
        setStartNode: setStartNodeId,
        
        goalNode: goalNodeId,
        setGoalNode: setGoalNodeId,

        result,
        
        execute,
        loading
    }
}
