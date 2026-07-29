interface Props {
    nodes: string[];
    value: string;
    onChange: (value: string) => void;
}

export default function GoalNodeSelector({
    nodes,
    value,
    onChange
}: Props) {
    return (
        <>
            <label htmlFor="">Goal Node</label>
            <select 
                value={value}
                onChange={(e) => onChange(e.target.value)}
            >
                {nodes.map((node) => (
                    <option key={node} value={node}>{node}</option>
                ))}
            </select>
        </>
    );
}