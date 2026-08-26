import { useState } from "react";
import { GraphService } from "../services/GraphService";
import type { GraphResult } from "../models/GraphResult";
import type { GraphExecutionRequest } from "../models/GraphExecutionRequest";
import { useGraphContext } from "../context/GraphContext";
import { useAnimationContext } from "../context/AnimationContext";
import { GraphAnimationService } from "../services/GraphAnimationService";
import { useExecutionPolling } from "./useExecutionPolling";
import type { AnimationFrame } from "../models/AnimationFrame";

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
                
                    /*console.log("🔥 EXECUTION COMPLETADA:", execution);
                    console.log("🔥 RESULT:", execution.result);
                    console.log("🔥 VISITED NODES:", execution.result.visitedNodes);
                    console.log("🔥 VISITED EDGES:", execution.result.visitedEdges);
                    console.log("🔥 SHORTEST PATH:", execution.result.shortestPath);
                    */
                    setResult(execution.result);

                    let executionsFrames: AnimationFrame[] = []; 
                    if (algorithm === "kosaraju"){
                        executionsFrames = 
                        GraphAnimationService.buildStronglyConnectedComponentsFrames(
                            execution.result.stronglyConnectedComponents
                        );

                    } else {
                        executionsFrames = 
                        GraphAnimationService.buildExecutionFrames(
                            execution.result.executionSteps
                        );
                    }

                        
                    const shortestPathFrames = 
                        GraphAnimationService.buildShortestPathFrames(
                            execution.result.shortestPath
                        );
                    const spanningTreeFrames = 
                        GraphAnimationService.buildSpanningTreeFrames(
                            execution.result.spanningTree
                        );
                    const frames = [
                        ...executionsFrames,
                        ...shortestPathFrames,
                        ...spanningTreeFrames,
                    ];
                
                    animation.load(frames);
                    /*console.log("🔥 SPANNING TREE FRAMES:", spanningTreeFrames);
                    console.log("🔥 LAST FRAME:", frames[frames.length - 1]);*/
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
