import AlgorithmSelector from "../AlgorithmSelector/AlgorithmSelector";
import StartNodeSelector from "../StartNodeSelector/StartNodeSelector";
import GoalNodeSelector from "../GoalNodeSelector/GoalNodeSelector";
import ExecuteButton from "../ExecuteButton/ExecuteButton";
import AddNodeButton from "../AddNodeButton/AddNodeButton";

interface Props {
    algorithm: string;
    startNode: string;
    goalNode: string;
    nodes: string[];

    onAlgorithmChange: (value: string) => void;
    onStartNodeChange: (value: string) => void;
    onGoalNodeChange: (value: string) => void;
    
    onExecuteClick: () => void;
}


export default function ControlPanel({
    algorithm,
    startNode,
    goalNode,
    nodes,
    onAlgorithmChange,
    onStartNodeChange,
    onGoalNodeChange,
    onExecuteClick
}: Props) {
    return (
        <>
            <AlgorithmSelector
                value={algorithm}
                onChange={onAlgorithmChange}
            />
            <StartNodeSelector
                nodes={nodes}
                value={startNode}
                onChange={onStartNodeChange}
            />
            <GoalNodeSelector
                nodes={nodes}
                value={goalNode}
                onChange={onGoalNodeChange}
            />
            <AddNodeButton />
            <ExecuteButton onClick={onExecuteClick} />
        </>
    );
}
