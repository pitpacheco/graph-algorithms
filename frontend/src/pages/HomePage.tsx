import ControlPanel from "../components/ControlPanel/ControlPanel";
import GraphCanvas from "../components/GraphCanvas/GraphCanvas";
import ResultPanel from "../components/ResultPanel/ResultPanel";
import { useGraphContext } from "../context/GraphContext";
import { useGraph } from "../hooks/useGraph";
import EdgeWeightModal from "../components/EdgeWeightModal/EdgeWeightModal";
import { useGraphEditor } from "../hooks/useGraphEditor";

export default function HomePage() {
    const graph = useGraph();
    const editor = useGraphEditor();
    const { graph: graphModel} = useGraphContext();
    const nodes = graphModel.nodes.map(node => node.id);
    /*
    
    const [showEdgeModal, setShowEdgeModal] = useState(false);
    const [pendingEdge, setPendingEdge] = useState<{
        source: string;
        target: string;
    } | null>(null);

    const { addEdge } = useGraphContext();

    function handleConnectRequest(
        source: string,
        target: string,
    ){
        setPendingEdge({source, target});
        setShowEdgeModal(true);
    }*/
    return (
        <div>
            <h1>Graph Algorithms Visualizer</h1>
            
            <ControlPanel
                    algorithm={graph.algorithm}
                    startNode={graph.startNode}
                    goalNode={graph.goalNode}
                    nodes={nodes}
                    onAlgorithmChange={graph.setAlgorithm}
                    onStartNodeChange={graph.setStartNode}
                    onGoalNodeChange={graph.setGoalNode}
                    onExecuteClick={graph.execute}
                />
            <GraphCanvas onConnectRequest={
                editor.requestEdgeCreation
            } />
            {graph.result && (
                <ResultPanel 
                     message={graph.result.message} 
                     shortestPath={graph.result.shortestPath}
                     totalCost={graph.result.totalCost}
                     />
            )}
            <EdgeWeightModal
                open={editor.showEdgeModal}
                source={editor.pendingEdge?.source ?? ""}
                target={editor.pendingEdge?.target ?? ""}
                onCancel={editor.cancelEdgeCreation}
                onConfirm={editor.confirmEdgeCreation}
                // onCancel={() => {
                //     setShowEdgeModal(false)
                //     setPendingEdge(null);
                // }}
                // onConfirm={(weight) => {
                //     if (!pendingEdge)
                //         return;
                //     addEdge(pendingEdge.source, pendingEdge.target, weight);
                //     setShowEdgeModal(false)
                //     setPendingEdge(null);
                // }}
            />
        </div>
    );
}
