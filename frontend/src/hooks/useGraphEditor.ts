import { useState } from "react";
import { useGraphContext } from "../context/GraphContext";

export function useGraphEditor() {
    const { addEdge } = useGraphContext();
    const [showEdgeModal, setShowEdgeModal] = useState(false);
    const [pendingEdge, setPendingEdge] = useState<{
        source: string;
        target: string;
    } | null>(null);

    function requestEdgeCreation(
        source: string,
        target: string,
    ){
        setPendingEdge({
            source,
            target,
        });
        setShowEdgeModal(true);
    }

    function cancelEdgeCreation(){
        setPendingEdge(null);
        setShowEdgeModal(false);
    }

    function confirmEdgeCreation(weight: number){
        if (!pendingEdge)
            return;
        addEdge(pendingEdge.source, pendingEdge.target, weight);
        cancelEdgeCreation();
    }
    return {
        showEdgeModal,
        pendingEdge,
        requestEdgeCreation,
        cancelEdgeCreation,
        confirmEdgeCreation,
    };
}
