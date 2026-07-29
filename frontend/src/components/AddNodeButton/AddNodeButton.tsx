import { useGraphContext } from "../../context/GraphContext";

export default function AddNodeButton() {
    const { addNode } = useGraphContext();
    return (
        <button onClick={() => addNode()}>+ Add Node</button>
    );
}