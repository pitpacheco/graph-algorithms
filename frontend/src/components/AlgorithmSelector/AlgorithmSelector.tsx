interface Props {
    value: string;
    onChange: (value: string) => void;
}

export default function AlgorithmSelector({
    value,
    onChange
}: Props) {
    return (
        <>
            <label htmlFor="">Algorithm</label>
            <select 
                value={value}
                onChange={(e) => onChange(e.target.value)}
            >
                <option value="dfs">DFS</option>
                <option value="bfs">BFS</option>
                <option value="dijkstra">Dijkstra</option>
                <option value="bellman-ford">Bellman-Ford</option>
                <option value="astar">A*</option>
                <option value="prim">Prim</option>
                <option value="kruskal">Kruskal</option>
                <option value="topologicalsort">Topological Sort</option>
                <option value="cycle">Cycle Detection</option>
                <option value="floydwarshall">Floyd-Warshall</option>
                <option value="kosaraju">Kosaraju</option>
                <option value="tarjan">Tarjan</option>
            </select>
        </>
    );
}